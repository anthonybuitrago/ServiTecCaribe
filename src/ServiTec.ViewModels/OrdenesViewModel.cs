using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Enums;

namespace ServiTec.ViewModels;

// TODO: [30 - BLOQUE F] MVVM (CommunityToolkit.Mvvm 8.4.2): ObservableObject, [ObservableProperty], [RelayCommand], partial, async y sin WPF (reutilizable en movil).
public partial class OrdenesViewModel : ObservableObject
{
    private readonly IOrdenTrabajoService _ordenService;
    private readonly IEquipoService _equipoService;
    private readonly ITecnicoService _tecnicoService;
    private readonly IRepuestoService _repuestoService;

    public OrdenesViewModel(
        IOrdenTrabajoService ordenService,
        IEquipoService equipoService,
        ITecnicoService tecnicoService,
        IRepuestoService repuestoService)
    {
        _ordenService = ordenService;
        _equipoService = equipoService;
        _tecnicoService = tecnicoService;
        _repuestoService = repuestoService;
    }

    public ObservableCollection<OrdenTrabajoDto> Ordenes { get; } = [];
    public ObservableCollection<EquipoDto> EquiposDisponibles { get; } = [];
    public ObservableCollection<TecnicoDto> TecnicosActivos { get; } = [];
    public ObservableCollection<RepuestoDto> RepuestosDisponibles { get; } = [];

    public IReadOnlyList<string> FiltrosEstado { get; } =
        ["Todas", "Abierta", "Asignada", "EnProceso", "Cerrada"];

