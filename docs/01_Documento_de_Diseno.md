# Documento de Diseño — ServiTec Caribe (INF033)

**Estudiante:** Anthony Buitrago  
**Matrícula:** 2024-2047  
**Asignatura:** INF033 — Ingeniería / Arquitectura de Software (.NET 9, WPF, MVVM, EF Core)  
**Fecha:** 14 de diciembre de 2026  

---

## 1. Contexto y Directrices Estratégicas (Horizonte a 12 Meses)

**ServiTec Caribe** coordina el mantenimiento preventivo y correctivo de equipos críticos (aires acondicionados, calderas, ascensores, cámaras frigoríficas y plantas eléctricas) en hoteles de Punta Cana bajo contratos `Basico`, `Premium` y `GarantiaFabrica`.

Todas las decisiones arquitectónicas de esta solución responden explícitamente a los **tres cambios anunciados por la gerencia para los próximos 12 meses**:

1. **Aplicación móvil para los técnicos**: El dominio (`ServiTec.Domain`), los casos de uso/reglas (`ServiTec.Application`) y los ViewModels (`ServiTec.ViewModels`) tienen **cero referencias a WPF** (`net9.0` puro), permitiendo reutilizarlos directamente en .NET MAUI o Avalonia.
2. **Migración de SQLite a SQL Server**: El acceso a EF Core está aislado exclusivamente en `ServiTec.Infrastructure`. Ningún ViewModel, vista ni regla de aplicación conoce `DbContext` ni SQLite.
3. **Incorporación de nuevos tipos de equipo**: La jerarquía polimórfica basada en `Equipo` e interfaces de capacidades segregadas (`ITrasladable`, `IRegistraTemperatura`, `IRequiereCertificacion`) permite agregar nuevos tipos sin modificar las clases existentes ni las reglas de negocio transversales.

---

## 2. Diagrama de Capas de la Solución

```mermaid
flowchart TD
    WPF["ServiTec.Wpf (net9.0-windows)<br/>Vistas XAML + Composition Root (App.xaml.cs)<br/>Sin lógica de negocio en code-behind"]
    VM["ServiTec.ViewModels (net9.0)<br/>CommunityToolkit.Mvvm 8.4.2<br/>MainViewModel, OrdenesViewModel, EquiposViewModel, ReportesViewModel"]
    APP["ServiTec.Application (net9.0)<br/>Contratos de servicio, DTOs, Strategy (IReglaPrioridad), Observer (IObservadorCierreOrden)"]
    DOM["ServiTec.Domain (net9.0)<br/>Entidades encapsuladas, invariantes, Equipo + subclases, Interfaces ISP"]
    INF["ServiTec.Infrastructure (net9.0)<br/>Única capa con EF Core 9, SQLite, Migraciones, ADO.NET y Reportes LINQ"]
    DB[("SQLite / futuro SQL Server<br/>servitec_caribe.db")]

    WPF -->|DataBinding / ICommand| VM
    WPF -.->|Solo DI en App.xaml.cs| INF
    VM -->|Interfaces + DTOs| APP
    VM --> DOM
    INF -->|Implementa interfaces| APP
    INF --> DOM
    APP --> DOM
    INF -->|EF Core + ADO.NET| DB
```

---

## 3. Diagrama de Clases del Dominio

