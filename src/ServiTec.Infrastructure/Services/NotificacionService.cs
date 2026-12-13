using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Application.Observadores;
using ServiTec.Domain.Entities;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Services;

public sealed class NotificacionService : INotificacionService
{
    private readonly IDbContextFactory<ServiTecDbContext> _dbFactory;

    public NotificacionService(IDbContextFactory<ServiTecDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task NotificarCierreOrdenAsync(OrdenCerradaEvento evento, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        string resumenRepuestos = evento.RepuestosUsados.Count == 0
            ? "Sin repuestos consumidos"
            : $"{evento.RepuestosUsados.Sum(r => r.Cantidad)} repuesto(s) usado(s)";

        string mensaje =
            $"Aviso a {evento.HotelNombre}: Orden {evento.CodigoOrden} cerrada el {evento.FechaCierre:dd/MM/yyyy HH:mm}. " +
            $"Equipo: {evento.EquipoResumen}. Horas: {evento.HorasTrabajadas:0.##}. {resumenRepuestos}.";

        var registro = new RegistroNotificacion(
            evento.OrdenId,
            evento.HotelId,
            evento.HotelNombre,
            evento.HotelCorreo,
            mensaje,
            evento.FechaCierre);

        db.RegistrosNotificaciones.Add(registro);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<NotificacionDto>> ObtenerRecientesAsync(int limite = 50, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        return await db.RegistrosNotificaciones
            .AsNoTracking()
            .OrderByDescending(n => n.FechaEnvio)
            .Take(limite)
            .Select(n => new NotificacionDto(n.Id, n.OrdenTrabajoId, n.HotelNombre, n.CorreoDestino, n.Mensaje, n.FechaEnvio))
            .ToListAsync(ct);
    }
}
