using ServiTec.Application.Interfaces;

namespace ServiTec.Application.Observadores;

// TODO: [17 - BLOQUE C] PATRON OBSERVER (2/2): NotificadorHotelObserver avisa al hotel al cerrar orden.
public sealed class NotificadorHotelObserver : IObservadorCierreOrden
{
    private readonly INotificacionService _notificacionService;

    public NotificadorHotelObserver(INotificacionService notificacionService)
    {
        _notificacionService = notificacionService;
    }

    public string Nombre => "Notificador al Hotel";

    public Task AlCerrarOrdenAsync(OrdenCerradaEvento evento, CancellationToken ct = default)
        => _notificacionService.NotificarCierreOrdenAsync(evento, ct);
}