    [ObservableProperty]
    private string _filtroEstadoSeleccionado = "Todas";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AsignarTecnicoCommand))]
    [NotifyCanExecuteChangedFor(nameof(IniciarTrabajoCommand))]
    [NotifyCanExecuteChangedFor(nameof(RegistrarTemperaturaCommand))]
    [NotifyCanExecuteChangedFor(nameof(AgregarRepuestoCommand))]
    [NotifyCanExecuteChangedFor(nameof(CerrarOrdenCommand))]
    private OrdenTrabajoDto? _ordenSeleccionada;

    [ObservableProperty]
    private EquipoDto? _equipoParaNuevaOrden;

    [ObservableProperty]
    private string _nuevaDescripcionFalla = string.Empty;

    [ObservableProperty]
    private DateTime _nuevaFechaLimite = DateTime.Today.AddDays(3);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AsignarTecnicoCommand))]
    private TecnicoDto? _tecnicoParaAsignar;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AgregarRepuestoCommand))]
    private RepuestoDto? _repuestoParaAgregar;

    [ObservableProperty]
    private int _cantidadRepuesto = 1;

    [ObservableProperty]
    private double _temperaturaVisitaC = 2.0;

    [ObservableProperty]
    private decimal _horasParaCerrar = 2.5m;

    [ObservableProperty]
    private string _observacionesParaCerrar = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CargarCommand))]
    [NotifyCanExecuteChangedFor(nameof(CrearOrdenCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _mensajeEstado = string.Empty;

    [ObservableProperty]
    private string _mensajeError = string.Empty;

    partial void OnFiltroEstadoSeleccionadoChanged(string value)
    {
        _ = CargarOrdenesAsync();
    }

    partial void OnOrdenSeleccionadaChanged(OrdenTrabajoDto? value)
    {
        if (value is null)
            return;

        if (value.TemperaturaRegistradaEnVisitaC.HasValue)
            TemperaturaVisitaC = value.TemperaturaRegistradaEnVisitaC.Value;

        if (value.TecnicoAsignadoId.HasValue)
            TecnicoParaAsignar = TecnicosActivos.FirstOrDefault(t => t.Id == value.TecnicoAsignadoId.Value);
    }

    [RelayCommand(CanExecute = nameof(PuedeEjecutarOperacionGeneral))]
    public async Task CargarAsync()
    {
        await EjecutarConEstadoAsync(async () =>
        {
            var equiposTask = _equipoService.ObtenerTodosAsync();
            var tecnicosTask = _tecnicoService.ObtenerActivosAsync();
            var repuestosTask = _repuestoService.ObtenerTodosAsync();

            await Task.WhenAll(equiposTask, tecnicosTask, repuestosTask);

            ReemplazarColeccion(EquiposDisponibles, equiposTask.Result);
            ReemplazarColeccion(TecnicosActivos, tecnicosTask.Result);
            ReemplazarColeccion(RepuestosDisponibles, repuestosTask.Result);

            EquipoParaNuevaOrden ??= EquiposDisponibles.FirstOrDefault();
            TecnicoParaAsignar ??= TecnicosActivos.FirstOrDefault();
            RepuestoParaAgregar ??= RepuestosDisponibles.FirstOrDefault();

            await CargarOrdenesInternoAsync();
            MensajeEstado = $"Órdenes cargadas: {Ordenes.Count}.";
        });
    }

    private async Task CargarOrdenesAsync()
    {
        if (IsBusy)
            return;

        await EjecutarConEstadoAsync(CargarOrdenesInternoAsync);
    }

    private async Task CargarOrdenesInternoAsync()
    {
        EstadoOrden? filtro = FiltroEstadoSeleccionado switch
        {
            "Abierta" => EstadoOrden.Abierta,
            "Asignada" => EstadoOrden.Asignada,
            "EnProceso" => EstadoOrden.EnProceso,
            "Cerrada" => EstadoOrden.Cerrada,
            _ => null
        };

        int? idSeleccionado = OrdenSeleccionada?.Id;
        var ordenes = await _ordenService.ObtenerTodasAsync(filtro);
        ReemplazarColeccion(Ordenes, ordenes);

        OrdenSeleccionada = idSeleccionado.HasValue
            ? Ordenes.FirstOrDefault(o => o.Id == idSeleccionado.Value) ?? Ordenes.FirstOrDefault()
            : Ordenes.FirstOrDefault();
    }

    [RelayCommand(CanExecute = nameof(PuedeEjecutarOperacionGeneral))]
    private async Task CrearOrdenAsync()
    {
        if (EquipoParaNuevaOrden is null)
        {
            MensajeError = "Seleccione un equipo antes de crear la orden.";
            return;
        }

        await EjecutarConEstadoAsync(async () =>
        {
            var creada = await _ordenService.CrearOrdenAsync(new CrearOrdenRequest(
                EquipoParaNuevaOrden.Id,
                NuevaDescripcionFalla,
                NuevaFechaLimite));

            NuevaDescripcionFalla = string.Empty;
            await CargarOrdenesInternoAsync();
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == creada.Id) ?? OrdenSeleccionada;
            MensajeEstado = $"Orden {creada.Codigo} creada con prioridad {creada.Prioridad}.";
        });
    }

    private bool PuedeAsignarTecnico()
        => !IsBusy &&
           OrdenSeleccionada is not null &&
           TecnicoParaAsignar is not null &&
           OrdenSeleccionada.Estado is EstadoOrden.Abierta or EstadoOrden.Asignada;

    [RelayCommand(CanExecute = nameof(PuedeAsignarTecnico))]
    private async Task AsignarTecnicoAsync()
    {
        if (OrdenSeleccionada is null || TecnicoParaAsignar is null)
            return;

        int ordenId = OrdenSeleccionada.Id;
        int tecnicoId = TecnicoParaAsignar.Id;

        await EjecutarConEstadoAsync(async () =>
        {
            var actualizada = await _ordenService.AsignarTecnicoAsync(ordenId, tecnicoId);
            await CargarOrdenesInternoAsync();
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == actualizada.Id);
            MensajeEstado = $"Técnico {actualizada.TecnicoNombre} asignado a {actualizada.Codigo}.";
        });
    }

    private bool PuedeIniciarTrabajo()
        => !IsBusy && OrdenSeleccionada?.Estado == EstadoOrden.Asignada;

    [RelayCommand(CanExecute = nameof(PuedeIniciarTrabajo))]
    private async Task IniciarTrabajoAsync()
    {
        if (OrdenSeleccionada is null)
            return;

        int ordenId = OrdenSeleccionada.Id;
        await EjecutarConEstadoAsync(async () =>
        {
            var actualizada = await _ordenService.IniciarTrabajoAsync(ordenId);
            await CargarOrdenesInternoAsync();
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == actualizada.Id);
            MensajeEstado = $"Orden {actualizada.Codigo} pasada a estado En Proceso.";
        });
    }

    private bool PuedeRegistrarTemperatura()
        => !IsBusy &&
           OrdenSeleccionada is not null &&
           OrdenSeleccionada.EquipoRegistraTemperatura &&
           OrdenSeleccionada.Estado is EstadoOrden.Asignada or EstadoOrden.EnProceso;

    [RelayCommand(CanExecute = nameof(PuedeRegistrarTemperatura))]
    private async Task RegistrarTemperaturaAsync()
    {
        if (OrdenSeleccionada is null)
            return;

        int ordenId = OrdenSeleccionada.Id;
        double temp = TemperaturaVisitaC;

        await EjecutarConEstadoAsync(async () =>
        {
            var actualizada = await _ordenService.RegistrarTemperaturaVisitaAsync(ordenId, temp);
            await CargarOrdenesInternoAsync();
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == actualizada.Id);
            MensajeEstado = $"Temperatura de {temp:0.#} °C registrada en {actualizada.Codigo}.";
        });
    }

    private bool PuedeAgregarRepuesto()
        => !IsBusy &&
           OrdenSeleccionada is not null &&
           RepuestoParaAgregar is not null &&
           OrdenSeleccionada.Estado != EstadoOrden.Cerrada;

    [RelayCommand(CanExecute = nameof(PuedeAgregarRepuesto))]
    private async Task AgregarRepuestoAsync()
    {
        if (OrdenSeleccionada is null || RepuestoParaAgregar is null)
            return;

        int ordenId = OrdenSeleccionada.Id;
        int repuestoId = RepuestoParaAgregar.Id;
        int cantidad = CantidadRepuesto;

        await EjecutarConEstadoAsync(async () =>
        {
            var actualizada = await _ordenService.AgregarRepuestoAsync(ordenId, repuestoId, cantidad);
            await CargarOrdenesInternoAsync();
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == actualizada.Id);
            MensajeEstado = $"Repuesto agregado a la orden {actualizada.Codigo}.";
        });
    }

    private bool PuedeCerrarOrden()
        => !IsBusy && OrdenSeleccionada?.Estado == EstadoOrden.EnProceso;

    [RelayCommand(CanExecute = nameof(PuedeCerrarOrden))]
    private async Task CerrarOrdenAsync()
    {
        if (OrdenSeleccionada is null)
            return;

        int ordenId = OrdenSeleccionada.Id;
        decimal horas = HorasParaCerrar;
        string obs = ObservacionesParaCerrar;

        await EjecutarConEstadoAsync(async () =>
        {
            var cerrada = await _ordenService.CerrarOrdenAsync(new CerrarOrdenRequest(ordenId, horas, obs));
            ObservacionesParaCerrar = string.Empty;

            var repuestos = await _repuestoService.ObtenerTodosAsync();
            ReemplazarColeccion(RepuestosDisponibles, repuestos);
            RepuestoParaAgregar ??= RepuestosDisponibles.FirstOrDefault();

            await CargarOrdenesInternoAsync();
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == cerrada.Id);
            MensajeEstado = $"Orden {cerrada.Codigo} cerrada. Inventario actualizado y hotel notificado.";
        });
    }

    private bool PuedeEjecutarOperacionGeneral() => !IsBusy;

    private async Task EjecutarConEstadoAsync(Func<Task> accion)
    {
        MensajeError = string.Empty;
        IsBusy = true;
        try
        {
            await accion();
        }
        catch (Exception ex)
        {
            MensajeError = ex.Message;
        }
        finally
        {
            IsBusy = false;
            NotificarComandos();
        }
    }

    private void NotificarComandos()
    {
        AsignarTecnicoCommand.NotifyCanExecuteChanged();
        IniciarTrabajoCommand.NotifyCanExecuteChanged();
        RegistrarTemperaturaCommand.NotifyCanExecuteChanged();
        AgregarRepuestoCommand.NotifyCanExecuteChanged();
        CerrarOrdenCommand.NotifyCanExecuteChanged();
    }

    private static void ReemplazarColeccion<T>(ObservableCollection<T> destino, IEnumerable<T> nuevos)
    {
        destino.Clear();
        foreach (T item in nuevos)
            destino.Add(item);
    }
}
