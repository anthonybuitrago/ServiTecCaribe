using ServiTec.Application.DTOs;
using ServiTec.Application.Observadores;
using ServiTec.Domain.Enums;

namespace ServiTec.Application.Interfaces;

// TODO: [18 - BLOQUE B/C] PATRON REPOSITORY/SERVICIOS + DIP/ISP: contratos de acceso a datos desacoplados de EF Core y SQLite.
public interface IHotelService
{
    Task<IReadOnlyList<HotelDto>> ObtenerTodosAsync(CancellationToken ct = default);
}

public interface IEquipoService
{
    Task<IReadOnlyList<EquipoDto>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<IReadOnlyList<EquipoDto>> ObtenerPorHotelAsync(int hotelId, CancellationToken ct = default);
    Task<EquipoDto> CrearAsync(CrearEquipoRequest request, CancellationToken ct = default);
    Task TrasladarAlTallerAsync(int equipoId, string motivo, CancellationToken ct = default);
    Task RetornarAlHotelAsync(int equipoId, CancellationToken ct = default);
}

public interface ITecnicoService
{
    Task<IReadOnlyList<TecnicoDto>> ObtenerActivosAsync(CancellationToken ct = default);
}

public interface IRepuestoService
{
    Task<IReadOnlyList<RepuestoDto>> ObtenerTodosAsync(CancellationToken ct = default);
    Task DescontarInventarioAsync(IReadOnlyList<RepuestoConsumidoItem> repuestos, CancellationToken ct = default);
}

public interface INotificacionService
{
    Task NotificarCierreOrdenAsync(OrdenCerradaEvento evento, CancellationToken ct = default);
    Task<IReadOnlyList<NotificacionDto>> ObtenerRecientesAsync(int limite = 50, CancellationToken ct = default);
}

public interface IOrdenTrabajoService
{
    Task<IReadOnlyList<OrdenTrabajoDto>> ObtenerTodasAsync(EstadoOrden? filtroEstado = null, CancellationToken ct = default);
    Task<OrdenTrabajoDto> CrearOrdenAsync(CrearOrdenRequest request, CancellationToken ct = default);
    Task<OrdenTrabajoDto> AsignarTecnicoAsync(int ordenId, int tecnicoId, CancellationToken ct = default);
    Task<OrdenTrabajoDto> IniciarTrabajoAsync(int ordenId, CancellationToken ct = default);
    Task<OrdenTrabajoDto> RegistrarTemperaturaVisitaAsync(int ordenId, double temperaturaCelsius, CancellationToken ct = default);
    Task<OrdenTrabajoDto> AgregarRepuestoAsync(int ordenId, int repuestoId, int cantidad, CancellationToken ct = default);
    Task<OrdenTrabajoDto> CerrarOrdenAsync(CerrarOrdenRequest request, CancellationToken ct = default);
}

public interface IReporteService
{
    Task<IReadOnlyList<HorasPorTecnicoDto>> ObtenerHorasPorTecnicoAsync(CancellationToken ct = default);
    Task<IReadOnlyList<EquipoFallasDto>> ObtenerEquiposConMasFallasAsync(CancellationToken ct = default);
    Task<IReadOnlyList<CostoRepuestosHotelDto>> ObtenerCostoRepuestosPorHotelAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OrdenVencidaDto>> ObtenerOrdenesVencidasAsync(DateTime? fechaCorte = null, CancellationToken ct = default);
}

public interface IReporteAdoNetService
{
    Task<IReadOnlyList<CostoRepuestosHotelDto>> ObtenerCostoRepuestosPorHotelAdoNetAsync(CancellationToken ct = default);
}