```mermaid
classDiagram
    class Hotel {
        +int Id
        +string Nombre
        +string Direccion
        +string CorreoContacto
        +string Telefono
        +TipoContrato TipoContrato
        +CambiarContrato(TipoContrato)
    }

    class Equipo {
        <<abstract>>
        +int Id
        +string NumeroSerie
        +string Marca
        +string UbicacionEnHotel
        +DateTime FechaInstalacion
        +DateTime? UltimoMantenimiento
        +int HotelId
        +string NombreTipo*
        +CalcularProximoMantenimiento(DateTime?) DateTime
        #CalcularFechaDesde(DateTime)* DateTime
        +ObtenerResumenTecnico() string
        +RegistrarMantenimientoRealizado(DateTime)
    }

    class ITrasladable {
        <<interface>>
        +bool EnTaller
        +DateTime? FechaIngresoTaller
        +string? MotivoTraslado
        +TrasladarAlTaller(DateTime, string)
        +RetornarAlHotel()
    }

    class IRegistraTemperatura {
        <<interface>>
        +double TemperaturaMinimaPermitidaC
        +double TemperaturaMaximaPermitidaC
        +double? UltimaTemperaturaRegistradaC
        +DateTime? FechaUltimaMedicion
        +RegistrarTemperatura(double, DateTime)
        +EstaEnRangoSeguro() bool
    }

    class IRequiereCertificacion {
        <<interface>>
        +string TipoCertificacionRequerida
        +TecnicoEstaCalificado(Tecnico, DateTime) bool
    }

    class AireAcondicionado {
        +int CapacidadBtu
        +string TipoRefrigerante
        +bool EnTaller
    }

    class Caldera {
        +double PresionMaximaBar
        +int HorasOperacionAcumuladas
    }

    class Ascensor {
        +int NumeroPisos
        +int CapacidadKg
    }

    class CamaraFrigorifica {
        +double TemperaturaMinimaPermitidaC
        +double TemperaturaMaximaPermitidaC
        +double? UltimaTemperaturaRegistradaC
    }

    class PlantaElectrica {
        +int PotenciaKva
        +int HorasUsoMotor
    }

    class Tecnico {
        +int Id
        +string NombreCompleto
        +string Especialidad
        +bool Activo
        +TieneCertificacionVigente(string, DateTime) bool
    }

    class CertificacionTecnico {
        +int Id
        +string CodigoCertificacion
        +DateTime FechaEmision
        +DateTime FechaVencimiento
        +EstaVigenteEn(DateTime) bool
    }

    class OrdenTrabajo {
        +int Id
        +string Codigo
        +EstadoOrden Estado
        +PrioridadOrden Prioridad
        +decimal HorasTrabajadas
        +double? TemperaturaRegistradaEnVisitaC
        +AsignarTecnico(Tecnico, DateTime)
        +IniciarTrabajo(DateTime)
        +RegistrarTemperaturaVisita(double, DateTime)
        +AgregarRepuesto(Repuesto, int)
        +Cerrar(decimal, string, DateTime)
    }

    class Repuesto {
        +int Id
        +string Codigo
        +string Nombre
        +decimal CostoUnitario
        +int StockDisponible
        +DescontarStock(int)
    }

    class OrdenRepuesto {
        +int Cantidad
        +decimal CostoUnitarioAplicado
    }

    Hotel "1" --> "*" Equipo : posee
    Equipo <|-- AireAcondicionado
    Equipo <|-- Caldera
    Equipo <|-- Ascensor
    Equipo <|-- CamaraFrigorifica
    Equipo <|-- PlantaElectrica

    ITrasladable <|.. AireAcondicionado
    IRequiereCertificacion <|.. Caldera
    IRequiereCertificacion <|.. Ascensor
    IRegistraTemperatura <|.. CamaraFrigorifica

    Tecnico "1" --> "*" CertificacionTecnico : posee
    OrdenTrabajo "*" --> "1" Equipo : atiende
    OrdenTrabajo "*" --> "0..1" Tecnico : asignada a
    OrdenTrabajo "1" --> "*" OrdenRepuesto : consume
    OrdenRepuesto "*" --> "1" Repuesto : referencia
```

---

## 4. Respuestas por Bloque (A – G)

### Bloque A — Modelado del Dominio

