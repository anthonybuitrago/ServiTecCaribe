using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities.Equipos;

// TODO: [08 - BLOQUE A] DOMINIO - Ascensor: hereda Equipo e implementa IRequiereCertificacion ("ASCENSORES").
public class Ascensor : Equipo, IRequiereCertificacion
{
    public const string CertificacionAscensores = "ASCENSORES";

    protected Ascensor()
    {
    }

    public Ascensor(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionEnHotel,
        DateTime fechaInstalacion,
        int numeroPisos,
        int capacidadKg)
        : base(hotelId, numeroSerie, marca, ubicacionEnHotel, fechaInstalacion)
    {
        if (numeroPisos < 2)
            throw new DomainException("Un ascensor debe cubrir al menos 2 pisos.");
        if (capacidadKg <= 0)
            throw new DomainException("La capacidad en kg debe ser mayor que cero.");

        NumeroPisos = numeroPisos;
        CapacidadKg = capacidadKg;
    }

    public int NumeroPisos { get; private set; }
    public int CapacidadKg { get; private set; }

    public override string NombreTipo => "Ascensor";
    public string TipoCertificacionRequerida => CertificacionAscensores;

    protected override DateTime CalcularFechaDesde(DateTime fechaBase)
        => NumeroPisos > 10 ? fechaBase.AddDays(15) : fechaBase.AddDays(30);

    public override string ObtenerResumenTecnico()
        => $"{base.ObtenerResumenTecnico()} | {NumeroPisos} pisos | {CapacidadKg} kg";

    public bool TecnicoEstaCalificado(Tecnico tecnico, DateTime fecha)
    {
        ArgumentNullException.ThrowIfNull(tecnico);
        return tecnico.Activo && tecnico.TieneCertificacionVigente(TipoCertificacionRequerida, fecha);
    }
}
