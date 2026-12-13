namespace ServiTec.Application.Observadores;

/// <summary>
/// Observador desacoplado que reacciona al cierre de una orden de trabajo.
/// </summary>
public interface IObservadorCierreOrden
{
    string Nombre { get; }
    Task AlCerrarOrdenAsync(OrdenCerradaEvento evento, CancellationToken ct = default);
}
