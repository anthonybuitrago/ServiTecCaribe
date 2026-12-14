using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities.Equipos;

// TODO: [06 - BLOQUE A] DOMINIO - AireAcondicionado: hereda Equipo e implementa ITrasladable (calculo preventivo propio).
public class AireAcondicionado : Equipo, ITrasladable
{
    protected AireAcondicionado()
    {
        TipoRefrigerante = string.Empty;
    }

    public AireAcondicionado(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionEnHotel,
        DateTime fechaInstalacion,
        int capacidadBtu,
        string tipoRefrigerante)
        : base(hotelId, numeroSerie, marca, ubicacionEnHotel, fechaInstalacion)
    {
        if (capacidadBtu <= 0)
            throw new DomainException("La capacidad en BTU debe ser mayor que cero.");
        if (string.IsNullOrWhiteSpace(tipoRefrigerante))
            throw new DomainException("El tipo de refrigerante es obligatorio.");

        CapacidadBtu = capacidadBtu;
        TipoRefrigerante = tipoRefrigerante.Trim().ToUpperInvariant();
    }

    public int CapacidadBtu { get; private set; }
    public string TipoRefrigerante { get; private set; }

    public bool EnTaller { get; private set; }
    public DateTime? FechaIngresoTaller { get; private set; }
    public string? MotivoTraslado { get; private set; }

    public override string NombreTipo => "Aire Acondicionado";

    protected override DateTime CalcularFechaDesde(DateTime fechaBase)
        => CapacidadBtu >= 36_000 ? fechaBase.AddDays(90) : fechaBase.AddDays(120);

    public override string ObtenerResumenTecnico()
        => $"{base.ObtenerResumenTecnico()} | {CapacidadBtu:N0} BTU ({TipoRefrigerante})" +
           (EnTaller ? " [EN TALLER]" : string.Empty);

    public void TrasladarAlTaller(DateTime fecha, string motivo)
    {
        if (EnTaller)
            throw new DomainException("El equipo ya se encuentra en el taller.");
        if (string.IsNullOrWhiteSpace(motivo))
            throw new DomainException("Debe indicar el motivo del traslado al taller.");

        EnTaller = true;
        FechaIngresoTaller = fecha.Date;
        MotivoTraslado = motivo.Trim();
    }

    public void RetornarAlHotel()
    {
        if (!EnTaller)
            throw new DomainException("El equipo no está registrado en el taller.");

        EnTaller = false;
        FechaIngresoTaller = null;
        MotivoTraslado = null;
    }
}
