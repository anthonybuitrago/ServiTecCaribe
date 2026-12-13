using Microsoft.Extensions.DependencyInjection;
using ServiTec.Application.Observadores;
using ServiTec.Application.Prioridades;
using ServiTec.Application.Prioridades.Reglas;

namespace ServiTec.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddServiTecApplication(this IServiceCollection services)
    {
        services.AddSingleton<IReglaPrioridad, ReglaPlantaElectricaPremiumCritica>();
        services.AddSingleton<IReglaPrioridad, ReglaAscensorPrioridadAlta>();
        services.AddSingleton<IReglaPrioridad, ReglaCamaraFrigorificaPrioridadAlta>();
        services.AddSingleton<IReglaPrioridad, ReglaHotelPremiumPrioridadAlta>();
        services.AddSingleton<IReglaPrioridad, ReglaGarantiaFabricaPrioridadMedia>();
        services.AddSingleton<IReglaPrioridad, ReglaPrioridadPorDefecto>();
        services.AddSingleton<IEvaluadorPrioridad, EvaluadorPrioridad>();

        services.AddTransient<IObservadorCierreOrden, ActualizadorInventarioObserver>();
        services.AddTransient<IObservadorCierreOrden, NotificadorHotelObserver>();

        return services;
    }
}
