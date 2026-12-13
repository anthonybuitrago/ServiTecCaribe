using Microsoft.Extensions.DependencyInjection;
using ServiTec.Application;
using ServiTec.Infrastructure;
using ServiTec.Infrastructure.Persistence;
using ServiTec.ViewModels;

namespace ServiTec.Tests;

public class ViewModelsTests : IDisposable
{
    private readonly string _dbPath;
    private readonly ServiceProvider _sp;

    public ViewModelsTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"servitec_vm_{Guid.NewGuid():N}.db");
        var services = new ServiceCollection();
        services.AddServiTecApplication();
        services.AddServiTecInfrastructure($"Data Source={_dbPath}");
        services.AddTransient<OrdenesViewModel>();
        services.AddTransient<EquiposViewModel>();
        services.AddTransient<ReportesViewModel>();
        services.AddSingleton<MainViewModel>();

        _sp = services.BuildServiceProvider();
        _sp.GetRequiredService<DatabaseInitializer>().InitializeAndSeedAsync().GetAwaiter().GetResult();
    }

    public void Dispose()
    {
        _sp.Dispose();
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }

    [Fact]
    public async Task MainViewModel_InicializaTresVistasConDatosYComandosFuncionales()
    {
        var mainVm = _sp.GetRequiredService<MainViewModel>();
        await mainVm.InicializarAsync();

        Assert.True(mainVm.Inicializado);
        Assert.NotEmpty(mainVm.Ordenes.Ordenes);
        Assert.NotEmpty(mainVm.Equipos.Hoteles);
        Assert.NotEmpty(mainVm.Equipos.EquiposDelHotel);
        Assert.NotEmpty(mainVm.Reportes.HorasPorTecnico);
        Assert.True(mainVm.Reportes.ResultadosComparacionCoinciden);

        // Probar navegación mediante comandos generados por CommunityToolkit.Mvvm
        await mainVm.NavegarAEquiposCommand.ExecuteAsync(null);
        Assert.Equal("Equipos", mainVm.SeccionActiva);
        Assert.Same(mainVm.Equipos, mainVm.VistaActual);

        await mainVm.NavegarAReportesCommand.ExecuteAsync(null);
        Assert.Equal("Reportes", mainVm.SeccionActiva);
        Assert.Same(mainVm.Reportes, mainVm.VistaActual);
    }

    [Fact]
    public async Task EquiposViewModel_TrasladoYRetornoDeAireAcondicionadoFuncionaCorrectamente()
    {
        var equiposVm = _sp.GetRequiredService<EquiposViewModel>();
        await equiposVm.CargarCommand.ExecuteAsync(null);

        var paradisus = equiposVm.Hoteles.First(h => h.Nombre.Contains("Paradisus"));
        equiposVm.HotelSeleccionado = paradisus;
        await Task.Delay(150);
        await equiposVm.CargarCommand.ExecuteAsync(null);

        var acEnHotel = equiposVm.EquiposDelHotel.FirstOrDefault(e => e.EsTrasladable && !e.EnTaller);
        Assert.NotNull(acEnHotel);

        equiposVm.EquipoSeleccionado = acEnHotel;
        equiposVm.MotivoTraslado = "Cambio de rodamientos en taller";
        await equiposVm.TrasladarAlTallerCommand.ExecuteAsync(null);

        Assert.Empty(equiposVm.MensajeError);
        var actualizado = equiposVm.EquiposDelHotel.First(e => e.Id == acEnHotel.Id);
        Assert.True(actualizado.EnTaller);

        equiposVm.EquipoSeleccionado = actualizado;
        await equiposVm.RetornarAlHotelCommand.ExecuteAsync(null);

        Assert.Empty(equiposVm.MensajeError);
        Assert.False(equiposVm.EquiposDelHotel.First(e => e.Id == acEnHotel.Id).EnTaller);
    }
}
