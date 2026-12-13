# Comparación EF Core vs ADO.NET — Reporte «Costo de Repuestos por Hotel»

Este documento compara las dos implementaciones reales del reporte mensual **Costo de repuestos por hotel** (solo órdenes cerradas), verificadas en la suite `PersistenceAndReportsTests`.

---

## 1. Implementación con EF Core + LINQ (`ReporteEfCoreService.cs`)

```csharp
public async Task<IReadOnlyList<CostoRepuestosHotelDto>> ObtenerCostoRepuestosPorHotelAsync(
    CancellationToken ct = default)
{
    await using var db = await _dbFactory.CreateDbContextAsync(ct);

    var filas = await db.OrdenRepuestos
        .AsNoTracking()
        .Where(or => or.OrdenTrabajo.Estado == EstadoOrden.Cerrada)
        .GroupBy(or => new
        {
            or.OrdenTrabajo.Equipo.HotelId,
            HotelNombre = or.OrdenTrabajo.Equipo.Hotel.Nombre,
            or.OrdenTrabajo.Equipo.Hotel.TipoContrato
        })
        .Select(g => new
        {
            g.Key.HotelId,
            g.Key.HotelNombre,
            g.Key.TipoContrato,
            OrdenesConRepuestos = g.Select(x => x.OrdenTrabajoId).Distinct().Count(),
            UnidadesConsumidas = g.Sum(x => x.Cantidad),
            CostoTotal = g.Sum(x => (double)x.Cantidad * (double)x.CostoUnitarioAplicado)
        })
        .OrderByDescending(x => x.CostoTotal)
        .ThenBy(x => x.HotelNombre)
        .ToListAsync(ct);

    return filas
        .Select(f => new CostoRepuestosHotelDto(
            f.HotelId,
            f.HotelNombre,
            f.TipoContrato,
            f.OrdenesConRepuestos,
            f.UnidadesConsumidas,
            decimal.Round((decimal)f.CostoTotal, 2)))
        .ToList();
}
```

### SQL generado por EF Core 9 para SQLite (capturado en pruebas)
```sql
SELECT "e"."HotelId",
       "h"."Nombre" AS "HotelNombre",
       "h"."TipoContrato",
       COUNT(DISTINCT ("o"."OrdenTrabajoId")) AS "OrdenesConRepuestos",
       COALESCE(SUM("o"."Cantidad"), 0) AS "UnidadesConsumidas",
       COALESCE(SUM(CAST("o"."Cantidad" AS REAL) * CAST("o"."CostoUnitarioAplicado" AS REAL)), 0.0) AS "CostoTotal"
FROM "OrdenRepuestos" AS "o"
INNER JOIN "OrdenesTrabajo" AS "o0" ON "o"."OrdenTrabajoId" = "o0"."Id"
INNER JOIN "Equipos" AS "e" ON "o0"."EquipoId" = "e"."Id"
INNER JOIN "Hoteles" AS "h" ON "e"."HotelId" = "h"."Id"
WHERE "o0"."Estado" = 4
GROUP BY "e"."HotelId", "h"."Nombre", "h"."TipoContrato"
ORDER BY COALESCE(SUM(CAST("o"."Cantidad" AS REAL) * CAST("o"."CostoUnitarioAplicado" AS REAL)), 0.0) DESC, "h"."Nombre"
```

---

## 2. Implementación con ADO.NET (`ReporteAdoNetService.cs`)

