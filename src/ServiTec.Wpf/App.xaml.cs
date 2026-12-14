using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ServiTec.Application;
using ServiTec.Infrastructure;
using ServiTec.Infrastructure.Persistence;
using ServiTec.ViewModels;

namespace ServiTec.Wpf;

// TODO: [31 - BLOQUE B/F] INYECCION DE DEPENDENCIAS (Composition Root): registra Application, Infrastructure, ViewModels y MainWindow.
public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        string dataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ServiTecCaribe");
        Directory.CreateDirectory(dataFolder);
        string dbPath = Path.Combine(dataFolder, "servitec_caribe.db");
        string connectionString = $"Data Source={dbPath}";

        var services = new ServiceCollection();
        services.AddServiTecApplication();
        services.AddServiTecInfrastructure(connectionString);

        services.AddTransient<OrdenesViewModel>();
        services.AddTransient<EquiposViewModel>();
        services.AddTransient<ReportesViewModel>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();

        var initializer = _serviceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAndSeedAsync();

        var mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.DataContext = mainViewModel;
        mainWindow.Show();

        await mainViewModel.InicializarAsync();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
