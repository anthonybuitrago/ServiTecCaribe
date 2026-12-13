using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;

namespace ServiTec.ViewModels;

public partial class EquiposViewModel : ObservableObject
{
    private readonly IHotelService _hotelService;
    private readonly IEquipoService _equipoService;

    public EquiposViewModel(IHotelService hotelService, IEquipoService equipoService)
    {
        _hotelService = hotelService;
        _equipoService = equipoService;
    }

    public ObservableCollection<HotelDto> Hoteles { get; } = [];
    public ObservableCollection<EquipoDto> EquiposDelHotel { get; } = [];

    public IReadOnlyList<TipoEquipoCatalogo> TiposEquipo { get; } = Enum.GetValues<TipoEquipoCatalogo>();

    [ObservableProperty]
    private HotelDto? _hotelSeleccionado;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TrasladarAlTallerCommand))]
    [NotifyCanExecuteChangedFor(nameof(RetornarAlHotelCommand))]
    private EquipoDto? _equipoSeleccionado;

    [ObservableProperty]
    private string _motivoTraslado = "Revisión y calibración en taller";

    // Campos para registrar un nuevo equipo en el hotel seleccionado
    [ObservableProperty]
    private TipoEquipoCatalogo _nuevoTipoEquipo = TipoEquipoCatalogo.AireAcondicionado;

    [ObservableProperty]
    private string _nuevoNumeroSerie = string.Empty;

    [ObservableProperty]
    private string _nuevaMarca = string.Empty;

    [ObservableProperty]
    private string _nuevaUbicacion = string.Empty;

    [ObservableProperty]
    private DateTime _nuevaFechaInstalacion = DateTime.Today;

    [ObservableProperty]
    private int _nuevoCapacidadBtu = 36000;

    [ObservableProperty]
    private string _nuevoTipoRefrigerante = "R-410A";

    [ObservableProperty]
    private double _nuevaPresionBar = 10.0;

    [ObservableProperty]
    private int _nuevoNumeroPisos = 8;

    [ObservableProperty]
    private double _nuevaTempMinC = -4.0;

    [ObservableProperty]
    private double _nuevaTempMaxC = 2.0;

    [ObservableProperty]
    private int _nuevaPotenciaKva = 250;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CargarCommand))]
    [NotifyCanExecuteChangedFor(nameof(RegistrarEquipoCommand))]
    [NotifyCanExecuteChangedFor(nameof(TrasladarAlTallerCommand))]
    [NotifyCanExecuteChangedFor(nameof(RetornarAlHotelCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _mensajeEstado = string.Empty;

    [ObservableProperty]
    private string _mensajeError = string.Empty;

    partial void OnHotelSeleccionadoChanged(HotelDto? value)
    {
        if (value is not null)
            _ = CargarEquiposDelHotelAsync(value.Id);
    }

    [RelayCommand(CanExecute = nameof(NoEstaOcupado))]
    public async Task CargarAsync()
    {
        await EjecutarAsync(async () =>
        {
            int? hotelActualId = HotelSeleccionado?.Id;
            var hoteles = await _hotelService.ObtenerTodosAsync();

            Hoteles.Clear();
            foreach (var h in hoteles)
                Hoteles.Add(h);

            HotelSeleccionado = hotelActualId.HasValue
                ? Hoteles.FirstOrDefault(h => h.Id == hotelActualId.Value) ?? Hoteles.FirstOrDefault()
                : Hoteles.FirstOrDefault();

            if (HotelSeleccionado is not null)
                await CargarEquiposInternoAsync(HotelSeleccionado.Id);
        });
    }

    private async Task CargarEquiposDelHotelAsync(int hotelId)
    {
        if (IsBusy)
            return;

        await EjecutarAsync(() => CargarEquiposInternoAsync(hotelId));
    }

    private async Task CargarEquiposInternoAsync(int hotelId)
    {
        int? equipoId = EquipoSeleccionado?.Id;
        var equipos = await _equipoService.ObtenerPorHotelAsync(hotelId);

        EquiposDelHotel.Clear();
        foreach (var e in equipos)
            EquiposDelHotel.Add(e);

        EquipoSeleccionado = equipoId.HasValue
            ? EquiposDelHotel.FirstOrDefault(e => e.Id == equipoId.Value) ?? EquiposDelHotel.FirstOrDefault()
            : EquiposDelHotel.FirstOrDefault();

        MensajeEstado = $"{EquiposDelHotel.Count} equipo(s) registrados en {HotelSeleccionado?.Nombre}.";
    }

    [RelayCommand(CanExecute = nameof(NoEstaOcupado))]
    private async Task RegistrarEquipoAsync()
    {
        if (HotelSeleccionado is null)
        {
            MensajeError = "Seleccione un hotel para registrar el equipo.";
            return;
        }

        await EjecutarAsync(async () =>
        {
            var request = new CrearEquipoRequest(
                HotelSeleccionado.Id,
                NuevoTipoEquipo,
                NuevoNumeroSerie,
                NuevaMarca,
                NuevaUbicacion,
                NuevaFechaInstalacion,
                CapacidadBtu: NuevoCapacidadBtu,
                TipoRefrigerante: NuevoTipoRefrigerante,
                PresionMaximaBar: NuevaPresionBar,
                NumeroPisos: NuevoNumeroPisos,
                TemperaturaMinimaC: NuevaTempMinC,
                TemperaturaMaximaC: NuevaTempMaxC,
                PotenciaKva: NuevaPotenciaKva);

            var creado = await _equipoService.CrearAsync(request);
            NuevoNumeroSerie = string.Empty;
            NuevaMarca = string.Empty;
            NuevaUbicacion = string.Empty;

            await CargarEquiposInternoAsync(HotelSeleccionado.Id);
            EquipoSeleccionado = EquiposDelHotel.FirstOrDefault(e => e.Id == creado.Id);
            MensajeEstado = $"Equipo {creado.NumeroSerie} ({creado.TipoEquipo}) registrado.";
        });
    }

    private bool PuedeTrasladarAlTaller()
        => !IsBusy && EquipoSeleccionado is { EsTrasladable: true, EnTaller: false };

    [RelayCommand(CanExecute = nameof(PuedeTrasladarAlTaller))]
    private async Task TrasladarAlTallerAsync()
    {
        if (EquipoSeleccionado is null || HotelSeleccionado is null)
            return;

        int equipoId = EquipoSeleccionado.Id;
        int hotelId = HotelSeleccionado.Id;
        string motivo = MotivoTraslado;

        await EjecutarAsync(async () =>
        {
            await _equipoService.TrasladarAlTallerAsync(equipoId, motivo);
            await CargarEquiposInternoAsync(hotelId);
            MensajeEstado = $"Equipo trasladado al taller: {motivo}.";
        });
    }

    private bool PuedeRetornarAlHotel()
        => !IsBusy && EquipoSeleccionado is { EsTrasladable: true, EnTaller: true };

    [RelayCommand(CanExecute = nameof(PuedeRetornarAlHotel))]
    private async Task RetornarAlHotelAsync()
    {
        if (EquipoSeleccionado is null || HotelSeleccionado is null)
            return;

        int equipoId = EquipoSeleccionado.Id;
        int hotelId = HotelSeleccionado.Id;

        await EjecutarAsync(async () =>
        {
            await _equipoService.RetornarAlHotelAsync(equipoId);
            await CargarEquiposInternoAsync(hotelId);
            MensajeEstado = "Equipo retornado al hotel desde taller.";
        });
    }

    private bool NoEstaOcupado() => !IsBusy;

    private async Task EjecutarAsync(Func<Task> accion)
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
            TrasladarAlTallerCommand.NotifyCanExecuteChanged();
            RetornarAlHotelCommand.NotifyCanExecuteChanged();
        }
    }
}
