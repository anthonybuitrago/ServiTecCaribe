using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities.Equipos;

/// <summary>
/// Clase base abstracta para todo equipo técnico mantenido por ServiTec Caribe.
/// </summary>
// TODO: [02 - BLOQUE A] DOMINIO - Clase base abstracta Equipo: metodo abstract CalcularFechaDesde (mantenimiento preventivo) y virtual ObtenerResumenTecnico.
public abstract class Equipo
{
    protected Equipo()
    {
        NumeroSerie = string.Empty;
        Marca = string.Empty;
        UbicacionEnHotel = string.Empty;
    }

    protected Equipo(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionEnHotel,
        DateTime fechaInstalacion)
    {
        if (hotelId <= 0)
            throw new DomainException("El equipo debe pertenecer a un hotel válido.");
        if (string.IsNullOrWhiteSpace(numeroSerie))
            throw new DomainException("El número de serie del equipo es obligatorio.");
        if (string.IsNullOrWhiteSpace(marca))
            throw new DomainException("La marca del equipo es obligatoria.");
        if (string.IsNullOrWhiteSpace(ubicacionEnHotel))
            throw new DomainException("La ubicación en el hotel es obligatoria.");
        if (fechaInstalacion.Date > DateTime.Today)
            throw new DomainException("La fecha de instalación no puede ser futura.");

        HotelId = hotelId;
        NumeroSerie = numeroSerie.Trim().ToUpperInvariant();
        Marca = marca.Trim();
        UbicacionEnHotel = ubicacionEnHotel.Trim();
        FechaInstalacion = fechaInstalacion.Date;
    }

    public int Id { get; protected set; }
    public string NumeroSerie { get; protected set; }
    public string Marca { get; protected set; }
    public string UbicacionEnHotel { get; protected set; }
    public DateTime FechaInstalacion { get; protected set; }
    public DateTime? UltimoMantenimiento { get; protected set; }

    public int HotelId { get; protected set; }
    public Hotel Hotel { get; protected set; } = null!;

    public abstract string NombreTipo { get; }

    /// <summary>
    /// Calcula la próxima fecha de mantenimiento preventivo según el tipo concreto de equipo.
    /// </summary>
    public DateTime CalcularProximoMantenimiento(DateTime? fechaReferencia = null)
    {
        DateTime fechaBase = (fechaReferencia ?? UltimoMantenimiento ?? FechaInstalacion).Date;
        if (fechaBase < FechaInstalacion)
            fechaBase = FechaInstalacion;

        return CalcularFechaDesde(fechaBase);
    }

    /// <summary>
    /// Método plantilla abstracto: obliga a cada subtipo de equipo a definir su propia regla de cadencia preventiva.
    /// </summary>
    protected abstract DateTime CalcularFechaDesde(DateTime fechaBase);

    /// <summary>
    /// Resumen técnico base enriquecible por las subclases (método virtual).
    /// </summary>
    public virtual string ObtenerResumenTecnico()
        => $"{NombreTipo} | Serie: {NumeroSerie} | Marca: {Marca} | Ubicación: {UbicacionEnHotel}";

    public void RegistrarMantenimientoRealizado(DateTime fecha)
    {
        if (fecha.Date < FechaInstalacion)
            throw new DomainException("La fecha de mantenimiento no puede ser anterior a la instalación.");

        if (!UltimoMantenimiento.HasValue || fecha.Date > UltimoMantenimiento.Value.Date)
            UltimoMantenimiento = fecha.Date;
    }

    public void ActualizarUbicacion(string nuevaUbicacion)
    {
        if (string.IsNullOrWhiteSpace(nuevaUbicacion))
            throw new DomainException("La ubicación en el hotel no puede estar vacía.");

        UbicacionEnHotel = nuevaUbicacion.Trim();
    }
}