1. **Clases del dominio y encapsulamiento (`ServiTec.Domain`)**:
   - Todas las entidades (`Hotel`, `Equipo`, `AireAcondicionado`, `Caldera`, `Ascensor`, `CamaraFrigorifica`, `PlantaElectrica`, `Tecnico`, `CertificacionTecnico`, `Repuesto`, `OrdenTrabajo`, `OrdenRepuesto`, `RegistroNotificacion`) exponen sus propiedades con `private set` o `protected set` y colecciones como `IReadOnlyCollection<T>` respaldadas por listas privadas (`_equipos`, `_certificaciones`, `_repuestosUsados`).
   - Todas las invariantes se validan dentro de los constructores y métodos de dominio lanzando `DomainException`: serie/marca/ubicación no vacías, `FechaInstalacion <= DateTime.Today`, formato válido de correo en `Hotel`, rango físico de temperatura en `CamaraFrigorifica` (`Min < Max`), stock suficiente en `Repuesto.DescontarStock`, y máquina de estados estricta en `OrdenTrabajo` (`Abierta` → `Asignada` → `EnProceso` → `Cerrada`).

2. **Ubicación y justificación de cada comportamiento del relato**:
   - **Mantenimiento preventivo**: Ubicado en `Equipo.CalcularProximoMantenimiento(DateTime?)` como método plantilla (`Template Method` ligero) que normaliza la fecha base (`UltimoMantenimiento ?? FechaInstalacion`) y delega el cálculo específico al método abstracto `protected abstract DateTime CalcularFechaDesde(DateTime fechaBase)` en cada subtipo (`AireAcondicionado`, `Caldera`, `Ascensor`, `CamaraFrigorifica`, `PlantaElectrica`). *Justificación*: todos los equipos tienen mantenimiento preventivo, pero cada tipo calcula su cadencia según sus atributos propios.
   - **Traslado al taller**: Ubicado en la interfaz segregada `ITrasladable` (`TrasladarAlTaller`, `RetornarAlHotel`), implementada únicamente por `AireAcondicionado`. *Justificación*: ni un ascensor, ni una caldera, ni una planta eléctrica, ni una cámara frigorífica empotrada pueden enviarse al taller.
   - **Registro de temperatura**: Ubicado en `IRegistraTemperatura` (`RegistrarTemperatura`, `EstaEnRangoSeguro`), implementada únicamente por `CamaraFrigorifica`, y exigido obligatoriamente dentro de `OrdenTrabajo.Cerrar(...)` mediante verificación `if (Equipo is IRegistraTemperatura && !TemperaturaRegistradaEnVisitaC.HasValue)`. *Justificación*: solo las cámaras frigoríficas registran temperatura en cada visita.
   - **Certificación del técnico**: Ubicado en `IRequiereCertificacion` (`TipoCertificacionRequerida`, `TecnicoEstaCalificado`), implementado por `Ascensor` (`"ASCENSORES"`) y `Caldera` (`"CALDERAS"`), en colaboración con `Tecnico.TieneCertificacionVigente(...)` y `CertificacionTecnico.EstaVigenteEn(...)`, y validado dentro de `OrdenTrabajo.AsignarTecnico(...)`. *Justificación*: la regla combina una exigencia del equipo de riesgo con una credencial temporal del técnico.

