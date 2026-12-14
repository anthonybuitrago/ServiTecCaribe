using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiTec.Application;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Infrastructure;
using ServiTec.Infrastructure.Persistence;
using ServiTec.Infrastructure.Services;
using Xunit.Abstractions;

namespace ServiTec.Tests;

// TODO: [33 - PRUEBAS] PRUEBAS XUNIT: verifica migraciones, SQL generado en SQLite, paridad EF Core vs ADO.NET y concurrencia de DbContextFactory.
public class PersistenceAndReportsTests : IDisposable
{
    private readonly string _dbPath;
    private readonly string _connectionString;
    private readonly ServiceProvider _sp;
    private readonly ITestOutputHelper _output;

    public PersistenceAndReportsTests(ITestOutputHelper output)
    {
        _output = output;
        _dbPath = Path.Combine(Path.GetTempPath(), $"servitec_test_{Guid.NewGuid():N}.db");
        _connectionString = $"Data Source={_dbPath}";

        var services = new ServiceCollection();
        services.AddServiTecApplication();
        services.AddServiTecInfrastructure(_connectionString);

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
    public async Task ReportesLinq_SeEjecutanEnBaseDeDatos_YDevuelvenDatosConsistentes()
    {
        var reporteService = _sp.GetRequiredService<IReporteService>();

        var horas = await reporteService.ObtenerHorasPorTecnicoAsync();
        var fallas = await reporteService.ObtenerEquiposConMasFallasAsync();
        var costos = await reporteService.ObtenerCostoRepuestosPorHotelAsync();
        var vencidas = await reporteService.ObtenerOrdenesVencidasAsync();

        Assert.NotEmpty(horas);
        Assert.NotEmpty(fallas);
        Assert.NotEmpty(costos);
        Assert.NotEmpty(vencidas);

        Assert.True(horas.SequenceEqual(horas.OrderByDescending(h => h.TotalHoras).ThenBy(h => h.TecnicoNombre)));
        Assert.True(costos.SequenceEqual(costos.OrderByDescending(c => c.CostoTotalRepuestos).ThenBy(c => c.HotelNombre)));
    }

    [Fact]
    public async Task ReportesLinq_GeneranSqlConGroupBySumCountYWhereEnSqlite()
    {
        var sqlLogs = new List<string>();
        var options = new DbContextOptionsBuilder<ServiTecDbContext>()
            .UseSqlite(_connectionString)
            .LogTo(msg => sqlLogs.Add(msg), Microsoft.Extensions.Logging.LogLevel.Information)
            .Options;

        var factory = new TestDbContextFactory(options);
        var reporteService = new ReporteEfCoreService(factory);

        await reporteService.ObtenerHorasPorTecnicoAsync();
        await reporteService.ObtenerEquiposConMasFallasAsync();
        await reporteService.ObtenerCostoRepuestosPorHotelAsync();
        await reporteService.ObtenerOrdenesVencidasAsync();

        string allSql = string.Join("\n", sqlLogs);
        _output.WriteLine(allSql);
        Assert.Contains("GROUP BY", allSql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("SUM(", allSql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("COUNT(", allSql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ORDER BY", allSql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("WHERE", allSql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Comparacion_EfCoreYAdoNet_DevuelvenExactamenteLosMismosResultados()
    {
        var efService = _sp.GetRequiredService<IReporteService>();
        var adoService = _sp.GetRequiredService<IReporteAdoNetService>();

        var swEf = System.Diagnostics.Stopwatch.StartNew();
        var resultadoEf = await efService.ObtenerCostoRepuestosPorHotelAsync();
        swEf.Stop();

        var swAdo = System.Diagnostics.Stopwatch.StartNew();
        var resultadoAdo = await adoService.ObtenerCostoRepuestosPorHotelAdoNetAsync();
        swAdo.Stop();

        _output.WriteLine($"EF Core: {swEf.Elapsed.TotalMilliseconds:0.##} ms | ADO.NET: {swAdo.Elapsed.TotalMilliseconds:0.##} ms");
        Assert.Equal(resultadoEf.Count, resultadoAdo.Count);
        Assert.True(resultadoEf.SequenceEqual(resultadoAdo));
    }

    [Fact]
    public async Task FlujoCompletoCierreOrden_DescuentaInventarioYRegistraNotificacion()
    {
        var ordenService = _sp.GetRequiredService<IOrdenTrabajoService>();
        var repuestoService = _sp.GetRequiredService<IRepuestoService>();
        var notifService = _sp.GetRequiredService<INotificacionService>();
        var equipoService = _sp.GetRequiredService<IEquipoService>();
        var tecnicoService = _sp.GetRequiredService<ITecnicoService>();

        var camara = (await equipoService.ObtenerTodosAsync()).First(e => e.RegistraTemperatura);
        var tecnico = (await tecnicoService.ObtenerActivosAsync()).First();
        var repuestoAntes = (await repuestoService.ObtenerTodosAsync()).First(r => r.StockDisponible >= 2);
        int notifAntes = (await notifService.ObtenerRecientesAsync(100)).Count;

        var orden = await ordenService.CrearOrdenAsync(new CrearOrdenRequest(
            camara.Id,
            "Prueba integral de flujo de cierre",
            DateTime.Today.AddDays(2)));

        await ordenService.AsignarTecnicoAsync(orden.Id, tecnico.Id);
        await ordenService.IniciarTrabajoAsync(orden.Id);
        await ordenService.RegistrarTemperaturaVisitaAsync(orden.Id, -1.2);
        await ordenService.AgregarRepuestoAsync(orden.Id, repuestoAntes.Id, 2);

        var cerrada = await ordenService.CerrarOrdenAsync(new CerrarOrdenRequest(
            orden.Id,
            3.25m,
            "Cierre verificado en prueba"));

        var repuestoDespues = (await repuestoService.ObtenerTodosAsync()).First(r => r.Id == repuestoAntes.Id);
        int notifDespues = (await notifService.ObtenerRecientesAsync(100)).Count;

        Assert.Equal(Domain.Enums.EstadoOrden.Cerrada, cerrada.Estado);
        Assert.Equal(repuestoAntes.StockDisponible - 2, repuestoDespues.StockDisponible);
        Assert.Equal(notifAntes + 1, notifDespues);
    }

    [Fact]
    public async Task DbContextFactory_SoportaConsultasConcurrentesSinConflictos()
    {
        var ordenService = _sp.GetRequiredService<IOrdenTrabajoService>();
        var equipoService = _sp.GetRequiredService<IEquipoService>();
        var reporteService = _sp.GetRequiredService<IReporteService>();

        await Task.WhenAll(
            ordenService.ObtenerTodasAsync(),
            equipoService.ObtenerTodosAsync(),
            reporteService.ObtenerHorasPorTecnicoAsync(),
            reporteService.ObtenerCostoRepuestosPorHotelAsync(),
            reporteService.ObtenerOrdenesVencidasAsync());
    }

    private sealed class TestDbContextFactory : IDbContextFactory<ServiTecDbContext>
    {
        private readonly DbContextOptions<ServiTecDbContext> _options;

        public TestDbContextFactory(DbContextOptions<ServiTecDbContext> options) => _options = options;

        public ServiTecDbContext CreateDbContext() => new(_options);
    }
}
