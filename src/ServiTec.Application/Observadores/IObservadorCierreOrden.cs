namespace ServiTec.Application.Observadores;

/// <summary>
/// Observador desacoplado que reacciona al cierre de una orden de trabajo.
/// </summary>
// TODO: [15 - BLOQUE B/C] PATRON OBSERVER + OCP: IObservadorCierreOrden desacopla acciones al cerrar orden (stock, hotel, futura auditoria).
public interface IObservadorCierreOrden
{
    string Nombre { get; }
    Task AlCerrarOrdenAsync(OrdenCerradaEvento evento, CancellationToken ct = default);
}
