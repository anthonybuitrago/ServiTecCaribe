using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class RegistroNotificacion
{
    protected RegistroNotificacion()
    {
        HotelNombre = string.Empty;
        CorreoDestino = string.Empty;
        Mensaje = string.Empty;
    }

    public RegistroNotificacion(
        int ordenTrabajoId,
        int hotelId,
        string hotelNombre,
        string correoDestino,
        string mensaje,
        DateTime fechaEnvio)
    {
        if (ordenTrabajoId <= 0)
            throw new DomainException("La notificación debe asociarse a una orden válida.");
        if (string.IsNullOrWhiteSpace(correoDestino))
            throw new DomainException("El correo destino es obligatorio.");
        if (string.IsNullOrWhiteSpace(mensaje))
            throw new DomainException("El mensaje de notificación es obligatorio.");

        OrdenTrabajoId = ordenTrabajoId;
        HotelId = hotelId;
        HotelNombre = hotelNombre.Trim();
        CorreoDestino = correoDestino.Trim();
        Mensaje = mensaje.Trim();
        FechaEnvio = fechaEnvio;
    }

    public int Id { get; private set; }
    public int OrdenTrabajoId { get; private set; }
    public int HotelId { get; private set; }
    public string HotelNombre { get; private set; }
    public string CorreoDestino { get; private set; }
    public string Mensaje { get; private set; }
    public DateTime FechaEnvio { get; private set; }
}