3. **Preguntas del Bloque A**:
   - **¿Qué comportamiento es común a todos los equipos y cuál no?**  
     Común a todos: identidad técnica (`NumeroSerie`, `Marca`, `UbicacionEnHotel`, `FechaInstalacion`), pertenencia a un `Hotel`, cálculo de próximo mantenimiento (`CalcularProximoMantenimiento`), registro de mantenimiento realizado (`RegistrarMantenimientoRealizado`) y generación de resumen técnico (`ObtenerResumenTecnico`). No común: traslado al taller (`ITrasladable`), registro de temperatura (`IRegistraTemperatura`) y exigencia de certificación vigente (`IRequiereCertificacion`).
   - **¿Qué ocurriría en su diseño si un tipo de equipo no pudiera cumplir una operación de su clase base?**  
     Se violaría el **Principio de Sustitución de Liskov (LSP)**: la subclase tendría que lanzar `NotSupportedException`, dejar un método vacío o devolver un valor falso. Cualquier consumidor polimórfico que iterara sobre `Equipo` fallaría en tiempo de ejecución o dependería de comprobaciones frágiles de tipo. En nuestra solución **ningún equipo hereda una operación que no pueda cumplir**.
   - **¿Por qué eligió un método abstracto, virtual o una interfaz en cada caso?**  
     - **Método `abstract`** (`CalcularFechaDesde` y `NombreTipo` en `Equipo`): se usó cuando **todos** los equipos comparten la obligación del concepto, pero no existe una implementación por defecto válida; el compilador fuerza a cada nueva subclase a definir su regla.
     - **Método `virtual`** (`ObtenerResumenTecnico` en `Equipo`): se usó cuando la clase base sí posee una implementación válida común (`NombreTipo | Serie | Marca | Ubicación`), pero las subclases pueden enriquecerla con `override` llamando a `base.ObtenerResumenTecnico()`.
     - **Interfaces** (`ITrasladable`, `IRegistraTemperatura`, `IRequiereCertificacion`): se usaron para capacidades transversales u opcionales que solo aplican a un subconjunto de equipos (evitando la contaminación de la clase base y respetando ISP/LSP).

---

### Bloque B — Principios SOLID

| Principio | Ejemplo concreto en nuestra solución | Cambio futuro del negocio que protege (1 línea) |
|---|---|---|
| **S — SRP** | `OrdenTrabajo` encapsula las reglas de estado de la orden, `EvaluadorPrioridad` calcula la prioridad y `OrdenTrabajoService` orquesta persistencia y observadores. | Permite cambiar el almacenamiento o el canal de notificación al hotel sin alterar las reglas de negocio de una orden. |
| **O — OCP** | `EvaluadorPrioridad` depende de `IEnumerable<IReglaPrioridad>` y `OrdenTrabajoService` depende de `IEnumerable<IObservadorCierreOrden>`. | Permite agregar nuevas reglas de prioridad o nuevas reacciones al cierre (ej. auditoría) creando clases nuevas sin editar las existentes. |
| **L — LSP** | `Equipo` contiene solo operaciones válidas para los 5 tipos; capacidades específicas viven en `ITrasladable`, `IRegistraTemperatura` e `IRequiereCertificacion`. | Protege la incorporación de nuevos tipos de equipo (ej. drones o paneles solares) garantizando que nunca rompan contratos heredados de `Equipo`. |
| **I — ISP** | Interfaces pequeñas y enfocadas en Dominio (`ITrasladable`, `IRegistraTemperatura`, `IRequiereCertificacion`) y en Aplicación (`IHotelService`, `IEquipoService`, `IReporteService`, `IOrdenTrabajoService`). | Evita que clientes móviles o vistas especializadas dependan de operaciones o métodos que no utilizan. |
| **D — DIP** | `OrdenesViewModel`, `EquiposViewModel` y `ReportesViewModel` dependen únicamente de interfaces de `ServiTec.Application`, nunca de `ServiTecDbContext` ni de clases concretas de `Infrastructure`. | Protege la migración de SQLite a SQL Server y la reutilización de los ViewModels en la futura aplicación móvil. |

- **¿Qué clase modificaría para añadir la regla «hoteles Premium con calderas tienen prioridad crítica»?**  
  **No se modifica ninguna clase de lógica existente.** Se crea una clase nueva (ej. `ReglaCalderaHotelPremiumCritica : IReglaPrioridad` con `Precedencia => 95`, `Aplica => equipo is Caldera && contrato == TipoContrato.Premium`, `PrioridadResultante => PrioridadOrden.Critica`) y se registra una línea `services.AddSingleton<IReglaPrioridad, ReglaCalderaHotelPremiumCritica>();` en `ApplicationServiceCollectionExtensions` (el Composition Root de aplicación). *(Verificado en la prueba unitaria `EvaluadorPrioridad_StrategyOCP_PermiteAgregarNuevaReglaSinModificarExistentes`).*
