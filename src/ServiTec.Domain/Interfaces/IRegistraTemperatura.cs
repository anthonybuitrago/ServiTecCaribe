namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Capacidad exclusiva de equipos que requieren control de temperatura en cada visita.
/// </summary>
public interface IRegistraTemperatura
{
    double TemperaturaMinimaPermitidaC { get; }
    double TemperaturaMaximaPermitidaC { get; }
    double? UltimaTemperaturaRegistradaC { get; }
    DateTime? FechaUltimaMedicion { get; }

    void RegistrarTemperatura(double temperaturaCelsius, DateTime fecha);
    bool EstaEnRangoSeguro();
}
