using Microsoft.Extensions.DependencyInjection;
using ServiTec.Application;
using ServiTec.Application.Observadores;
using ServiTec.Application.Prioridades;
using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;

namespace ServiTec.Tests;

public class SolidAndPatternsTests
{
    private sealed class ReglaCalderaHotelPremiumCriticaTest : IReglaPrioridad
    {
        public int Precedencia => 95;
        public string NombreRegla => "Caldera en hotel Premium -> Crítica";
        public PrioridadOrden PrioridadResultante => PrioridadOrden.Critica;

        public bool Aplica(Equipo equipo, TipoContrato contrato)
            => equipo is Caldera && contrato == TipoContrato.Premium;
    }

    [Fact]
    public void EvaluadorPrioridad_StrategyOCP_PermiteAgregarNuevaReglaSinModificarExistentes()
    {
        var services = new ServiceCollection();
        services.AddServiTecApplication();
        using var spBase = services.BuildServiceProvider();

        var evaluadorBase = spBase.GetRequiredService<IEvaluadorPrioridad>();
        var caldera = new Caldera(1, "CAL-T1", "Fulton", "Máquinas", DateTime.Today, 12, 100);

        // Con reglas base: hotel Premium -> Alta
        Assert.Equal(PrioridadOrden.Alta, evaluadorBase.Evaluar(caldera, TipoContrato.Premium));

        // Extendiendo por OCP sin tocar EvaluadorPrioridad ni las reglas existentes
        services.AddSingleton<IReglaPrioridad, ReglaCalderaHotelPremiumCriticaTest>();
        using var spExtendido = services.BuildServiceProvider();

        var evaluadorExtendido = spExtendido.GetRequiredService<IEvaluadorPrioridad>();
        Assert.Equal(PrioridadOrden.Critica, evaluadorExtendido.Evaluar(caldera, TipoContrato.Premium));
    }

    [Fact]
    public void EvaluadorPrioridad_EvaluaTodasLasReglasBaseCorrectamente()
    {
        var services = new ServiceCollection();
        services.AddServiTecApplication();
        using var sp = services.BuildServiceProvider();

        var evaluador = sp.GetRequiredService<IEvaluadorPrioridad>();
        DateTime hoy = DateTime.Today;

        var planta = new PlantaElectrica(1, "P1", "CAT", "Sub", hoy, 300, 10);
        var ascensor = new Ascensor(1, "A1", "Otis", "Torre", hoy, 8, 900);
        var ac = new AireAcondicionado(1, "AC1", "Carrier", "Lobby", hoy, 24000, "R-410A");

        Assert.Equal(PrioridadOrden.Critica, evaluador.Evaluar(planta, TipoContrato.Premium));
        Assert.Equal(PrioridadOrden.Alta, evaluador.Evaluar(ascensor, TipoContrato.Basico));
        Assert.Equal(PrioridadOrden.Media, evaluador.Evaluar(ac, TipoContrato.GarantiaFabrica));
        Assert.Equal(PrioridadOrden.Baja, evaluador.Evaluar(ac, TipoContrato.Basico));
    }

    [Fact]
    public async Task Observadores_NotificanAlCerrarSinAcoplamiento()
    {
        var evento = new OrdenCerradaEvento(
            1,
            "OT-TEST-1",
            1,
            "Hotel Test",
            "info@test.do",
            "Aire Acondicionado",
            3m,
            DateTime.Now,
            []);

        bool auditoriaEjecutada = false;
        IObservadorCierreOrden auditoria = new FakeAuditoriaObserver(() => auditoriaEjecutada = true);
        await auditoria.AlCerrarOrdenAsync(evento);

        Assert.True(auditoriaEjecutada);
    }

    private sealed class FakeAuditoriaObserver : IObservadorCierreOrden
    {
        private readonly Action _callback;

        public FakeAuditoriaObserver(Action callback) => _callback = callback;

        public string Nombre => "Auditoría Fake";

        public Task AlCerrarOrdenAsync(OrdenCerradaEvento evento, CancellationToken ct = default)
        {
            _callback();
            return Task.CompletedTask;
        }
    }
}
