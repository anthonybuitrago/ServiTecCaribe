using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities;

public class OrdenTrabajo
{
    private readonly List<OrdenRepuesto> _repuestosUsados = [];

    protected OrdenTrabajo()
    {
        Codigo = string.Empty;
        DescripcionFalla = string.Empty;
    }

    public OrdenTrabajo(
        string codigo,
        Equipo equipo,
        string descripcionFalla,
        PrioridadOrden prioridad,
        DateTime fechaCreacion,
        DateTime fechaLimite)
    {
        ArgumentNullException.ThrowIfNull(equipo);
        if (string.IsNullOrWhiteSpace(codigo))
            throw new DomainException("El código de la orden de trabajo es obligatorio.");
        if (string.IsNullOrWhiteSpace(descripcionFalla))
            throw new DomainException("La descripción de la falla es obligatoria.");
        if (fechaLimite.Date < fechaCreacion.Date)
            throw new DomainException("La fecha límite no puede ser anterior a la fecha de creación.");

        Codigo = codigo.Trim().ToUpperInvariant();
        EquipoId = equipo.Id;
        Equipo = equipo;
        DescripcionFalla = descripcionFalla.Trim();
        Prioridad = prioridad;
        Estado = EstadoOrden.Abierta;
        FechaCreacion = fechaCreacion;
        FechaLimite = fechaLimite;
    }

    public int Id { get; private set; }
    public string Codigo { get; private set; }
    public int EquipoId { get; private set; }
    public Equipo Equipo { get; private set; } = null!;
    public int? TecnicoAsignadoId { get; private set; }
    public Tecnico? TecnicoAsignado { get; private set; }

    public string DescripcionFalla { get; private set; }
    public EstadoOrden Estado { get; private set; }
    public PrioridadOrden Prioridad { get; private set; }

    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaLimite { get; private set; }
    public DateTime? FechaAsignacion { get; private set; }
    public DateTime? FechaInicio { get; private set; }
    public DateTime? FechaCierre { get; private set; }

    public decimal HorasTrabajadas { get; private set; }
    public double? TemperaturaRegistradaEnVisitaC { get; private set; }
    public string? ObservacionesCierre { get; private set; }

    public IReadOnlyCollection<OrdenRepuesto> RepuestosUsados => _repuestosUsados.AsReadOnly();

    public bool EstaVencida(DateTime fechaCorte)
        => Estado != EstadoOrden.Cerrada && FechaLimite < fechaCorte;

    // TODO: [11 - BLOQUE A] DOMINIO - OrdenTrabajo: estados (Abierta->Asignada->EnProceso->Cerrada) y validacion de certificacion vigente al asignar.
    public void AsignarTecnico(Tecnico tecnico, DateTime fechaAsignacion)
    {
        ArgumentNullException.ThrowIfNull(tecnico);

        if (Estado == EstadoOrden.Cerrada || Estado == EstadoOrden.EnProceso)
            throw new DomainException("Solo se puede asignar un técnico cuando la orden está Abierta o Asignada.");
        if (!tecnico.Activo)
            throw new DomainException($"El técnico '{tecnico.NombreCompleto}' no está activo.");

        if (Equipo is IRequiereCertificacion equipoCertificado &&
            !equipoCertificado.TecnicoEstaCalificado(tecnico, fechaAsignacion))
        {
            throw new DomainException(
                $"El técnico '{tecnico.NombreCompleto}' no cuenta con certificación vigente '{equipoCertificado.TipoCertificacionRequerida}' requerida para atender {Equipo.NombreTipo}.");
        }

        TecnicoAsignadoId = tecnico.Id;
        TecnicoAsignado = tecnico;
        FechaAsignacion = fechaAsignacion;
        Estado = EstadoOrden.Asignada;
    }

    public void IniciarTrabajo(DateTime fechaInicio)
    {
        if (Estado != EstadoOrden.Asignada)
            throw new DomainException("La orden debe estar en estado Asignada para iniciar el trabajo.");
        if (TecnicoAsignadoId is null)
            throw new DomainException("No se puede iniciar el trabajo sin un técnico asignado.");

        FechaInicio = fechaInicio;
        Estado = EstadoOrden.EnProceso;
    }

    public void RegistrarTemperaturaVisita(double temperaturaCelsius, DateTime fechaMedicion)
    {
        if (Estado != EstadoOrden.EnProceso && Estado != EstadoOrden.Asignada)
            throw new DomainException("Solo se puede registrar temperatura cuando la orden está Asignada o En proceso.");

        if (Equipo is not IRegistraTemperatura equipoConTemperatura)
            throw new DomainException($"El equipo de tipo {Equipo.NombreTipo} no admite registro de temperatura.");

        equipoConTemperatura.RegistrarTemperatura(temperaturaCelsius, fechaMedicion);
        TemperaturaRegistradaEnVisitaC = temperaturaCelsius;
    }

    public void AgregarRepuesto(Repuesto repuesto, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(repuesto);

        if (Estado == EstadoOrden.Cerrada)
            throw new DomainException("No se pueden agregar repuestos a una orden ya cerrada.");
        if (cantidad <= 0)
            throw new DomainException("La cantidad de repuesto debe ser mayor que cero.");

        int cantidadAcumulada = (_repuestosUsados.FirstOrDefault(r => r.RepuestoId == repuesto.Id)?.Cantidad ?? 0) + cantidad;
        if (cantidadAcumulada > repuesto.StockDisponible)
            throw new DomainException($"Stock insuficiente para '{repuesto.Nombre}'. Disponible: {repuesto.StockDisponible}, solicitado total: {cantidadAcumulada}.");

        OrdenRepuesto? existente = _repuestosUsados.FirstOrDefault(r => r.RepuestoId == repuesto.Id);
        if (existente is not null)
        {
            existente.IncrementarCantidad(cantidad);
        }
        else
        {
            _repuestosUsados.Add(new OrdenRepuesto(Id, repuesto, cantidad));
        }
    }

    // TODO: [12 - BLOQUE A] DOMINIO - OrdenTrabajo.Cerrar: exige horas trabajadas y temperatura obligatoria en camaras frigorificas.
    public void Cerrar(decimal horasTrabajadas, string observaciones, DateTime fechaCierre)
    {
        if (Estado != EstadoOrden.EnProceso)
            throw new DomainException("Solo se puede cerrar una orden que esté en estado 'En proceso'.");
        if (horasTrabajadas <= 0)
            throw new DomainException("Debe registrar horas trabajadas mayores a cero para cerrar la orden.");
        if (string.IsNullOrWhiteSpace(observaciones))
            throw new DomainException("Debe registrar las observaciones técnicas de cierre.");
        if (Equipo is IRegistraTemperatura && !TemperaturaRegistradaEnVisitaC.HasValue)
            throw new DomainException("Las cámaras frigoríficas exigen registrar la temperatura de la visita antes de cerrar la orden.");

        HorasTrabajadas = decimal.Round(horasTrabajadas, 2);
        ObservacionesCierre = observaciones.Trim();
        FechaCierre = fechaCierre;
        Estado = EstadoOrden.Cerrada;

        Equipo.RegistrarMantenimientoRealizado(fechaCierre);
    }
}
