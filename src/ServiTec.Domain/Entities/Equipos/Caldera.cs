using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities.Equipos;

// TODO: [09 - BLOQUE A] DOMINIO - Caldera: hereda Equipo e implementa IRequiereCertificacion ("CALDERAS").
public class Caldera : Equipo, IRequiereCertificacion
{
    public const string CertificacionCalderas = "CALDERAS";

    protected Caldera()
    {
    }

    public Caldera(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionEnHotel,
        DateTime fechaInstalacion,
        double presionMaximaBar,
        int horasOperacionAcumuladas)
        : base(hotelId, numeroSerie, marca, ubicacionEnHotel, fechaInstalacion)
    {
        if (presionMaximaBar <= 0)
            throw new DomainException("La presión máxima de la caldera debe ser positiva.");
        if (horasOperacionAcumuladas < 0)
            throw new DomainException("Las horas de operación no pueden ser negativas.");

        PresionMaximaBar = presionMaximaBar;
        HorasOperacionAcumuladas = horasOperacionAcumuladas;
    }

    public double PresionMaximaBar { get; private set; }
    public int HorasOperacionAcumuladas { get; private set; }

    public override string NombreTipo => "Caldera";
    public string TipoCertificacionRequerida => CertificacionCalderas;

    protected override DateTime CalcularFechaDesde(DateTime fechaBase)
        => (PresionMaximaBar >= 10.0 || HorasOperacionAcumuladas >= 2000)
            ? fechaBase.AddDays(30)
            : fechaBase.AddDays(60);

    public override string ObtenerResumenTecnico()
        => $"{base.ObtenerResumenTecnico()} | {PresionMaximaBar:0.##} bar | {HorasOperacionAcumuladas} h";

    public bool TecnicoEstaCalificado(Tecnico tecnico, DateTime fecha)
    {
        ArgumentNullException.ThrowIfNull(tecnico);
        return tecnico.Activo && tecnico.TieneCertificacionVigente(TipoCertificacionRequerida, fecha);
    }
}
