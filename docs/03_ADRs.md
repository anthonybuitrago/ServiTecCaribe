# Registro de Decisiones Arquitectónicas (ADR) — ServiTec Caribe

---

## ADR-01: Jerarquía polimórfica `Equipo` con interfaces de capacidades segregadas

| Campo | Contenido |
|---|---|
| **Título** | Usar una clase base abstracta `Equipo` combinada con interfaces de capacidades (`ITrasladable`, `IRegistraTemperatura`, `IRequiereCertificacion`). |
| **Contexto** | *"Todos los equipos reciben mantenimiento preventivo, pero cada tipo calcula su próxima fecha de forma distinta. Algunos equipos pequeños pueden trasladarse al taller; un ascensor o una planta eléctrica, obviamente, no. Las cámaras frigoríficas deben registrar la temperatura en cada visita. Los ascensores y las calderas solo pueden ser atendidos por técnicos con certificación vigente."* Además, la gerencia anunció *"la incorporación de nuevos tipos de equipo"* en 12 meses. |
| **Alternativas consideradas** | 1. **Clase concreta única `Equipo` con un `enum TipoEquipo` y banderas booleanas** (`PuedeTrasladarse`, `RequiereTemperatura`, etc.) más un `switch` interno para mantenimiento.<br>2. **Poner todos los métodos en `Equipo` como `virtual`** y que los equipos incompatibles lancen `NotSupportedException`.<br>3. **Clase base abstracta `Equipo` (solo lo común) + interfaces segregadas por capacidad** *(elegida)*. |
| **Decisión** | Implementar `public abstract class Equipo` con `protected abstract DateTime CalcularFechaDesde(DateTime)` y `public virtual string ObtenerResumenTecnico()`, junto con tres interfaces independientes en `ServiTec.Domain.Interfaces`: `ITrasladable` (implementada por `AireAcondicionado`), `IRegistraTemperatura` (`CamaraFrigorifica`) e `IRequiereCertificacion` (`Ascensor`, `Caldera`). |
| **Consecuencias positivas** | • Ningún tipo de equipo hereda operaciones que no puede cumplir (**LSP** e **ISP** al 100%).<br>• El compilador obliga a cualquier nuevo equipo (ej. dron de inspección) a definir su cálculo de mantenimiento.<br>• Se habilita polimorfismo seguro (`equipo is IRegistraTemperatura`) en `OrdenTrabajo` y servicios. |
| **Consecuencias negativas** | • Mayor cantidad de archivos e interfaces en `ServiTec.Domain`.<br>• Requiere comprobaciones de interfaz o mapeo de capacidades (`EsTrasladable`, `RegistraTemperatura`) al proyectar hacia DTOs planos para la UI. |
| **Evento de cambio relacionado** | **Evento #1** (Incorporación de un nuevo tipo de equipo: dron de inspección, trasladable y sin certificación). |

---

## ADR-02: Persistencia EF Core con herencia TPH y ciclo de vida corto vía `IDbContextFactory`

