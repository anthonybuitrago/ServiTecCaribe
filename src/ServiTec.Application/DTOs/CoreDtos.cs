using ServiTec.Domain.Enums;

namespace ServiTec.Application.DTOs;

public sealed record HotelDto(
    int Id,
    string Nombre,
    string Direccion,
    string CorreoContacto,
    string Telefono,
    TipoContrato TipoContrato,
    int CantidadEquipos);

public sealed record EquipoDto(
    int Id,
    int HotelId,
    string HotelNombre,
    TipoContrato HotelContrato,
    string TipoEquipo,
    string NumeroSerie,
    string Marca,
    string UbicacionEnHotel,
    DateTime FechaInstalacion,
    DateTime? UltimoMantenimiento,
    DateTime ProximoMantenimiento,
    string ResumenTecnico,
    bool EsTrasladable,
    bool EnTaller,
    DateTime? FechaIngresoTaller,
    string? MotivoTraslado,
    bool RegistraTemperatura,
    double? UltimaTemperaturaC,
    bool RequiereCertificacion,
    string? CertificacionRequerida);

public enum TipoEquipoCatalogo
{
    AireAcondicionado = 1,
    Caldera = 2,
    Ascensor = 3,
    CamaraFrigorifica = 4,
    PlantaElectrica = 5
}

public sealed record CrearEquipoRequest(
    int HotelId,
    TipoEquipoCatalogo TipoEquipo,
    string NumeroSerie,
    string Marca,
    string UbicacionEnHotel,
    DateTime FechaInstalacion,
    int CapacidadBtu = 24000,
    string TipoRefrigerante = "R-410A",
    double PresionMaximaBar = 8.0,
    int HorasOperacionAcumuladas = 0,
    int NumeroPisos = 5,
    int CapacidadKg = 800,
    double TemperaturaMinimaC = -5.0,
    double TemperaturaMaximaC = 4.0,
    int PotenciaKva = 150,
    int HorasUsoMotor = 0);

public sealed record TecnicoDto(
    int Id,
    string NombreCompleto,
    string Especialidad,
    string Telefono,
    bool Activo,
    IReadOnlyList<string> CertificacionesVigentes);

public sealed record RepuestoDto(
    int Id,
    string Codigo,
    string Nombre,
    decimal CostoUnitario,
    int StockDisponible);

public sealed record OrdenRepuestoDto(
    int RepuestoId,
    string CodigoRepuesto,
    string NombreRepuesto,
    int Cantidad,
    decimal CostoUnitarioAplicado,
    decimal Subtotal);

public sealed record OrdenTrabajoDto(
    int Id,
    string Codigo,
    int EquipoId,
    string EquipoSerie,
    string EquipoTipo,
    string EquipoResumen,
    int HotelId,
    string HotelNombre,
    TipoContrato HotelContrato,
    int? TecnicoAsignadoId,
    string? TecnicoNombre,
    string DescripcionFalla,
    EstadoOrden Estado,
    PrioridadOrden Prioridad,
    DateTime FechaCreacion,
    DateTime FechaLimite,
    DateTime? FechaAsignacion,
    DateTime? FechaInicio,
    DateTime? FechaCierre,
    decimal HorasTrabajadas,
    double? TemperaturaRegistradaEnVisitaC,
    string? ObservacionesCierre,
    bool EstaVencida,
    bool EquipoRegistraTemperatura,
    bool EquipoRequiereCertificacion,
    IReadOnlyList<OrdenRepuestoDto> RepuestosUsados);

public sealed record CrearOrdenRequest(
    int EquipoId,
    string DescripcionFalla,
    DateTime FechaLimite);

public sealed record CerrarOrdenRequest(
    int OrdenId,
    decimal HorasTrabajadas,
    string Observaciones);

public sealed record NotificacionDto(
    int Id,
    int OrdenTrabajoId,
    string HotelNombre,
    string CorreoDestino,
    string Mensaje,
    DateTime FechaEnvio);
