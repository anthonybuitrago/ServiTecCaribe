using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Application.Observadores;
using ServiTec.Application.Prioridades;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Services;

// TODO: [23 - BLOQUE C/D] PATRON FACTORY (IDbContextFactory): ciclo de vida corto del DbContext por operacion + lectura AsNoTracking().
public sealed class OrdenTrabajoService : IOrdenTrabajoService
{
    private readonly IDbContextFactory<ServiTecDbContext> _dbFactory;
    private readonly IEvaluadorPrioridad _evaluadorPrioridad;
    private readonly IEnumerable<IObservadorCierreOrden> _observadoresCierre;

    public OrdenTrabajoService(
        IDbContextFactory<ServiTecDbContext> dbFactory,
        IEvaluadorPrioridad evaluadorPrioridad,
        IEnumerable<IObservadorCierreOrden> observadoresCierre)
    {
        _dbFactory = dbFactory;
        _evaluadorPrioridad = evaluadorPrioridad;
        _observadoresCierre = observadoresCierre;
    }

    public async Task<IReadOnlyList<OrdenTrabajoDto>> ObtenerTodasAsync(
        EstadoOrden? filtroEstado = null,
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        IQueryable<OrdenTrabajo> query = db.OrdenesTrabajo
            .AsNoTracking()
            .Include(o => o.Equipo)
                .ThenInclude(e => e.Hotel)
            .Include(o => o.TecnicoAsignado)
            .Include(o => o.RepuestosUsados)
                .ThenInclude(r => r.Repuesto);

        if (filtroEstado.HasValue)
            query = query.Where(o => o.Estado == filtroEstado.Value);

        var ordenes = await query
            .OrderByDescending(o => o.Prioridad)
            .ThenBy(o => o.FechaLimite)
            .ToListAsync(ct);

        DateTime corte = DateTime.Now;
        return ordenes.Select(o => DtoMapper.ToDto(o, corte)).ToList();
    }

    public async Task<OrdenTrabajoDto> CrearOrdenAsync(CrearOrdenRequest request, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        Equipo equipo = await db.Equipos
            .Include(e => e.Hotel)
            .FirstOrDefaultAsync(e => e.Id == request.EquipoId, ct)
            ?? throw new DomainException("El equipo seleccionado no existe.");

        int consecutivo = await db.OrdenesTrabajo.CountAsync(ct) + 1;
        string codigo = $"OT-{DateTime.Today:yyyy}-{consecutivo:000}";
        while (await db.OrdenesTrabajo.AnyAsync(o => o.Codigo == codigo, ct))
        {
            consecutivo++;
            codigo = $"OT-{DateTime.Today:yyyy}-{consecutivo:000}";
        }

        PrioridadOrden prioridad = _evaluadorPrioridad.Evaluar(equipo, equipo.Hotel.TipoContrato);
        var orden = new OrdenTrabajo(
            codigo,
            equipo,
            request.DescripcionFalla,
            prioridad,
            DateTime.Now,
            request.FechaLimite);

        db.OrdenesTrabajo.Add(orden);
        await db.SaveChangesAsync(ct);

        return DtoMapper.ToDto(orden, DateTime.Now);
    }

    public async Task<OrdenTrabajoDto> AsignarTecnicoAsync(int ordenId, int tecnicoId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        OrdenTrabajo orden = await CargarOrdenCompletaAsync(db, ordenId, ct);
        Tecnico tecnico = await db.Tecnicos
            .Include(t => t.Certificaciones)
            .FirstOrDefaultAsync(t => t.Id == tecnicoId, ct)
            ?? throw new DomainException("Técnico no encontrado.");

        orden.AsignarTecnico(tecnico, DateTime.Now);
        await db.SaveChangesAsync(ct);

        return DtoMapper.ToDto(orden, DateTime.Now);
    }