- **¿Quién crea las dependencias de sus ViewModels?**  
  El **Composition Root** en `ServiTec.Wpf/App.xaml.cs` mediante `Microsoft.Extensions.DependencyInjection` (`ServiceCollection`). Los ViewModels reciben sus dependencias declaradas por constructor (`OrdenesViewModel`, `EquiposViewModel`, `ReportesViewModel`, `MainViewModel`), nunca las instancian con `new`.

---

### Bloque C — Patrones de Diseño

| Tensión del escenario | Patrón aplicado y clases | Problema concreto que resuelve | Complejidad o costo que introduce |
|---|---|---|---|
| **1. Acceso a datos desacoplado de SQLite** (migración futura a SQL Server y app móvil) | **Repository / Service Abstraction** (`IOrdenTrabajoService`, `IEquipoService`, `IReporteService`, etc. en `Application`, implementados en `Infrastructure`) | Evita que el dominio, los ViewModels y la UI dependan de `ServiTecDbContext` o SQL directo. | Exige definir interfaces y DTOs de mapeo entre capas en lugar de exponer entidades directamente desde EF Core. |
| **2. Reglas de prioridad cambiantes** («cambian a menudo y la gerencia quiere añadir nuevas sin tocar todo») | **Strategy** (`IReglaPrioridad`, `EvaluadorPrioridad` y 6 reglas en `Prioridades/Reglas`) | Elimina el `switch` monolítico por tipo de equipo y contrato; cada regla es aislada, ordenable por `Precedencia` y testeable por separado. | Aumenta el número de clases pequeñas y requiere cuidado al definir la precedencia para evitar conflictos entre reglas. |
| **3. Reacciones múltiples al cierre de orden** (avisar al hotel + descontar inventario + futura auditoría) | **Observer** (`IObservadorCierreOrden`, `OrdenCerradaEvento`, `ActualizadorInventarioObserver`, `NotificadorHotelObserver`) | Evita acoplar `OrdenTrabajoService.CerrarOrdenAsync` a inventario, correos o auditoría. | El flujo al cerrar se vuelve indirecto (hay que revisar todos los observadores registrados en DI para conocer todos los efectos secundarios y su manejo de errores). |
| **4. Ciclo de vida seguro de `DbContext` en aplicación WPF asíncrona** | **Factory** (`IDbContextFactory<ServiTecDbContext>` inyectado en los servicios de `Infrastructure`) | En WPF de escritorio no existe un "request HTTP"; un `DbContext` único por ventana causaría errores de concurrencia y datos obsoletos en caché. | Cada método de servicio debe crear y liberar explícitamente su propio contexto (`await using var db = await _dbFactory.CreateDbContextAsync(ct)`). |

---

### Bloque D — Persistencia con EF Core, SQLite y ADO.NET

1. **`DbContext`, relaciones y estrategia de herencia**:
   - `ServiTecDbContext` expone `DbSet` para `Hotel`, `Equipo` (y sus 5 subtipos), `Tecnico`, `CertificacionTecnico`, `Repuesto`, `OrdenTrabajo`, `OrdenRepuesto` y `RegistroNotificacion`, configurados vía `Fluent API` en `EntityConfigurations.cs`.
   - Relaciones: `Hotel (1) -> (*) Equipo` (`DeleteBehavior.Restrict`), `Tecnico (1) -> (*) CertificacionTecnico` (`Cascade`), `OrdenTrabajo (*) -> (1) Equipo` (`Restrict`), `OrdenTrabajo (*) -> (0..1) Tecnico` (`Restrict`), `OrdenTrabajo (1) -> (*) OrdenRepuesto -> (1) Repuesto`.
   - **Estrategia para la jerarquía de equipos**: **TPH (Table-Per-Hierarchy)** mapeando toda la jerarquía en una sola tabla `Equipos` con columna discriminadora explícita `TipoEquipo` (`"AireAcondicionado"`, `"Caldera"`, `"Ascensor"`, `"CamaraFrigorifica"`, `"PlantaElectrica"`). Se eligió TPH sobre TPT porque todas las consultas de órdenes por equipo y reportes con 50 000 órdenes evitan hasta 5 `LEFT JOIN` por consulta.
   - **Migraciones**: La base de datos se crea y evoluciona exclusivamente mediante migraciones reales (`src/ServiTec.Infrastructure/Persistence/Migrations/*InitialCreate.cs`), aplicadas automáticamente en el arranque vía `await db.Database.MigrateAsync(ct)`.

