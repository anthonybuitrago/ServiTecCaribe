namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Capacidad exclusiva de equipos pequeños que pueden desmontarse y trasladarse al taller.
/// </summary>
public interface ITrasladable
{
    bool EnTaller { get; }
    DateTime? FechaIngresoTaller { get; }
    string? MotivoTraslado { get; }

    void TrasladarAlTaller(DateTime fecha, string motivo);
    void RetornarAlHotel();
}
