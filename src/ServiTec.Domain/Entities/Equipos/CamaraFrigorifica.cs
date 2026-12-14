using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities.Equipos;

// TODO: [07 - BLOQUE A] DOMINIO - CamaraFrigorifica: hereda Equipo e implementa IRegistraTemperatura.
public class CamaraFrigorifica : Equipo, IRegistraTemperatura
{
    protected CamaraFrigorifica()
    {
    }

    public CamaraFrigorifica(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionEnHotel,
        DateTime fechaInstalacion,
        double temperaturaMinimaPermitidaC,
        double temperaturaMaximaPermitidaC)
        : base(hotelId, numeroSerie, marca, ubicacionEnHotel, fechaInstalacion)
    {
        if (temperaturaMinimaPermitidaC < -60 || temperaturaMaximaPermitidaC > 50)
            throw new DomainException("Los límites de temperatura están fuera del rango físico permitido (-60 °C a 50 °C).");
        if (temperaturaMinimaPermitidaC >= temperaturaMaximaPermitidaC)
            throw new DomainException("La temperatura mínima permitida debe ser menor que la máxima.");

        TemperaturaMinimaPermitidaC = temperaturaMinimaPermitidaC;
        TemperaturaMaximaPermitidaC = temperaturaMaximaPermitidaC;
    }

    public double TemperaturaMinimaPermitidaC { get; private set; }
    public double TemperaturaMaximaPermitidaC { get; private set; }
    public double? UltimaTemperaturaRegistradaC { get; private set; }
    public DateTime? FechaUltimaMedicion { get; private set; }

    public override string NombreTipo => "Cámara Frigorífica";

    protected override DateTime CalcularFechaDesde(DateTime fechaBase)
        => UltimaTemperaturaRegistradaC.HasValue && !EstaEnRangoSeguro()
            ? fechaBase.AddDays(7)
            : fechaBase.AddDays(45);

    public override string ObtenerResumenTecnico()
    {
        string tempInfo = UltimaTemperaturaRegistradaC.HasValue
            ? $"Última: {UltimaTemperaturaRegistradaC:0.#} °C"
            : "Sin medición";
        return $"{base.ObtenerResumenTecnico()} | Rango [{TemperaturaMinimaPermitidaC:0.#}, {TemperaturaMaximaPermitidaC:0.#}] °C | {tempInfo}";
    }

    public void RegistrarTemperatura(double temperaturaCelsius, DateTime fecha)
    {
        if (temperaturaCelsius < -80 || temperaturaCelsius > 80)
            throw new DomainException("La lectura de temperatura está fuera de rango físico válido (-80 °C a 80 °C).");
        if (fecha.Date < FechaInstalacion)
            throw new DomainException("La fecha de medición no puede ser anterior a la instalación.");

        UltimaTemperaturaRegistradaC = temperaturaCelsius;
        FechaUltimaMedicion = fecha;
    }

    public bool EstaEnRangoSeguro()
        => UltimaTemperaturaRegistradaC.HasValue &&
           UltimaTemperaturaRegistradaC.Value >= TemperaturaMinimaPermitidaC &&
           UltimaTemperaturaRegistradaC.Value <= TemperaturaMaximaPermitidaC;
}
