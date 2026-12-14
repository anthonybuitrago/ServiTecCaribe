using Microsoft.EntityFrameworkCore;
using ServiTec.Application.Prioridades;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;

namespace ServiTec.Infrastructure.Persistence;

public sealed class DatabaseInitializer
{
    private readonly IDbContextFactory<ServiTecDbContext> _dbFactory;
    private readonly IEvaluadorPrioridad _evaluadorPrioridad;

    public DatabaseInitializer(
        IDbContextFactory<ServiTecDbContext> dbFactory,
        IEvaluadorPrioridad evaluadorPrioridad)
    {
        _dbFactory = dbFactory;
        _evaluadorPrioridad = evaluadorPrioridad;
    }

    // TODO: [22 - BLOQUE D] MIGRACIONES EF CORE: MigrateAsync() crea SQLite por migraciones + datos semilla.
    public async Task InitializeAndSeedAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await db.Database.MigrateAsync(ct);

        if (await db.Hoteles.AnyAsync(ct))
            return;

        DateTime hoy = DateTime.Today;

        // 1. Hoteles en Punta Cana
        var hotelParadisus = new Hotel("Paradisus Palma Real", "Playa Bávaro, Punta Cana", "mantenimiento@paradisus.do", "809-552-1001", TipoContrato.Premium);
        var hotelPrincess = new Hotel("Bávaro Princess Resort", "Av. Barceló Km 12, Punta Cana", "ingenieria@bavaroprincess.do", "809-552-2040", TipoContrato.Basico);
        var hotelSecrets = new Hotel("Secrets Cap Cana", "Juanillo, Cap Cana", "operaciones@secretscapcana.do", "809-552-3300", TipoContrato.Premium);
        var hotelLopesan = new Hotel("Lopesan Costa Bávaro", "Blvd. Turístico del Este, Bávaro", "soporte@lopesanbavaro.do", "809-552-4410", TipoContrato.GarantiaFabrica);

        db.Hoteles.AddRange(hotelParadisus, hotelPrincess, hotelSecrets, hotelLopesan);
        await db.SaveChangesAsync(ct);

        // 2. Equipos (los 5 tipos del escenario)
        var acParadisus = new AireAcondicionado(hotelParadisus.Id, "AC-PR-001", "Carrier", "Lobby Principal", hoy.AddMonths(-18), 48000, "R-410A");
        var caldParadisus = new Caldera(hotelParadisus.Id, "CAL-PR-002", "Cleaver-Brooks", "Cuarto de Máquinas Norte", hoy.AddMonths(-24), 12.5, 2400);
        var ascParadisus = new Ascensor(hotelParadisus.Id, "ASC-PR-003", "Otis", "Torre Central A", hoy.AddMonths(-30), 12, 1000);
        var camParadisus = new CamaraFrigorifica(hotelParadisus.Id, "CAM-PR-004", "Bitzer", "Cocina Buffet Principal", hoy.AddMonths(-14), -4.0, 2.0);
        var plaParadisus = new PlantaElectrica(hotelParadisus.Id, "PLA-PR-005", "Caterpillar", "Subestación Eléctrica 1", hoy.AddMonths(-36), 500, 680);

        var acPrincess = new AireAcondicionado(hotelPrincess.Id, "AC-BP-006", "Trane", "Salón de Eventos Coral", hoy.AddMonths(-10), 24000, "R-32");
        var camPrincess = new CamaraFrigorifica(hotelPrincess.Id, "CAM-BP-007", "Copeland", "Almacén de Carnes", hoy.AddMonths(-20), -18.0, -12.0);
        var caldPrincess = new Caldera(hotelPrincess.Id, "CAL-BP-008", "Fulton", "Lavandería Central", hoy.AddMonths(-16), 8.5, 1100);

        var ascSecrets = new Ascensor(hotelSecrets.Id, "ASC-SC-009", "Schindler", "Torre Preferencial", hoy.AddMonths(-22), 8, 900);
        var plaSecrets = new PlantaElectrica(hotelSecrets.Id, "PLA-SC-010", "Cummins", "Caseta Generadores", hoy.AddMonths(-28), 350, 520);

        var acLopesan = new AireAcondicionado(hotelLopesan.Id, "AC-LP-011", "Daikin", "Teatro Boulevard", hoy.AddMonths(-6), 36000, "R-410A");
        var camLopesan = new CamaraFrigorifica(hotelLopesan.Id, "CAM-LP-012", "Danfoss", "Cocina Mariscos", hoy.AddMonths(-5), 0.0, 4.0);

        acPrincess.TrasladarAlTaller(hoy.AddDays(-2), "Rebobinado de motor ventilador y limpieza química");

