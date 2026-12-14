using ServiTec.Application.Interfaces;

namespace ServiTec.Application.Observadores;

// TODO: [16 - BLOQUE C] PATRON OBSERVER (1/2): ActualizadorInventarioObserver descuenta repuestos usados al cerrar orden.
public sealed class ActualizadorInventarioObserver : IObservadorCierreOrden
{
    private readonly IRepuestoService _repuestoService;

    public ActualizadorInventarioObserver(IRepuestoService repuestoService)
    {
        _repuestoService = repuestoService;
    }

    public string Nombre => "Actualizador de Inventario de Repuestos";

    public async Task AlCerrarOrdenAsync(OrdenCerradaEvento evento, CancellationToken ct = default)
    {
        if (evento.RepuestosUsados.Count == 0)
            return;

        await _repuestoService.DescontarInventarioAsync(evento.RepuestosUsados, ct);
    }
}
