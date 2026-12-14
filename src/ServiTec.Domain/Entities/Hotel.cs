using System.Text.RegularExpressions;
using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

// TODO: [01 - BLOQUE A] DOMINIO - Hotel: encapsulamiento (private set), contrato (Basico/Premium/GarantiaFabrica) y validaciones.
public class Hotel
{
    private readonly List<Equipo> _equipos = [];

    protected Hotel()
    {
        Nombre = string.Empty;
        Direccion = string.Empty;
        CorreoContacto = string.Empty;
        Telefono = string.Empty;
    }

    public Hotel(
        string nombre,
        string direccion,
        string correoContacto,
        string telefono,
        TipoContrato tipoContrato)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del hotel es obligatorio.");
        if (string.IsNullOrWhiteSpace(direccion))
            throw new DomainException("La dirección del hotel es obligatoria.");
        if (string.IsNullOrWhiteSpace(correoContacto) || !Regex.IsMatch(correoContacto.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new DomainException("El correo de contacto del hotel no tiene un formato válido.");
        if (string.IsNullOrWhiteSpace(telefono))
            throw new DomainException("El teléfono del hotel es obligatorio.");

        Nombre = nombre.Trim();
        Direccion = direccion.Trim();
        CorreoContacto = correoContacto.Trim();
        Telefono = telefono.Trim();
        TipoContrato = tipoContrato;
    }

    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public string Direccion { get; private set; }
    public string CorreoContacto { get; private set; }
    public string Telefono { get; private set; }
    public TipoContrato TipoContrato { get; private set; }

    public IReadOnlyCollection<Equipo> Equipos => _equipos.AsReadOnly();

    public void CambiarContrato(TipoContrato nuevoContrato)
    {
        TipoContrato = nuevoContrato;
    }
}