        db.Equipos.AddRange(
            acParadisus, caldParadisus, ascParadisus, camParadisus, plaParadisus,
            acPrincess, camPrincess, caldPrincess,
            ascSecrets, plaSecrets,
            acLopesan, camLopesan);
        await db.SaveChangesAsync(ct);

        // 3. Técnicos y certificaciones (incluye certificación vigente y una vencida para validar reglas)
        var tecMateo = new Tecnico("Mateo Ramírez", "Elevación y Calderas", "809-810-1101");
        var tecLucia = new Tecnico("Lucía Fernández", "Refrigeración Industrial", "809-810-2202");
        var tecCarlos = new Tecnico("Carlos Méndez", "Climatización y Generación", "809-810-3303");
        var tecSofia = new Tecnico("Sofía Guzmán", "Calderas y Vapor", "809-810-4404");
        var tecDiego = new Tecnico("Diego Pérez", "Mantenimiento General", "809-810-5505");

        db.Tecnicos.AddRange(tecMateo, tecLucia, tecCarlos, tecSofia, tecDiego);
        await db.SaveChangesAsync(ct);

        tecMateo.AgregarCertificacion(Ascensor.CertificacionAscensores, hoy.AddYears(-1), hoy.AddYears(1));
        tecMateo.AgregarCertificacion(Caldera.CertificacionCalderas, hoy.AddYears(-1), hoy.AddMonths(8));
        tecSofia.AgregarCertificacion(Caldera.CertificacionCalderas, hoy.AddMonths(-10), hoy.AddMonths(14));
        // Certificación vencida deliberadamente en Carlos para demostrar validación en asignación
        tecCarlos.AgregarCertificacion(Ascensor.CertificacionAscensores, hoy.AddYears(-2), hoy.AddDays(-15));

        await db.SaveChangesAsync(ct);

        // 4. Repuestos
        var repCompresor = new Repuesto("REP-COMP-01", "Compresor Scroll 48k BTU", 680.00m, 14);
        var repFiltro = new Repuesto("REP-FILT-02", "Filtro Deshidratador Industrial", 45.50m, 40);
        var repSensorTemp = new Repuesto("REP-SENS-03", "Sonda NTC Cámara Frigorífica", 62.00m, 25);
        var repValvula = new Repuesto("REP-VALV-04", "Válvula de Seguridad Vapor 15 bar", 215.00m, 10);
        var repContactor = new Repuesto("REP-CONT-05", "Contactor Trifásico 60A", 95.00m, 22);
        var repCableAcero = new Repuesto("REP-CABL-06", "Kit Sensores Puerta Ascensor", 185.00m, 12);
        var repFiltroAceite = new Repuesto("REP-ACEI-07", "Kit Filtros Diésel Generador", 140.00m, 18);
        var repRefrigerante = new Repuesto("REP-GAS-08", "Cilindro Refrigerante R-410A 11kg", 165.00m, 16);

        db.Repuestos.AddRange(repCompresor, repFiltro, repSensorTemp, repValvula, repContactor, repCableAcero, repFiltroAceite, repRefrigerante);
        await db.SaveChangesAsync(ct);

        // 5. Órdenes de trabajo cubriendo los 4 estados + órdenes vencidas
        OrdenTrabajo CrearOrden(string codigo, Equipo eq, Hotel h, string falla, DateTime creacion, DateTime limite)
            => new(codigo, eq, falla, _evaluadorPrioridad.Evaluar(eq, h.TipoContrato), creacion, limite);

        // Orden 1 - Cerrada (Paradisus, Planta eléctrica)
        var ot1 = CrearOrden("OT-2026-001", plaParadisus, hotelParadisus, "Transferencia automática con retardo de arranque", hoy.AddDays(-20), hoy.AddDays(-17));
        ot1.AsignarTecnico(tecCarlos, hoy.AddDays(-19));
        ot1.IniciarTrabajo(hoy.AddDays(-19));
        ot1.AgregarRepuesto(repFiltroAceite, 2);
        ot1.AgregarRepuesto(repContactor, 1);
        ot1.Cerrar(6.5m, "Cambio de filtros diésel, reemplazo de contactor y prueba bajo carga.", hoy.AddDays(-18));

        // Orden 2 - Cerrada (Paradisus, Ascensor)
        var ot2 = CrearOrden("OT-2026-002", ascParadisus, hotelParadisus, "Falla intermitente en sensor de puerta piso 7", hoy.AddDays(-16), hoy.AddDays(-14));
        ot2.AsignarTecnico(tecMateo, hoy.AddDays(-15));
        ot2.IniciarTrabajo(hoy.AddDays(-15));
        ot2.AgregarRepuesto(repCableAcero, 1);
        ot2.Cerrar(4.0m, "Reemplazo de kit óptico y calibración de cierre.", hoy.AddDays(-15));

