namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Capacidad exclusiva de equipos pequeños que pueden desmontarse y trasladarse al taller.
/// </summary>
// TODO: [03 - BLOQUE A / ISP-LSP] INTERFAZ ITrasladable: solo equipos pequenos (AireAcondicionado) pueden trasladarse al taller.
public interface ITrasladable
{
    bool EnTaller { get; }
    DateTime? FechaIngresoTaller { get; }
    string? MotivoTraslado { get; }

    void TrasladarAlTaller(DateTime fecha, string motivo);
    void RetornarAlHotel();
}
