using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Application.Observadores;
using ServiTec.Domain.Exceptions;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Services;

public sealed class RepuestoService : IRepuestoService
{
    private readonly IDbContextFactory<ServiTecDbContext> _dbFactory;

    public RepuestoService(IDbContextFactory<ServiTecDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<IReadOnlyList<RepuestoDto>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        return await db.Repuestos
            .AsNoTracking()
            .OrderBy(r => r.Nombre)
            .Select(r => new RepuestoDto(r.Id, r.Codigo, r.Nombre, r.CostoUnitario, r.StockDisponible))
            .ToListAsync(ct);
    }

    public async Task DescontarInventarioAsync(IReadOnlyList<RepuestoConsumidoItem> repuestos, CancellationToken ct = default)
    {
        if (repuestos.Count == 0)
            return;

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var ids = repuestos.Select(r => r.RepuestoId).Distinct().ToList();
        var entidades = await db.Repuestos
            .Where(r => ids.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, ct);

        foreach (var item in repuestos)
        {
            if (!entidades.TryGetValue(item.RepuestoId, out var repuesto))
                throw new DomainException($"Repuesto #{item.RepuestoId} no encontrado al actualizar inventario.");

            repuesto.DescontarStock(item.Cantidad);
        }

        await db.SaveChangesAsync(ct);
    }
}
