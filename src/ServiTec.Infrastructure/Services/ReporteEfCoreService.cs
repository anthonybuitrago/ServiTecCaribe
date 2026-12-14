using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Enums;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Services;

public sealed class ReporteEfCoreService : IReporteService
{
    private readonly IDbContextFactory<ServiTecDbContext> _dbFactory;

    public ReporteEfCoreService(IDbContextFactory<ServiTecDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    /// <summary>
    /// Reporte 1: Horas trabajadas por técnico en órdenes cerradas (filtro, GROUP BY, SUM y ORDER BY en SQLite).
    /// </summary>
    // TODO: [25 - BLOQUE E] REPORTE LINQ 1/4: Horas trabajadas por tecnico (AsNoTracking, GROUP BY y SUM en SQLite).
    public async Task<IReadOnlyList<HorasPorTecnicoDto>> ObtenerHorasPorTecnicoAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var filas = await db.OrdenesTrabajo
            .AsNoTracking()
            .Where(o => o.Estado == EstadoOrden.Cerrada && o.TecnicoAsignadoId != null)
            .GroupBy(o => new
            {
                TecnicoId = o.TecnicoAsignadoId!.Value,
                o.TecnicoAsignado!.NombreCompleto,
                o.TecnicoAsignado.Especialidad
            })
            .Select(g => new
            {
                g.Key.TecnicoId,
                g.Key.NombreCompleto,
                g.Key.Especialidad,
                OrdenesCerradas = g.Count(),
                TotalHoras = g.Sum(x => (double)x.HorasTrabajadas)
            })
            .OrderByDescending(x => x.TotalHoras)
            .ThenBy(x => x.NombreCompleto)
            .ToListAsync(ct);

        return filas
            .Select(f => new HorasPorTecnicoDto(
                f.TecnicoId,
                f.NombreCompleto,
                f.Especialidad,
                f.OrdenesCerradas,
                decimal.Round((decimal)f.TotalHoras, 2)))
            .ToList();
    }

    /// <summary>
    /// Reporte 2: Equipos con más fallas registradas (GROUP BY, COUNT, MAX y ORDER BY en SQLite).
    /// </summary>
    // TODO: [26 - BLOQUE E] REPORTE LINQ 2/4: Equipos con mas fallas (GROUP BY, COUNT y MAX en SQLite).
    public async Task<IReadOnlyList<EquipoFallasDto>> ObtenerEquiposConMasFallasAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var filas = await db.OrdenesTrabajo
            .AsNoTracking()
            .GroupBy(o => new
            {
                o.EquipoId,
                o.Equipo.NumeroSerie,
                TipoEquipo = EF.Property<string>(o.Equipo, "TipoEquipo"),
                o.Equipo.Marca,
                HotelNombre = o.Equipo.Hotel.Nombre
            })
            .Select(g => new
            {
                g.Key.EquipoId,
                g.Key.NumeroSerie,
                g.Key.TipoEquipo,
                g.Key.Marca,
                g.Key.HotelNombre,
                TotalFallas = g.Count(),
                UltimaFalla = g.Max(x => x.FechaCreacion)
            })
            .OrderByDescending(x => x.TotalFallas)
            .ThenByDescending(x => x.UltimaFalla)
            .ToListAsync(ct);

        return filas
            .Select(f => new EquipoFallasDto(
                f.EquipoId,
                f.NumeroSerie,
                FormatearTipoEquipo(f.TipoEquipo),
                f.Marca,
                f.HotelNombre,
                f.TotalFallas,
                f.UltimaFalla))
            .ToList();
    }

    /// <summary>
    /// Reporte 3: Costo total de repuestos por hotel en órdenes cerradas (JOIN, GROUP BY, SUM y ORDER BY en SQLite).
    /// </summary>
    // TODO: [27 - BLOQUE D/E] REPORTE LINQ 3/4 (EF CORE): Costo de repuestos por hotel en SQLite (comparar con ReporteAdoNetService).
    public async Task<IReadOnlyList<CostoRepuestosHotelDto>> ObtenerCostoRepuestosPorHotelAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var filas = await db.OrdenRepuestos
            .AsNoTracking()
            .Where(or => or.OrdenTrabajo.Estado == EstadoOrden.Cerrada)
            .GroupBy(or => new
            {
                or.OrdenTrabajo.Equipo.HotelId,
                HotelNombre = or.OrdenTrabajo.Equipo.Hotel.Nombre,
                or.OrdenTrabajo.Equipo.Hotel.TipoContrato
            })
            .Select(g => new
            {
                g.Key.HotelId,
                g.Key.HotelNombre,
                g.Key.TipoContrato,
                OrdenesConRepuestos = g.Select(x => x.OrdenTrabajoId).Distinct().Count(),
                UnidadesConsumidas = g.Sum(x => x.Cantidad),
                CostoTotal = g.Sum(x => (double)x.Cantidad * (double)x.CostoUnitarioAplicado)
            })
            .OrderByDescending(x => x.CostoTotal)
            .ThenBy(x => x.HotelNombre)
            .ToListAsync(ct);

        return filas
            .Select(f => new CostoRepuestosHotelDto(
                f.HotelId,
                f.HotelNombre,
                f.TipoContrato,
                f.OrdenesConRepuestos,
                f.UnidadesConsumidas,
                decimal.Round((decimal)f.CostoTotal, 2)))
            .ToList();
    }

    /// <summary>
    /// Reporte 4: Órdenes vencidas activas (WHERE Estado != Cerrada AND FechaLimite &lt; corte y ORDER BY en SQLite).
    /// </summary>
    // TODO: [28 - BLOQUE E] REPORTE LINQ 4/4: Ordenes vencidas (WHERE Estado != Cerrada y FechaLimite < corte en SQLite).
    public async Task<IReadOnlyList<OrdenVencidaDto>> ObtenerOrdenesVencidasAsync(
        DateTime? fechaCorte = null,
        CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        DateTime corte = fechaCorte ?? DateTime.Now;

        var filas = await db.OrdenesTrabajo
            .AsNoTracking()
            .Where(o => o.Estado != EstadoOrden.Cerrada && o.FechaLimite < corte)
            .OrderBy(o => o.FechaLimite)
            .ThenByDescending(o => o.Prioridad)
            .Select(o => new
            {
                o.Id,
                o.Codigo,
                HotelNombre = o.Equipo.Hotel.Nombre,
                EquipoSerie = o.Equipo.NumeroSerie,
                TipoEquipo = EF.Property<string>(o.Equipo, "TipoEquipo"),
                TecnicoNombre = o.TecnicoAsignado != null ? o.TecnicoAsignado.NombreCompleto : null,
                o.Estado,
                o.Prioridad,
                o.FechaLimite
            })
            .ToListAsync(ct);

        return filas
            .Select(f => new OrdenVencidaDto(
                f.Id,
                f.Codigo,
                f.HotelNombre,
                f.EquipoSerie,
                FormatearTipoEquipo(f.TipoEquipo),
                f.TecnicoNombre ?? "Sin asignar",
                f.Estado,
                f.Prioridad,
                f.FechaLimite,
                Math.Max(1, (int)(corte.Date - f.FechaLimite.Date).TotalDays)))
            .ToList();
    }

    private static string FormatearTipoEquipo(string discriminator) => discriminator switch
    {
        "AireAcondicionado" => "Aire Acondicionado",
        "CamaraFrigorifica" => "Cámara Frigorífica",
        "PlantaElectrica" => "Planta Eléctrica",
        _ => discriminator
    };
}
