# Guía de Defensa Oral (10 min) y Preparación para Examen Final — ServiTec Caribe

---

## 1. Guión Cronometrado para Defensa Oral (10 minutos)

1. **Minuto 0:00 – 1:30 | Visión General y Capas**:
   - Mostrar la estructura de la solución (`ServiTec.Domain` → `ServiTec.Application` → `ServiTec.ViewModels` / `ServiTec.Infrastructure` → `ServiTec.Wpf`).
   - Recalcar las 3 reglas de hierro: cero lógica en `.xaml.cs`, cero `DbContext` fuera de `Infrastructure`, y las 3 directrices a 12 meses (app móvil, SQL Server, nuevos equipos).
2. **Minuto 1:30 – 3:30 | Bloque A — Dominio y LSP/ISP**:
   - Mostrar `Equipo.cs` (`CalcularFechaDesde` abstracto vs `ObtenerResumenTecnico` virtual) e interfaces `ITrasladable`, `IRegistraTemperatura`, `IRequiereCertificacion`.
   - Mostrar cómo `OrdenTrabajo.AsignarTecnico` exige certificación vigente para ascensores/calderas y `OrdenTrabajo.Cerrar` exige temperatura registrada en cámaras frigoríficas.
3. **Minuto 3:30 – 5:30 | Bloques B y C — SOLID, Strategy y Observer**:
   - Enseñar `EvaluadorPrioridad` + `IReglaPrioridad` (y explicar cómo agregar la regla de calderas Premium sin tocar código existente).
   - Enseñar `OrdenTrabajoService.CerrarOrdenAsync` disparando `IObservadorCierreOrden` (inventario + notificación al hotel).
4. **Minuto 5:30 – 7:30 | Bloques D y E — Persistencia, SQLite y LINQ**:
   - Mostrar `EntityConfigurations.cs` (TPH con `TipoEquipo`, índices compuestos) y `IDbContextFactory` por operación.
   - Mostrar el SQL generado por los 4 reportes en SQLite y la comparación en vivo EF Core vs ADO.NET en la app WPF.
5. **Minuto 7:30 – 9:00 | Bloque F — Demo rápida en WPF y Bloque G (Refactoring)**:
   - Mostrar las 3 vistas en ejecución y explicar la secuencia de refactoring de `GestorOrdenes` empezando por desacoplar `MessageBox` para crear pruebas de caracterización.
6. **Minuto 9:00 – 10:00 | Séptimo Evento de Cambio y Preguntas del Docente**.

---

## 2. Respuestas a las 7 Preguntas de Autoverificación (Páginas 7–8 del Enunciado)

1. **¿Hay algún tipo de equipo en su diseño que herede una operación que no puede realizar?**  
   **No.** `Equipo` solo define `CalcularProximoMantenimiento`, `RegistrarMantenimientoRealizado` y `ObtenerResumenTecnico`, válidos para los 5 subtipos. Las capacidades exclusivas (`ITrasladable`, `IRegistraTemperatura`, `IRequiereCertificacion`) están segregadas en interfaces que solo implementan los tipos correspondientes.

2. **Si se elimina el contrato `Garantía de fábrica`, ¿qué clases desaparecen y cuáles no se tocán?**  
   - **Desaparecen / se ajustan**: el valor `GarantiaFabrica` del enum `TipoContrato` y la clase `ReglaGarantiaFabricaPrioridadMedia` (en `Prioridades/Reglas`).
   - **No se tocan**: `Hotel` (solo guarda un `TipoContrato`), `Equipo` y sus 5 subtipos, `OrdenTrabajo`, `EvaluadorPrioridad`, el resto de reglas, `OrdenTrabajoService`, los observadores, `ServiTecDbContext`, los reportes y las vistas.

3. **¿Sus ViewModels crean sus propias dependencias o las reciben? ¿Qué consecuencias tiene cada opción?**  
   Las **reciben por constructor** desde el Composition Root (`App.xaml.cs`). Si las crearan con `new`, quedarían acoplados a `ServiTecDbContext` y a SQLite (violando DIP), no podrían probarse unitariamente con servicios simulados ni migrarse limpiamente a SQL Server o pruebas de integración.