2. **Preguntas del Bloque D**:
   - **¿Cuánto vive su `DbContext` y por qué?**  
     Vive **únicamente lo que dura una operación de servicio** (patrón *unit-of-work por operación* con `IDbContextFactory<ServiTecDbContext>` y `await using`). En WPF, las ventanas permanecen abiertas horas: un `DbContext` compartido o de vida larga retendría entidades desactualizadas en su *Change Tracker*, consumiría memoria creciente y lanzaría excepciones de concurrencia (`InvalidOperationException`) si dos vistas o tareas asíncronas consultan en paralelo.
   - **¿Qué consultas son de solo lectura y cómo lo refleja en el código?**  
     Todos los listados (`HotelService.ObtenerTodosAsync`, `EquipoService.ObtenerPorHotelAsync`, `TecnicoService.ObtenerActivosAsync`, `RepuestoService.ObtenerTodosAsync`, `NotificacionService.ObtenerRecientesAsync`, `OrdenTrabajoService.ObtenerTodasAsync`) y los cuatro reportes LINQ en `ReporteEfCoreService` son de solo lectura. Se refleja explícitamente encadenando **`.AsNoTracking()`** y proyectando directamente a DTOs (`Select(x => new ...Dto(...))`) cuando no se necesita polimorfismo de entidad, evitando el costo de seguimiento de cambios de EF Core.
   - **¿Qué capa es la única que conoce EF Core?**  
     Únicamente **`ServiTec.Infrastructure`**. Ni `ServiTec.Domain`, ni `ServiTec.Application`, ni `ServiTec.ViewModels`, ni `ServiTec.Wpf` tienen referencias a paquetes `Microsoft.EntityFrameworkCore.*` ni directivas `using Microsoft.EntityFrameworkCore`.

3. **Comparación EF Core vs ADO.NET**: Ver documento dedicado `04_Comparacion_EFCore_vs_ADONET.md` (y sección correspondiente del entregable).

---

### Bloque E — Reportes con LINQ

Los cuatro reportes están implementados en `ServiTec.Infrastructure/Services/ReporteEfCoreService.cs` usando `.AsNoTracking()`.

1. **Qué parte se ejecuta en la base de datos y qué parte en memoria**:
   - **Reporte 1 (`ObtenerHorasPorTecnicoAsync`)**: El filtro (`Estado == Cerrada && TecnicoAsignadoId != null`), `LEFT JOIN` a `Tecnicos`, `GROUP BY`, `COUNT(*)`, `SUM(CAST(HorasTrabajadas AS REAL))` y `ORDER BY` se ejecutan **100% en SQLite**. En memoria únicamente se realiza el mapeo del resultado ya agregado (1 fila por técnico) redondeando `double` a `decimal` (SQLite no suma `DECIMAL` de forma nativa).
   - **Reporte 2 (`ObtenerEquiposConMasFallasAsync`)**: `INNER JOIN` a `Equipos` y `Hoteles`, `GROUP BY`, `COUNT(*)`, `MAX(FechaCreacion)` y `ORDER BY` se ejecutan **100% en SQLite**. En memoria solo se formatea el texto legible de `TipoEquipo` sobre las filas ya agrupadas.
   - **Reporte 3 (`ObtenerCostoRepuestosPorHotelAsync`)**: `INNER JOIN` a `OrdenesTrabajo`, `Equipos` y `Hoteles`, `WHERE Estado = 4`, `GROUP BY`, `COUNT(DISTINCT OrdenTrabajoId)`, `SUM(Cantidad)`, `SUM(Cantidad * CostoUnitarioAplicado)` y `ORDER BY` se ejecutan **100% en SQLite**. En memoria solo se convierte `double` a `decimal` sobre 1 fila por hotel.
   - **Reporte 4 (`ObtenerOrdenesVencidasAsync`)**: `WHERE Estado <> 4 AND FechaLimite < @corte`, los `JOIN`, la proyección de columnas necesarias y `ORDER BY FechaLimite, Prioridad DESC` se ejecutan **100% en SQLite**. En memoria solo se calcula `DiasAtraso` por diferencia de fechas sobre las órdenes vencidas ya filtradas.