| Campo | Contenido |
|---|---|
| **Título** | Persistir la jerarquía `Equipo` con TPH (`TipoEquipo`) y administrar `ServiTecDbContext` por operación mediante `IDbContextFactory` dentro de `ServiTec.Infrastructure`. |
| **Contexto** | *"Hoy controla sus órdenes de trabajo en hojas de cálculo y necesita una aplicación de escritorio para su centro de coordinación... Lo que la gerencia ya anunció para los próximos 12 meses: una aplicación móvil para los técnicos, la posible migración de SQLite a SQL Server y la incorporación de nuevos tipos de equipo."* |
| **Alternativas consideradas** | 1. **TPT (Table-Per-Type)** (una tabla por cada subtipo de equipo) con un `DbContext` único *Singleton* compartido por toda la aplicación WPF.<br>2. **TPH (Table-Per-Hierarchy)** con discriminador explícito `TipoEquipo` + **`IDbContextFactory<ServiTecDbContext>`** por operación y `.AsNoTracking()` en lecturas *(elegida)*. |
| **Decisión** | Configurar `EquipoConfiguration` con `.HasDiscriminator<string>("TipoEquipo")`, índices compuestos en `OrdenesTrabajo` (`(Estado, FechaLimite)`, `(TecnicoAsignadoId, Estado)`), aislar EF Core exclusivamente en `ServiTec.Infrastructure` y crear/liberar un `ServiTecDbContext` por método usando `await using var db = await _dbFactory.CreateDbContextAsync(ct)`. |
| **Consecuencias positivas** | • Consultas polimórficas y reportes con 50 000 órdenes sin múltiples `JOIN` entre tablas de subtipos.<br>• Cero conflictos de concurrencia (`Task.WhenAll`) ni datos obsoletos en caché entre ventanas de WPF.<br>• Cambiar de SQLite a SQL Server solo afecta a `ServiTec.Infrastructure` y sus migraciones. |
| **Consecuencias negativas** | • En SQLite, las columnas específicas de cada subtipo en la tabla `Equipos` deben ser *nullable* a nivel de esquema (la obligatoriedad se garantiza en el dominio, no en `NOT NULL` de SQL).<br>• Cada operación asume el pequeño costo de instanciar un `DbContext` y no permite *lazy loading* fuera del método. |
| **Evento de cambio relacionado** | **Eventos #1, #3 y #6** (Nuevo tipo de equipo, migración de SQLite a SQL Server, y escalado de 500 a 50 000 órdenes/año). |

---

## ADR-03: Desacoplamiento de prioridades (Strategy) y efectos al cierre (Observer)

| Campo | Contenido |
|---|---|
| **Título** | Modelar el cálculo de prioridad con el patrón Strategy (`IReglaPrioridad`) y las acciones posteriores al cierre con el patrón Observer (`IObservadorCierreOrden`). |
| **Contexto** | *"La prioridad de una orden depende del tipo de equipo y del contrato del hotel. Las reglas cambian a menudo y la gerencia quiere añadir nuevas sin 'tocar todo'. Cuando una orden se cierra, hay que avisar al hotel y actualizar el inventario de repuestos."* |
| **Alternativas consideradas** | 1. **Condicional `switch` centralizado** en `OrdenTrabajoService` y llamadas directas consecutivas a inventario y notificaciones dentro de `CerrarOrdenAsync`.<br>2. **Patrón Strategy (`IEvaluadorPrioridad` + `IEnumerable<IReglaPrioridad>`) y Patrón Observer (`IEnumerable<IObservadorCierreOrden>`)** inyectados por DI *(elegida)*. |
| **Decisión** | Implementar `EvaluadorPrioridad` ordenando las estrategias por `Precedencia` descendente, y al cerrar una orden en `OrdenTrabajoService.CerrarOrdenAsync`, publicar un `OrdenCerradaEvento` inmutable a todos los `IObservadorCierreOrden` registrados (`ActualizadorInventarioObserver`, `NotificadorHotelObserver`). |
| **Consecuencias positivas** | • Cumplimiento estricto de **OCP** y **SRP**: nuevas reglas de prioridad o nuevas reacciones (como auditoría) se añaden creando una clase nueva sin modificar código probado.<br>• Pruebas unitarias aisladas por cada regla y observador. |
| **Consecuencias negativas** | • Mayor indirección al depurar: para saber qué prioridad gana o qué ocurre al cerrar una orden hay que revisar las implementaciones registradas en el contenedor DI.<br>• Si dos reglas tuvieran la misma precedencia, el resultado dependería del orden de registro; requiere disciplina al asignar valores de `Precedencia` y pruebas de conflicto. |
| **Evento de cambio relacionado** | **Eventos #2 y #5** (Nueva regla de prioridad para calderas en hoteles Premium y registro de auditoría al cerrar una orden). |
