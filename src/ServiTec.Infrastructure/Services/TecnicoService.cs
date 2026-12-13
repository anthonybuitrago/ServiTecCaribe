using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Services;

public sealed class TecnicoService : ITecnicoService
{
    private readonly IDbContextFactory<ServiTecDbContext> _dbFactory;

    public TecnicoService(IDbContextFactory<ServiTecDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<IReadOnlyList<TecnicoDto>> ObtenerActivosAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        DateTime hoy = DateTime.Today;

        var tecnicos = await db.Tecnicos
            .AsNoTracking()
            .Include(t => t.Certificaciones)
            .Where(t => t.Activo)
            .OrderBy(t => t.NombreCompleto)
            .ToListAsync(ct);

        return tecnicos
            .Select(t => new TecnicoDto(
                t.Id,
                t.NombreCompleto,
                t.Especialidad,
                t.Telefono,
                t.Activo,
                t.Certificaciones
                    .Where(c => c.EstaVigenteEn(hoy))
                    .Select(c => c.CodigoCertificacion)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList()))
            .ToList();
    }
}
