# ServiTec Caribe — Práctica Final Integradora INF033

**Estudiante:** Anthony Buitrago (`2024-2047`)  
**Stack:** C# / .NET 9 · WPF · CommunityToolkit.Mvvm 8.4.2 · EF Core 9 (SQLite) · ADO.NET · LINQ

## Estructura de la solución
- `src/ServiTec.Domain`: Entidades encapsuladas, jerarquía `Equipo` e interfaces segregadas (`ITrasladable`, `IRegistraTemperatura`, `IRequiereCertificacion`).
- `src/ServiTec.Application`: Interfaces de servicio, DTOs, patrón Strategy (`IReglaPrioridad`) y patrón Observer (`IObservadorCierreOrden`).
- `src/ServiTec.Infrastructure`: Única capa con EF Core y SQLite, migraciones, datos semilla, 4 reportes LINQ y reporte ADO.NET.
- `src/ServiTec.ViewModels`: ViewModels con `CommunityToolkit.Mvvm 8.4.2` reutilizables en app móvil.
- `src/ServiTec.Wpf`: Vistas XAML sin lógica en code-behind y Composition Root en `App.xaml.cs`.
- `tests/ServiTec.Tests`: Suite xUnit (14 pruebas).
- `docs/`: Documento de diseño (Bloques A–G), Tabla de Eventos de Cambio, 3 ADRs, Comparación EF Core vs ADO.NET, Guía de Defensa y entregables en Word (`.docx`) y PDF (`.pdf`) en `docs/entregables/`.

## Cómo ejecutar en otra PC / Laptop
1. Instalar **.NET 9 SDK** y **Visual Studio 2022** (carga de trabajo *Desarrollo de escritorio de .NET*).
2. Clonar el repositorio:
   ```bash
   git clone https://github.com/anthonybuitrago/ServiTecCaribe.git
   ```
3. Abrir `ServiTecCaribe.sln` en Visual Studio, verificar que `ServiTec.Wpf` sea el proyecto de inicio y presionar **F5**.
4. Para ejecutar pruebas desde terminal:
   ```powershell
   dotnet test ServiTecCaribe.sln
   ```
