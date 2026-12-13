using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Services;

public sealed class EquipoService : IEquipoService
{
    private readonly IDbContextFactory<ServiTecDbContext> _dbFactory;

    public EquipoService(IDbContextFactory<ServiTecDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<IReadOnlyList<EquipoDto>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var equipos = await db.Equipos
            .AsNoTracking()
            .Include(e => e.Hotel)
            .OrderBy(e => e.Hotel.Nombre)
            .ThenBy(e => e.NumeroSerie)
            .ToListAsync(ct);

        DateTime hoy = DateTime.Today;
        return equipos.Select(e => DtoMapper.ToDto(e, hoy)).ToList();
    }

    public async Task<IReadOnlyList<EquipoDto>> ObtenerPorHotelAsync(int hotelId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var equipos = await db.Equipos
            .AsNoTracking()
            .Include(e => e.Hotel)
            .Where(e => e.HotelId == hotelId)
            .OrderBy(e => e.NumeroSerie)
            .ToListAsync(ct);

        DateTime hoy = DateTime.Today;
        return equipos.Select(e => DtoMapper.ToDto(e, hoy)).ToList();
    }

    public async Task<EquipoDto> CrearAsync(CrearEquipoRequest request, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        bool hotelExiste = await db.Hoteles.AnyAsync(h => h.Id == request.HotelId, ct);
        if (!hotelExiste)
            throw new DomainException("El hotel seleccionado no existe.");

        string serieNormalizada = request.NumeroSerie.Trim().ToUpperInvariant();
        if (await db.Equipos.AnyAsync(e => e.NumeroSerie == serieNormalizada, ct))
            throw new DomainException($"Ya existe un equipo con el número de serie '{serieNormalizada}'.");

        Equipo nuevoEquipo = request.TipoEquipo switch
        {
            TipoEquipoCatalogo.AireAcondicionado => new AireAcondicionado(
                request.HotelId, request.NumeroSerie, request.Marca, request.UbicacionEnHotel,
                request.FechaInstalacion, request.CapacidadBtu, request.TipoRefrigerante),
            TipoEquipoCatalogo.Caldera => new Caldera(
                request.HotelId, request.NumeroSerie, request.Marca, request.UbicacionEnHotel,
                request.FechaInstalacion, request.PresionMaximaBar, request.HorasOperacionAcumuladas),
            TipoEquipoCatalogo.Ascensor => new Ascensor(
                request.HotelId, request.NumeroSerie, request.Marca, request.UbicacionEnHotel,
                request.FechaInstalacion, request.NumeroPisos, request.CapacidadKg),
            TipoEquipoCatalogo.CamaraFrigorifica => new CamaraFrigorifica(
                request.HotelId, request.NumeroSerie, request.Marca, request.UbicacionEnHotel,
                request.FechaInstalacion, request.TemperaturaMinimaC, request.TemperaturaMaximaC),
            TipoEquipoCatalogo.PlantaElectrica => new PlantaElectrica(
                request.HotelId, request.NumeroSerie, request.Marca, request.UbicacionEnHotel,
                request.FechaInstalacion, request.PotenciaKva, request.HorasUsoMotor),
            _ => throw new DomainException("Tipo de equipo no reconocido.")
        };

        db.Equipos.Add(nuevoEquipo);
        await db.SaveChangesAsync(ct);

        await db.Entry(nuevoEquipo).Reference(e => e.Hotel).LoadAsync(ct);
        return DtoMapper.ToDto(nuevoEquipo, DateTime.Today);
    }

    public async Task TrasladarAlTallerAsync(int equipoId, string motivo, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        Equipo equipo = await db.Equipos.FirstOrDefaultAsync(e => e.Id == equipoId, ct)
            ?? throw new DomainException("Equipo no encontrado.");

        if (equipo is not ITrasladable trasladable)
            throw new DomainException($"Un equipo de tipo '{equipo.NombreTipo}' no puede trasladarse al taller.");

        trasladable.TrasladarAlTaller(DateTime.Now, motivo);
        await db.SaveChangesAsync(ct);
    }

    public async Task RetornarAlHotelAsync(int equipoId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        Equipo equipo = await db.Equipos.FirstOrDefaultAsync(e => e.Id == equipoId, ct)
            ?? throw new DomainException("Equipo no encontrado.");

        if (equipo is not ITrasladable trasladable)
            throw new DomainException($"Un equipo de tipo '{equipo.NombreTipo}' no admite traslado al taller.");

        trasladable.RetornarAlHotel();
        await db.SaveChangesAsync(ct);
    }
}