2. **Comportamiento con 50 000 órdenes**:
   - **Reporte 1 (Horas por técnico)**: Gracias al índice `IX_OrdenesTrabajo_TecnicoAsignadoId_Estado` y `IX_OrdenesTrabajo_Estado_FechaLimite`, SQLite escanea solo órdenes cerradas y devuelve ~5–30 filas (una por técnico), manteniendo memoria constante O(T) y latencia de pocos milisegundos.
   - **Reporte 2 (Equipos con más fallas)**: Utiliza `IX_OrdenesTrabajo_EquipoId` para agrupar en SQLite. Con 50 000 órdenes, si existen miles de equipos conviene añadir `.Take(topN)` (paginación en SQLite) para no transferir innecesariamente la cola larga de equipos con 1 falla.
   - **Reporte 3 (Costo de repuestos por hotel)**: Agrupa en SQLite y devuelve 1 fila por hotel (decenas de filas). El índice en `OrdenTrabajoId` sobre `OrdenRepuestos` acelera el `JOIN`.
   - **Reporte 4 (Órdenes vencidas)**: El índice compuesto `HasIndex(o => new { o.Estado, o.FechaLimite })` en `OrdenTrabajoConfiguration` permite a SQLite filtrar rápidamente órdenes no cerradas vencidas sin recorrer las ~49 000 órdenes cerradas históricas.

---

### Bloque F — Presentación con WPF y MVVM

1. **Tres vistas construidas con `CommunityToolkit.Mvvm 8.4.2`**:
   - `OrdenesTrabajoView` ↔ `OrdenesViewModel`
   - `EquiposPorHotelView` ↔ `EquiposViewModel`
   - `ReportesView` ↔ `ReportesViewModel`
   - Contenedor principal: `MainWindow` ↔ `MainViewModel`
   - Todos los ViewModels son `public partial class ... : ObservableObject` usando `[ObservableProperty]`, `[NotifyCanExecuteChangedFor]`, `[RelayCommand]` y métodos `async Task` que gestionan `IsBusy` para mantener la UI responsiva sin bloquear el hilo de interfaz.
   - **Cero lógica en code-behind**: todos los `.xaml.cs` de vistas (`MainWindow.xaml.cs`, `OrdenesTrabajoView.xaml.cs`, `EquiposPorHotelView.xaml.cs`, `ReportesView.xaml.cs`) contienen únicamente `InitializeComponent()`.

2. **Preguntas del Bloque F**:
   - **¿Qué partes de su solución podría reutilizar la futura aplicación móvil sin cambios?**  
     Los tres proyectos completos de biblioteca de clases en `net9.0`: **`ServiTec.Domain`**, **`ServiTec.Application`** y **`ServiTec.ViewModels`**. Ninguno referencia `PresentationFramework` ni `System.Windows`, por lo que una app móvil en .NET MAUI solo necesitaría nuevas vistas XAML móviles y su propio Composition Root.
   - **¿Por qué el ViewModel no debe conocer controles de WPF?**  
     Porque acoplaría la lógica de presentación a un framework visual concreto (`TextBox`, `DataGrid`, `MessageBox`, `Dispatcher`), rompiendo **DIP** y **SRP**, imposibilitando reutilizar los ViewModels en la app móvil de los técnicos y haciendo imposible probarlos con pruebas unitarias rápidas en `net9.0` sin levantar un hilo STA de WPF.

