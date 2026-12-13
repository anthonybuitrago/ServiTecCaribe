using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ServiTec.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public MainViewModel(
        OrdenesViewModel ordenesViewModel,
        EquiposViewModel equiposViewModel,
        ReportesViewModel reportesViewModel)
    {
        Ordenes = ordenesViewModel;
        Equipos = equiposViewModel;
        Reportes = reportesViewModel;
        VistaActual = ordenesViewModel;
    }

    public OrdenesViewModel Ordenes { get; }
    public EquiposViewModel Equipos { get; }
    public ReportesViewModel Reportes { get; }

    [ObservableProperty]
    private ObservableObject _vistaActual;

    [ObservableProperty]
    private string _seccionActiva = "Ordenes";

    [ObservableProperty]
    private bool _inicializado;

    public async Task InicializarAsync()
    {
        if (Inicializado)
            return;

        await Ordenes.CargarAsync();
        await Equipos.CargarAsync();
        await Reportes.CargarReportesAsync();
        Inicializado = true;
    }

    [RelayCommand]
    private async Task NavegarAOrdenesAsync()
    {
        SeccionActiva = "Ordenes";
        VistaActual = Ordenes;
        await Ordenes.CargarAsync();
    }

    [RelayCommand]
    private async Task NavegarAEquiposAsync()
    {
        SeccionActiva = "Equipos";
        VistaActual = Equipos;
        await Equipos.CargarAsync();
    }

    [RelayCommand]
    private async Task NavegarAReportesAsync()
    {
        SeccionActiva = "Reportes";
        VistaActual = Reportes;
        await Reportes.CargarReportesAsync();
    }
}
