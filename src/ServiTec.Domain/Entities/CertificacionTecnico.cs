using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class CertificacionTecnico
{
    protected CertificacionTecnico()
    {
        CodigoCertificacion = string.Empty;
    }

    public CertificacionTecnico(
        int tecnicoId,
        string codigoCertificacion,
        DateTime fechaEmision,
        DateTime fechaVencimiento)
    {
        if (string.IsNullOrWhiteSpace(codigoCertificacion))
            throw new DomainException("El código de certificación es obligatorio.");
        if (fechaVencimiento.Date <= fechaEmision.Date)
            throw new DomainException("La fecha de vencimiento debe ser posterior a la fecha de emisión.");

        TecnicoId = tecnicoId;
        CodigoCertificacion = codigoCertificacion.Trim().ToUpperInvariant();
        FechaEmision = fechaEmision.Date;
        FechaVencimiento = fechaVencimiento.Date;
    }

    public int Id { get; private set; }
    public int TecnicoId { get; private set; }
    public Tecnico Tecnico { get; private set; } = null!;
    public string CodigoCertificacion { get; private set; }
    public DateTime FechaEmision { get; private set; }
    public DateTime FechaVencimiento { get; private set; }

    public bool EstaVigenteEn(DateTime fecha)
        => fecha.Date >= FechaEmision && fecha.Date <= FechaVencimiento;
}