    public async Task<OrdenTrabajoDto> IniciarTrabajoAsync(int ordenId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        OrdenTrabajo orden = await CargarOrdenCompletaAsync(db, ordenId, ct);
        orden.IniciarTrabajo(DateTime.Now);
        await db.SaveChangesAsync(ct);

        return DtoMapper.ToDto(orden, DateTime.Now);
    }

    public async Task<OrdenTrabajoDto> RegistrarTemperaturaVisitaAsync(
        int ordenId,
        double temperaturaCelsius,
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        OrdenTrabajo orden = await CargarOrdenCompletaAsync(db, ordenId, ct);
        orden.RegistrarTemperaturaVisita(temperaturaCelsius, DateTime.Now);
        await db.SaveChangesAsync(ct);

        return DtoMapper.ToDto(orden, DateTime.Now);
    }

    public async Task<OrdenTrabajoDto> AgregarRepuestoAsync(
        int ordenId,
        int repuestoId,
        int cantidad,
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        OrdenTrabajo orden = await CargarOrdenCompletaAsync(db, ordenId, ct);
        Repuesto repuesto = await db.Repuestos.FirstOrDefaultAsync(r => r.Id == repuestoId, ct)
            ?? throw new DomainException("Repuesto no encontrado.");

        orden.AgregarRepuesto(repuesto, cantidad);
        await db.SaveChangesAsync(ct);

        return DtoMapper.ToDto(orden, DateTime.Now);
    }

    public async Task<OrdenTrabajoDto> CerrarOrdenAsync(CerrarOrdenRequest request, CancellationToken ct = default)
    {
        OrdenCerradaEvento evento;
        OrdenTrabajoDto dtoResultado;

        await using (var db = await _dbFactory.CreateDbContextAsync(ct))
        {
            OrdenTrabajo orden = await CargarOrdenCompletaAsync(db, request.OrdenId, ct);
            DateTime ahora = DateTime.Now;

            orden.Cerrar(request.HorasTrabajadas, request.Observaciones, ahora);
            await db.SaveChangesAsync(ct);

            var repuestosConsumidos = orden.RepuestosUsados
                .Select(r => new RepuestoConsumidoItem(
                    r.RepuestoId,
                    r.Repuesto.Codigo,
                    r.Repuesto.Nombre,
                    r.Cantidad,
                    r.CostoUnitarioAplicado))
                .ToList();

            evento = new OrdenCerradaEvento(
                orden.Id,
                orden.Codigo,
                orden.Equipo.HotelId,
                orden.Equipo.Hotel.Nombre,
                orden.Equipo.Hotel.CorreoContacto,
                orden.Equipo.ObtenerResumenTecnico(),
                orden.HorasTrabajadas,
                ahora,
                repuestosConsumidos);

            dtoResultado = DtoMapper.ToDto(orden, ahora);
        }

        // Notificar a los observadores desacoplados fuera del ciclo de vida del DbContext de la orden
        // TODO: [24 - BLOQUE C] DISPARO DE OBSERVERS: CerrarOrdenAsync publica OrdenCerradaEvento a todos los IObservadorCierreOrden.
        foreach (IObservadorCierreOrden observador in _observadoresCierre)
        {
            await observador.AlCerrarOrdenAsync(evento, ct);
        }

        return dtoResultado;
    }

    private static async Task<OrdenTrabajo> CargarOrdenCompletaAsync(
        ServiTecDbContext db,
        int ordenId,
        CancellationToken ct)
    {
        return await db.OrdenesTrabajo
            .Include(o => o.Equipo)
                .ThenInclude(e => e.Hotel)
            .Include(o => o.TecnicoAsignado)
            .Include(o => o.RepuestosUsados)
                .ThenInclude(r => r.Repuesto)
            .FirstOrDefaultAsync(o => o.Id == ordenId, ct)
            ?? throw new DomainException($"Orden de trabajo #{ordenId} no encontrada.");
    }
}