---

### Bloque G — Refactoring de `GestorOrdenes`

El sistema legado tenía una clase monolítica `GestorOrdenes` que abría la conexión SQL, leía/guardaba órdenes con SQL manual, calculaba la prioridad con un `switch` de ~200 líneas, enviaba el correo al hotel, descontaba repuestos del inventario y mostraba un `MessageBox`.

1. **Code smells identificados y principio SOLID violado**:
   - **God Class / Método largo (Divergent Change)**: `GestorOrdenes` concentra UI, reglas de negocio, acceso a datos, SMTP e inventario → **viola SRP** (tiene 5+ razones distintas para cambiar).
   - **`switch` de 200 líneas por tipo de equipo y contrato**: cada regla nueva obliga a editar ese bloque → **viola OCP**.
   - **Dependencia directa a `SqlConnection`, `SmtpClient` y `MessageBox.Show`**: acoplamiento rígido a detalles de infraestructura y UI sin abstracciones → **viola DIP** (y hace la clase intesteable).
   - **Obsesión por primitivos / Modelo anémico**: reglas de estado y validaciones dispersas fuera de `OrdenTrabajo` y `Equipo` → **viola encapsulamiento y SRP**.

2. **Secuencia ordenada de refactorizaciones (no reescritura total)**:
   1. **Paso 1 — Extraer interfaz de notificación visual (romper dependencia con `MessageBox`)**: Aplicar *Extract Interface* (`INotificadorResultado`) e inyectarla por constructor. Esto permite ejecutar pruebas automatizadas sin ventanas modales bloqueantes.
   2. **Paso 2 — Crear pruebas de caracterización (Golden Master)**: Cubrir con pruebas el comportamiento actual (prioridades esperadas, cambios de stock, estados, validaciones) usando la nueva interfaz falsa antes de tocar la lógica interna.
   3. **Paso 3 — Extraer el acceso a datos (*Extract Class / Repository*)**: Mover el SQL manual a una clase de repositorio detrás de una interfaz (`IOrdenRepositorio`), dejando `GestorOrdenes` libre de conexiones y lectores SQL.
   4. **Paso 4 — Reemplazar el `switch` de prioridades con *Replace Conditional with Polymorphism / Strategy***: Extraer `IReglaPrioridad` y `EvaluadorPrioridad`, moviendo cada rama del `switch` de 200 líneas a una regla pequeña verificada contra las pruebas del Paso 2.
   5. **Paso 5 — Desacoplar reacciones post-cierre (*Extract Class + Observer*)**: Extraer el envío de correo (`INotificacionService`) y el descuento de stock (`IRepuestoService`) como observadores `IObservadorCierreOrden`.
   6. **Paso 6 — Migrar gradualmente las reglas de transición al dominio (`OrdenTrabajo`) y reemplazar el repositorio SQL manual por EF Core** detrás de la interfaz ya estable.

3. **Preguntas del Bloque G**:
   - **¿Por qué empezaría por el paso que eligió?**  
     Porque mientras `GestorOrdenes` invoque directamente `MessageBox.Show(...)`, **no es posible automatizar pruebas de caracterización** (el hilo de prueba se bloquea esperando un clic humano). Desacoplar primero la salida visual habilita la red de seguridad de pruebas que protege todos los pasos siguientes.
   - **¿Cómo comprobaría que cada paso conserva el comportamiento original?**  
     Ejecutando las **pruebas de caracterización** construidas en el Paso 2 después de cada refactorización atómica (y comparando los resultados exactos de prioridad, inventario resultante, estados finales y mensajes generados contra la línea base previa). Ningún paso avanza si una prueba falla.
