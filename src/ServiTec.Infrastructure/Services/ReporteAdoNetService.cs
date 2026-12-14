using Microsoft.Data.Sqlite;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Enums;

namespace ServiTec.Infrastructure.Services;

// TODO: [29 - BLOQUE D] REPORTE ADO.NET: Costo de repuestos por hotel con SqliteConnection, SqliteCommand parametrizado y SqliteDataReader.
public sealed class ReporteAdoNetService : IReporteAdoNetService
{
    private readonly string _connectionString;

    public ReporteAdoNetService(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(connectionString));

        _connectionString = connectionString;
    }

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
            int hotelId = reader.GetInt32(0);
            string hotelNombre = reader.GetString(1);
            TipoContrato contrato = (TipoContrato)reader.GetInt32(2);
            int ordenesConRepuestos = reader.GetInt32(3);
            int unidadesConsumidas = reader.GetInt32(4);
            decimal costoTotal = decimal.Round((decimal)reader.GetDouble(5), 2);

            resultados.Add(new CostoRepuestosHotelDto(
                hotelId,
                hotelNombre,
                contrato,
                ordenesConRepuestos,
                unidadesConsumidas,
                costoTotal));
        }

        return resultados;
    }
}
