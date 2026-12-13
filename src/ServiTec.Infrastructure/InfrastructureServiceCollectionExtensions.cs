using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiTec.Application.Interfaces;
using ServiTec.Infrastructure.Persistence;
using ServiTec.Infrastructure.Services;

namespace ServiTec.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddServiTecInfrastructure(
        this IServiceCollection services,
        string sqliteConnectionString)
    {
        services.AddDbContextFactory<ServiTecDbContext>(options =>
            options.UseSqlite(sqliteConnectionString));

        services.AddSingleton<DatabaseInitializer>();

        services.AddTransient<IHotelService, HotelService>();
        services.AddTransient<IEquipoService, EquipoService>();
        services.AddTransient<ITecnicoService, TecnicoService>();
        services.AddTransient<IRepuestoService, RepuestoService>();
        services.AddTransient<INotificacionService, NotificacionService>();
        services.AddTransient<IOrdenTrabajoService, OrdenTrabajoService>();
        services.AddTransient<IReporteService, ReporteEfCoreService>();
        services.AddTransient<IReporteAdoNetService>(_ => new ReporteAdoNetService(sqliteConnectionString));

        return services;
    }
}