        // Orden 3 - Cerrada (Paradisus, Cámara Frigorífica)
        var ot3 = CrearOrden("OT-2026-003", camParadisus, hotelParadisus, "Alarma por fluctuación térmica nocturna", hoy.AddDays(-14), hoy.AddDays(-11));
        ot3.AsignarTecnico(tecLucia, hoy.AddDays(-13));
        ot3.IniciarTrabajo(hoy.AddDays(-13));
        ot3.RegistrarTemperaturaVisita(-1.5, hoy.AddDays(-13));
        ot3.AgregarRepuesto(repSensorTemp, 2);
        ot3.AgregarRepuesto(repFiltro, 1);
        ot3.Cerrar(5.0m, "Cambio de sondas NTC y limpieza de evaporador.", hoy.AddDays(-12));

        // Orden 4 - Cerrada (Princess, Caldera)
        var ot4 = CrearOrden("OT-2026-004", caldPrincess, hotelPrincess, "Pérdida leve de presión en línea de retorno", hoy.AddDays(-12), hoy.AddDays(-9));
        ot4.AsignarTecnico(tecSofia, hoy.AddDays(-11));
        ot4.IniciarTrabajo(hoy.AddDays(-11));
        ot4.AgregarRepuesto(repValvula, 1);
        ot4.Cerrar(5.5m, "Reemplazo de válvula de seguridad y purga completa.", hoy.AddDays(-10));

        // Orden 5 - Cerrada (Secrets, Planta Eléctrica)
        var ot5 = CrearOrden("OT-2026-005", plaSecrets, hotelSecrets, "Mantenimiento preventivo trimestral 500h", hoy.AddDays(-10), hoy.AddDays(-7));
        ot5.AsignarTecnico(tecCarlos, hoy.AddDays(-9));
        ot5.IniciarTrabajo(hoy.AddDays(-9));
        ot5.AgregarRepuesto(repFiltroAceite, 1);
        ot5.Cerrar(3.5m, "Mantenimiento preventivo ejecutado sin novedades.", hoy.AddDays(-8));

        // Orden 6 - Cerrada (Lopesan, Aire Acondicionado)
        var ot6 = CrearOrden("OT-2026-006", acLopesan, hotelLopesan, "Baja eficiencia térmica en zona de escenario", hoy.AddDays(-9), hoy.AddDays(-6));
        ot6.AsignarTecnico(tecLucia, hoy.AddDays(-8));
        ot6.IniciarTrabajo(hoy.AddDays(-8));
        ot6.AgregarRepuesto(repRefrigerante, 1);
        ot6.AgregarRepuesto(repFiltro, 2);
        ot6.Cerrar(4.5m, "Detección de microfuga, recarga de refrigerante y cambio de filtros.", hoy.AddDays(-7));

        // Orden 7 - Cerrada (Paradisus, Aire Acondicionado)
        var ot7 = CrearOrden("OT-2026-007", acParadisus, hotelParadisus, "Compresor no arranca por protección térmica", hoy.AddDays(-8), hoy.AddDays(-5));
        ot7.AsignarTecnico(tecLucia, hoy.AddDays(-7));
        ot7.IniciarTrabajo(hoy.AddDays(-7));
        ot7.AgregarRepuesto(repCompresor, 1);
        ot7.AgregarRepuesto(repContactor, 1);
        ot7.Cerrar(7.0m, "Reemplazo de compresor scroll y pruebas de presión.", hoy.AddDays(-6));

        // Orden 8 - Cerrada (Princess, Cámara Frigorífica)
        var ot8 = CrearOrden("OT-2026-008", camPrincess, hotelPrincess, "Escarcha excesiva en serpentín", hoy.AddDays(-7), hoy.AddDays(-4));
        ot8.AsignarTecnico(tecLucia, hoy.AddDays(-6));
        ot8.IniciarTrabajo(hoy.AddDays(-6));
        ot8.RegistrarTemperaturaVisita(-15.2, hoy.AddDays(-6));
        ot8.AgregarRepuesto(repSensorTemp, 1);
        ot8.Cerrar(3.0m, "Calibración de desescarche y reemplazo de sonda.", hoy.AddDays(-5));

        // Descontar inventario correspondiente a órdenes cerradas del seed
        foreach (var ordenCerrada in new[] { ot1, ot2, ot3, ot4, ot5, ot6, ot7, ot8 })
        {
            foreach (var item in ordenCerrada.RepuestosUsados)
                item.Repuesto.DescontarStock(item.Cantidad);
        }

