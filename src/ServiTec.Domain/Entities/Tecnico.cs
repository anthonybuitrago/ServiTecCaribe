using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class Tecnico
{
    private readonly List<CertificacionTecnico> _certificaciones = [];

    protected Tecnico()
    {
        NombreCompleto = string.Empty;
        Especialidad = string.Empty;
        Telefono = string.Empty;
    }

    public Tecnico(string nombreCompleto, string especialidad, string telefono, bool activo = true)
    {
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new DomainException("El nombre del técnico es obligatorio.");
        if (string.IsNullOrWhiteSpace(especialidad))
            throw new DomainException("La especialidad del técnico es obligatoria.");
        if (string.IsNullOrWhiteSpace(telefono))
            throw new DomainException("El teléfono del técnico es obligatorio.");

        NombreCompleto = nombreCompleto.Trim();
        Especialidad = especialidad.Trim();
        Telefono = telefono.Trim();
        Activo = activo;
    }

    public int Id { get; private set; }
    public string NombreCompleto { get; private set; }
    public string Especialidad { get; private set; }
    public string Telefono { get; private set; }
    public bool Activo { get; private set; }

    public IReadOnlyCollection<CertificacionTecnico> Certificaciones => _certificaciones.AsReadOnly();

    public void AgregarCertificacion(string codigoCertificacion, DateTime fechaEmision, DateTime fechaVencimiento)
    {
        var cert = new CertificacionTecnico(Id, codigoCertificacion, fechaEmision, fechaVencimiento);
        _certificaciones.Add(cert);
    }

    public bool TieneCertificacionVigente(string codigoCertificacion, DateTime fecha)
    {
        if (string.IsNullOrWhiteSpace(codigoCertificacion))
            return false;

        string codigoNormalizado = codigoCertificacion.Trim().ToUpperInvariant();
        return _certificaciones.Any(c =>
            c.CodigoCertificacion == codigoNormalizado && c.EstaVigenteEn(fecha));
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}