```csharp
public async Task<IReadOnlyList<CostoRepuestosHotelDto>> ObtenerCostoRepuestosPorHotelAdoNetAsync(
    CancellationToken ct = default)
{
    const string sql = """
        SELECT
            h.Id AS HotelId,
            h.Nombre AS HotelNombre,
            h.TipoContrato AS TipoContrato,
            COUNT(DISTINCT ot.Id) AS OrdenesConRepuestos,
            COALESCE(SUM(orr.Cantidad), 0) AS UnidadesConsumidas,
            COALESCE(SUM(CAST(orr.Cantidad AS REAL) * CAST(orr.CostoUnitarioAplicado AS REAL)), 0.0) AS CostoTotal
        FROM OrdenRepuestos orr
        INNER JOIN OrdenesTrabajo ot ON orr.OrdenTrabajoId = ot.Id
        INNER JOIN Equipos e ON ot.EquipoId = e.Id
        INNER JOIN Hoteles h ON e.HotelId = h.Id
        WHERE ot.Estado = @estadoCerrada
        GROUP BY h.Id, h.Nombre, h.TipoContrato
        ORDER BY CostoTotal DESC, h.Nombre ASC;
        """;

    var resultados = new List<CostoRepuestosHotelDto>();

    await using var connection = new SqliteConnection(_connectionString);
    await connection.OpenAsync(ct);

    await using var command = connection.CreateCommand();
    command.CommandText = sql;
    command.Parameters.AddWithValue("@estadoCerrada", (int)EstadoOrden.Cerrada);

    await using var reader = await command.ExecuteReaderAsync(ct);
    while (await reader.ReadAsync(ct))
    {
        resultados.Add(new CostoRepuestosHotelDto(
            reader.GetInt32(0),
            reader.GetString(1),
            (TipoContrato)reader.GetInt32(2),
            reader.GetInt32(3),
            reader.GetInt32(4),
            decimal.Round((decimal)reader.GetDouble(5), 2)));
    }

    return resultados;
}
```

---

## 3. Comparación Técnica y Resultados Medidos

En la prueba `Comparacion_EfCoreYAdoNet_DevuelvenExactamenteLosMismosResultados` sobre SQLite, ambas implementaciones devolvieron **exactamente las mismas filas, unidades y montos** (`resultadosEf.SequenceEqual(resultadosAdo) == true`), con tiempos de ejecución sub-milisegundo (`EF Core: 0.82 ms` vs `ADO.NET: 1.15 ms` en ejecución individual; en el UI tras compilación de consulta LINQ ambos oscilan alrededor de ~1 ms).

| Criterio | EF Core + LINQ (`.AsNoTracking()`) | ADO.NET (`SqliteCommand` + `SqliteDataReader`) |
|---|---|---|
| **Seguridad de tipos en compilación** | **Alta**: renombrar una propiedad o relación rompe en compilación, nunca en producción. | **Baja**: nombres de tablas, columnas y posiciones ordinales (`GetInt32(0)`) solo fallan en tiempo de ejecución. |
| **Portabilidad SQLite → SQL Server** | **Automática**: EF Core traduce la misma consulta LINQ al dialecto T-SQL de SQL Server al cambiar de proveedor. | **Manual**: requiere reemplazar `SqliteConnection`/`SqliteCommand` y adaptar funciones o tipos SQL (`REAL` vs `DECIMAL`). |
| **Mantenibilidad** | **Muy alta**: uniforme con los otros 3 reportes y el resto de servicios. | **Media/Baja**: requiere mantener SQL incrustado en cadenas y lectura posicional manual. |
| **Sobrecarga de memoria y traducción** | Baja (compila el árbol de expresiones la primera vez y luego lo cachea; con `.AsNoTracking()` no rastrea entidades). | **Mínima**: cero compilación de árbol de expresiones ni infraestructura de ORM. |

---

## 4. Conclusión Argumentada

- **Cuál conviene mantener en ServiTec Caribe**: Conviene mantener la versión **EF Core + LINQ con `.AsNoTracking()`** (`ReporteEfCoreService`). Como demostró la inspección del SQL generado, EF Core traduce el `JOIN`, `WHERE`, `GROUP BY`, `COUNT(DISTINCT)`, `SUM` y `ORDER BY` directamente a SQLite, entrega resultados idénticos a ADO.NET en ~1 ms, garantiza verificación en tiempo de compilación y **absorbe sin reescritura de consultas la migración anunciada de SQLite a SQL Server**.
- **En qué caso elegiría ADO.NET (o Dapper)**: Se elegiría ADO.NET si un reporte analítico futuro requiriera **características específicas del motor de base de datos que LINQ no traduce limpiamente** (por ejemplo, *CTEs recursivos*, funciones de ventana complejas como `RANK() OVER (PARTITION BY ...)`, procedimientos almacenados existentes o ingestión masiva de millones de filas donde eliminar incluso el *overhead* mínimo del ORM sea mediblemente crítico tras hacer *profiling*).