        // Órdenes activas (algunas vencidas para que el reporte #4 muestre datos reales desde el arranque)
        var ot9 = CrearOrden("OT-2026-009", ascParadisus, hotelParadisus, "Vibración en cabina al detenerse en piso 10", hoy.AddDays(-6), hoy.AddDays(-2)); // Vencida
        ot9.AsignarTecnico(tecMateo, hoy.AddDays(-5));
        ot9.IniciarTrabajo(hoy.AddDays(-4));

        var ot10 = CrearOrden("OT-2026-010", caldParadisus, hotelParadisus, "Variación de presión en quemador principal", hoy.AddDays(-5), hoy.AddDays(-1)); // Vencida
        ot10.AsignarTecnico(tecSofia, hoy.AddDays(-4));

        var ot11 = CrearOrden("OT-2026-011", camLopesan, hotelLopesan, "Revisión preventiva mensual de cadena de frío", hoy.AddDays(-4), hoy.AddDays(-1)); // Vencida

        var ot12 = CrearOrden("OT-2026-012", ascSecrets, hotelSecrets, "Ruido en polea superior de tracción", hoy.AddDays(-3), hoy.AddDays(-1)); // Vencida
        ot12.AsignarTecnico(tecMateo, hoy.AddDays(-2));

        var ot13 = CrearOrden("OT-2026-013", acPrincess, hotelPrincess, "Mantenimiento en taller de turbina de evaporador", hoy.AddDays(-2), hoy.AddDays(3));
        ot13.AsignarTecnico(tecDiego, hoy.AddDays(-1));
        ot13.IniciarTrabajo(hoy.AddDays(-1));

        var ot14 = CrearOrden("OT-2026-014", camParadisus, hotelParadisus, "Verificación de empaques y sello térmico", hoy.AddDays(-1), hoy.AddDays(2));
        ot14.AsignarTecnico(tecLucia, hoy);

        var ot15 = CrearOrden("OT-2026-015", plaSecrets, hotelSecrets, "Prueba semanal de transferencia automática", hoy, hoy.AddDays(4));

        var ot16 = CrearOrden("OT-2026-016", acParadisus, hotelParadisus, "Limpieza de drenaje y condensadores", hoy, hoy.AddDays(5));

        db.OrdenesTrabajo.AddRange(ot1, ot2, ot3, ot4, ot5, ot6, ot7, ot8, ot9, ot10, ot11, ot12, ot13, ot14, ot15, ot16);
        await db.SaveChangesAsync(ct);

        // Notificaciones históricas de órdenes ya cerradas
        db.RegistrosNotificaciones.AddRange(
            new RegistroNotificacion(ot1.Id, hotelParadisus.Id, hotelParadisus.Nombre, hotelParadisus.CorreoContacto, $"Orden {ot1.Codigo} cerrada satisfactoriamente (6.5 h).", ot1.FechaCierre!.Value),
            new RegistroNotificacion(ot2.Id, hotelParadisus.Id, hotelParadisus.Nombre, hotelParadisus.CorreoContacto, $"Orden {ot2.Codigo} cerrada satisfactoriamente (4.0 h).", ot2.FechaCierre!.Value),
            new RegistroNotificacion(ot3.Id, hotelParadisus.Id, hotelParadisus.Nombre, hotelParadisus.CorreoContacto, $"Orden {ot3.Codigo} cerrada satisfactoriamente (5.0 h).", ot3.FechaCierre!.Value),
            new RegistroNotificacion(ot4.Id, hotelPrincess.Id, hotelPrincess.Nombre, hotelPrincess.CorreoContacto, $"Orden {ot4.Codigo} cerrada satisfactoriamente (5.5 h).", ot4.FechaCierre!.Value),
            new RegistroNotificacion(ot5.Id, hotelSecrets.Id, hotelSecrets.Nombre, hotelSecrets.CorreoContacto, $"Orden {ot5.Codigo} cerrada satisfactoriamente (3.5 h).", ot5.FechaCierre!.Value),
            new RegistroNotificacion(ot6.Id, hotelLopesan.Id, hotelLopesan.Nombre, hotelLopesan.CorreoContacto, $"Orden {ot6.Codigo} cerrada satisfactoriamente (4.5 h).", ot6.FechaCierre!.Value),
            new RegistroNotificacion(ot7.Id, hotelParadisus.Id, hotelParadisus.Nombre, hotelParadisus.CorreoContacto, $"Orden {ot7.Codigo} cerrada satisfactoriamente (7.0 h).", ot7.FechaCierre!.Value),
            new RegistroNotificacion(ot8.Id, hotelPrincess.Id, hotelPrincess.Nombre, hotelPrincess.CorreoContacto, $"Orden {ot8.Codigo} cerrada satisfactoriamente (3.0 h).", ot8.FechaCierre!.Value)
        );
        await db.SaveChangesAsync(ct);
    }
}