4. **¿Qué ocurriría con los datos en pantalla si dos ventanas compartieran el mismo `DbContext`?**  
   Ocurrirían tres fallos: (a) `InvalidOperationException` cuando dos operaciones asíncronas consulten al mismo tiempo sobre el mismo `DbContext` (EF Core no es *thread-safe*); (b) **datos obsoletos** porque el *Change Tracker* devuelve instancias cacheadas ignorando cambios guardados por otra ventana; y (c) riesgo de guardar cambios pendientes no deseados de una ventana al hacer `SaveChangesAsync()` desde la otra.

5. **¿Qué diferencia hay, en el SQL generado, entre filtrar antes y después de `ToListAsync()`?**  
   - **Filtrar antes de `ToListAsync()`**: EF Core traduce el `.Where(...)` a una cláusula `WHERE` en SQL (`WHERE "o"."Estado" <> 4 AND "o"."FechaLimite" < @__corte_0`); SQLite filtra usando sus índices y solo transfiere por memoria las filas coincidentes.
   - **Filtrar después de `ToListAsync()`**: EF Core ejecuta `SELECT * FROM ...` sin `WHERE`, carga las 50 000 filas completas en memoria RAM de .NET y luego aplica el filtro en C# (*client-side evaluation*), degradando memoria y tiempo de respuesta linealmente.

6. **¿Qué clase de su solución conoce a la vez la base de datos y la interfaz? Si existe, ¿qué principio viola?**  
   **No existe ninguna clase así en la solución.** El Composition Root (`App.xaml.cs`) únicamente registra servicios e inicia el contenedor DI, pero no ejecuta consultas ni manipula `DbContext` ni contiene lógica de presentación. Si existiera una clase que mezclara base de datos y UI (como la clase legada `GestorOrdenes` del Bloque G), violaría **SRP** (múltiples razones para cambiar) y **DIP** (dependencia directa a detalles de infraestructura desde la capa visual).

7. **¿Qué decisión de su diseño sería la más costosa de revertir dentro de un año, y por qué?**  
   Cambiar la **estrategia de herencia en la base de datos (TPH a TPT)** o cambiar el **modelo de dominio y sus invariantes** (`Equipo` + interfaces segregadas + máquina de estados de `OrdenTrabajo`) una vez que haya 50 000 órdenes en producción y una aplicación móvil consumiéndolos. Migrar un esquema de base de datos en producción exige scripts ETL, migraciones sin pérdida de datos y coordinación con clientes móviles ya desplegados; por eso se decidió cuidadosamente TPH e interfaces segregadas desde el inicio.

---

## 3. Ejemplos de Posible "Séptimo Evento de Cambio" en la Defensa Oral

- **Caso A: "Ahora un hotel puede tener un descuento o recargo especial en el costo de repuestos según su contrato."**  
  Se introduce una interfaz Strategy `ICalculadoraCostoRepuesto` en `Application`; no se toca `Equipo`, ni `OrdenTrabajo`, ni `ServiTecDbContext`, porque `OrdenRepuesto` ya almacena `CostoUnitarioAplicado` como snapshot histórico.
- **Caso B: "Las plantas eléctricas mayores a 400 kVA ahora también requieren certificación eléctrica vigente."**  
  `PlantaElectrica` implementa `IRequiereCertificacion` retornando `"ELECTRICA_ALTA_POTENCIA"` (o evaluado dinámicamente). Como `OrdenTrabajo.AsignarTecnico` ya programa contra `IRequiereCertificacion`, **no se modifica ni una línea en `OrdenTrabajo`, `OrdenTrabajoService` ni ViewModels**.
- **Caso C: "Queremos enviar las notificaciones por WhatsApp además de correo electrónico."**  
  Se crea un nuevo observador `NotificadorWhatsAppObserver : IObservadorCierreOrden` (o un canal adicional detrás de `INotificacionService`). `OrdenTrabajoService` no se modifica.
- **Caso D: "Los técnicos en la app móvil deben poder trabajar sin conexión y sincronizar al volver."**  
  Gracias a que `Domain`, `Application` y `ViewModels` ya están desacoplados en `net9.0`, la app móvil puede usar su propia implementación local de `IOrdenTrabajoService` respaldada por SQLite local en el teléfono sincronizando contra una API REST posterior, sin tocar ViewModels ni reglas del dominio.
