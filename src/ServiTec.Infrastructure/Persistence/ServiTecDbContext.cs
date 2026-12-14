using Microsoft.EntityFrameworkCore;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Entities.Equipos;

namespace ServiTec.Infrastructure.Persistence;

// TODO: [19 - BLOQUE D] ENTITY FRAMEWORK CORE: ServiTecDbContext (unica capa que conoce EF Core y SQLite).
public class ServiTecDbContext : DbContext
{
    public ServiTecDbContext(DbContextOptions<ServiTecDbContext> options) : base(options)
    {
    }

    public DbSet<Hotel> Hoteles => Set<Hotel>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<AireAcondicionado> AiresAcondicionados => Set<AireAcondicionado>();
    public DbSet<Caldera> Calderas => Set<Caldera>();
    public DbSet<Ascensor> Ascensores => Set<Ascensor>();
    public DbSet<CamaraFrigorifica> CamarasFrigorificas => Set<CamaraFrigorifica>();
    public DbSet<PlantaElectrica> PlantasElectricas => Set<PlantaElectrica>();
    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<CertificacionTecnico> CertificacionesTecnicos => Set<CertificacionTecnico>();
    public DbSet<Repuesto> Repuestos => Set<Repuesto>();
    public DbSet<OrdenTrabajo> OrdenesTrabajo => Set<OrdenTrabajo>();
    public DbSet<OrdenRepuesto> OrdenRepuestos => Set<OrdenRepuesto>();
    public DbSet<RegistroNotificacion> RegistrosNotificaciones => Set<RegistroNotificacion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ServiTecDbContext).Assembly);
    }
}
