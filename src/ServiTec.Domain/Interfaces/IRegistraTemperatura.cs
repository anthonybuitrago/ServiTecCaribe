namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Capacidad exclusiva de equipos que requieren control de temperatura en cada visita.
/// </summary>
// TODO: [04 - BLOQUE A / ISP-LSP] INTERFAZ IRegistraTemperatura: solo CamaraFrigorifica registra temperatura en cada visita.
public interface IRegistraTemperatura
{
    double TemperaturaMinimaPermitidaC { get; }
    double TemperaturaMaximaPermitidaC { get; }
    double? UltimaTemperaturaRegistradaC { get; }
    DateTime? FechaUltimaMedicion { get; }

    void RegistrarTemperatura(double temperaturaCelsius, DateTime fecha);
    bool EstaEnRangoSeguro();
}
