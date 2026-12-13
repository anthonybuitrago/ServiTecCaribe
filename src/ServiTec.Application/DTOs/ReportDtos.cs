using ServiTec.Domain.Enums;

namespace ServiTec.Application.DTOs;

public sealed record HorasPorTecnicoDto(
    int TecnicoId,
    string TecnicoNombre,
    string Especialidad,
    int OrdenesCerradas,
    decimal TotalHoras);

public sealed record EquipoFallasDto(
    int EquipoId,
    string NumeroSerie,
    string TipoEquipo,
    string Marca,
    string HotelNombre,
    int TotalFallas,
    DateTime UltimaFalla);

public sealed record CostoRepuestosHotelDto(
    int HotelId,
    string HotelNombre,
    TipoContrato TipoContrato,
    int OrdenesConRepuestos,
    int UnidadesConsumidas,
    decimal CostoTotalRepuestos);

public sealed record OrdenVencidaDto(
    int OrdenId,
    string CodigoOrden,
    string HotelNombre,
    string EquipoSerie,
    string EquipoTipo,
    string? TecnicoNombre,
    EstadoOrden Estado,
    PrioridadOrden Prioridad,
    DateTime FechaLimite,
    int DiasAtraso);

public sealed record ComparacionReporteDto(
    IReadOnlyList<CostoRepuestosHotelDto> ResultadosEfCore,
    IReadOnlyList<CostoRepuestosHotelDto> ResultadosAdoNet,
    double TiempoEfCoreMs,
    double TiempoAdoNetMs,
    bool ResultadosCoinciden);
