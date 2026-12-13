using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Services;

public sealed class HotelService : IHotelService
{
    private readonly IDbContextFactory<ServiTecDbContext> _dbFactory;

    public HotelService(IDbContextFactory<ServiTecDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<IReadOnlyList<HotelDto>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        return await db.Hoteles
            .AsNoTracking()
            .OrderBy(h => h.Nombre)
            .Select(h => new HotelDto(
                h.Id,
                h.Nombre,
                h.Direccion,
                h.CorreoContacto,
                h.Telefono,
                h.TipoContrato,
                h.Equipos.Count))
            .ToListAsync(ct);
    }
}
