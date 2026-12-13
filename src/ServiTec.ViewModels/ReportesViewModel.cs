using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;

namespace ServiTec.ViewModels;

public partial class ReportesViewModel : ObservableObject
{
    private readonly IReporteService _reporteEfCoreService;
    private readonly IReporteAdoNetService _reporteAdoNetService;
    private readonly INotificacionService _notificacionService;

    public ReportesViewModel(
        IReporteService reporteEfCoreService,
        IReporteAdoNetService reporteAdoNetService,
        INotificacionService notificacionService)
    {
        _reporteEfCoreService = reporteEfCoreService;
        _reporteAdoNetService = reporteAdoNetService;
        _notificacionService = notificacionService;
    }

    public ObservableCollection<HorasPorTecnicoDto> HorasPorTecnico { get; } = [];
    public ObservableCollection<EquipoFallasDto> EquiposConMasFallas { get; } = [];
    public ObservableCollection<CostoRepuestosHotelDto> CostoRepuestosEfCore { get; } = [];
    public ObservableCollection<CostoRepuestosHotelDto> CostoRepuestosAdoNet { get; } = [];
    public ObservableCollection<OrdenVencidaDto> OrdenesVencidas { get; } = [];
    public ObservableCollection<NotificacionDto> NotificacionesRecientes { get; } = [];

    [ObservableProperty]
    private double _tiempoEfCoreMs;

    [ObservableProperty]
    private double _tiempoAdoNetMs;

    [ObservableProperty]
    private bool _resultadosComparacionCoinciden;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CargarReportesCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _mensajeEstado = string.Empty;

    [ObservableProperty]
    private string _mensajeError = string.Empty;

    private bool NoEstaOcupado() => !IsBusy;

    [RelayCommand(CanExecute = nameof(NoEstaOcupado))]
    public async Task CargarReportesAsync()
    {
        MensajeError = string.Empty;
        IsBusy = true;
        try
        {
            var horasTask = _reporteEfCoreService.ObtenerHorasPorTecnicoAsync();
            var fallasTask = _reporteEfCoreService.ObtenerEquiposConMasFallasAsync();
            var vencidasTask = _reporteEfCoreService.ObtenerOrdenesVencidasAsync();
            var notifTask = _notificacionService.ObtenerRecientesAsync(30);

            var swEf = Stopwatch.StartNew();
            var costosEf = await _reporteEfCoreService.ObtenerCostoRepuestosPorHotelAsync();
            swEf.Stop();

            var swAdo = Stopwatch.StartNew();
            var costosAdo = await _reporteAdoNetService.ObtenerCostoRepuestosPorHotelAdoNetAsync();
            swAdo.Stop();

            await Task.WhenAll(horasTask, fallasTask, vencidasTask, notifTask);

            Reemplazar(HorasPorTecnico, horasTask.Result);
            Reemplazar(EquiposConMasFallas, fallasTask.Result);
            Reemplazar(CostoRepuestosEfCore, costosEf);
            Reemplazar(CostoRepuestosAdoNet, costosAdo);
            Reemplazar(OrdenesVencidas, vencidasTask.Result);
            Reemplazar(NotificacionesRecientes, notifTask.Result);

            TiempoEfCoreMs = Math.Round(swEf.Elapsed.TotalMilliseconds, 2);
            TiempoAdoNetMs = Math.Round(swAdo.Elapsed.TotalMilliseconds, 2);
            ResultadosComparacionCoinciden = costosEf.SequenceEqual(costosAdo);

            MensajeEstado = $"Reportes actualizados a las {DateTime.Now:HH:mm:ss}.";
        }
        catch (Exception ex)
        {
            MensajeError = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static void Reemplazar<T>(ObservableCollection<T> destino, IEnumerable<T> origen)
    {
        destino.Clear();
        foreach (T item in origen)
            destino.Add(item);
    }
}
