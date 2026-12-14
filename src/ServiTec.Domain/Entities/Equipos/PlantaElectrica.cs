using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities.Equipos;

// TODO: [10 - BLOQUE A] DOMINIO - PlantaElectrica: hereda solo Equipo (no implementa traslado, temperatura ni certificacion).
public class PlantaElectrica : Equipo
{
    protected PlantaElectrica()
    {
    }

    public PlantaElectrica(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionEnHotel,
        DateTime fechaInstalacion,
        int potenciaKva,
        int horasUsoMotor)
        : base(hotelId, numeroSerie, marca, ubicacionEnHotel, fechaInstalacion)
    {
        if (potenciaKva <= 0)
            throw new DomainException("La potencia en kVA debe ser mayor que cero.");
        if (horasUsoMotor < 0)
            throw new DomainException("Las horas de uso del motor no pueden ser negativas.");

        PotenciaKva = potenciaKva;
        HorasUsoMotor = horasUsoMotor;
    }

    public int PotenciaKva { get; private set; }
    public int HorasUsoMotor { get; private set; }

    public override string NombreTipo => "Planta Eléctrica";

    protected override DateTime CalcularFechaDesde(DateTime fechaBase)
        => (PotenciaKva >= 250 || HorasUsoMotor >= 500)
            ? fechaBase.AddDays(90)
            : fechaBase.AddDays(180);

    public override string ObtenerResumenTecnico()
        => $"{base.ObtenerResumenTecnico()} | {PotenciaKva} kVA | {HorasUsoMotor} h motor";
}
