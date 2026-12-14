using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Entities.Equipos;

namespace ServiTec.Infrastructure.Persistence.Configurations;

public sealed class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("Hoteles");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(h => h.Direccion).HasMaxLength(250).IsRequired();
        builder.Property(h => h.CorreoContacto).HasMaxLength(150).IsRequired();
        builder.Property(h => h.Telefono).HasMaxLength(30).IsRequired();
        builder.Property(h => h.TipoContrato).IsRequired();

        builder.HasMany(h => h.Equipos)
            .WithOne(e => e.Hotel)
            .HasForeignKey(e => e.HotelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(h => h.Equipos)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

// TODO: [20 - BLOQUE D] EF CORE TPH: estrategia Table-Per-Hierarchy (discriminador TipoEquipo) y configuracion Fluent API.
public sealed class EquipoConfiguration : IEntityTypeConfiguration<Equipo>
{
    public void Configure(EntityTypeBuilder<Equipo> builder)
    {
        builder.ToTable("Equipos");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.NumeroSerie).HasMaxLength(60).IsRequired();
        builder.Property(e => e.Marca).HasMaxLength(80).IsRequired();
        builder.Property(e => e.UbicacionEnHotel).HasMaxLength(150).IsRequired();
        builder.Property(e => e.FechaInstalacion).IsRequired();

        builder.HasIndex(e => e.NumeroSerie).IsUnique();
        builder.HasIndex(e => e.HotelId);

        // Estrategia TPH (Table-Per-Hierarchy): toda la jerarquía en la tabla Equipos con discriminador explícito.
        builder.HasDiscriminator<string>("TipoEquipo")
            .HasValue<AireAcondicionado>("AireAcondicionado")
            .HasValue<Caldera>("Caldera")
            .HasValue<Ascensor>("Ascensor")
            .HasValue<CamaraFrigorifica>("CamaraFrigorifica")
            .HasValue<PlantaElectrica>("PlantaElectrica");
    }
}

public sealed class AireAcondicionadoConfiguration : IEntityTypeConfiguration<AireAcondicionado>
{
    public void Configure(EntityTypeBuilder<AireAcondicionado> builder)
    {
        builder.Property(a => a.TipoRefrigerante).HasMaxLength(20);
        builder.Property(a => a.MotivoTraslado).HasMaxLength(250);
    }
}

public sealed class TecnicoConfiguration : IEntityTypeConfiguration<Tecnico>
{
    public void Configure(EntityTypeBuilder<Tecnico> builder)
    {
        builder.ToTable("Tecnicos");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.NombreCompleto).HasMaxLength(120).IsRequired();
        builder.Property(t => t.Especialidad).HasMaxLength(120).IsRequired();
        builder.Property(t => t.Telefono).HasMaxLength(30).IsRequired();
        builder.Property(t => t.Activo).IsRequired();

        builder.HasMany(t => t.Certificaciones)
            .WithOne(c => c.Tecnico)
            .HasForeignKey(c => c.TecnicoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(t => t.Certificaciones)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class CertificacionTecnicoConfiguration : IEntityTypeConfiguration<CertificacionTecnico>
{
    public void Configure(EntityTypeBuilder<CertificacionTecnico> builder)
    {
        builder.ToTable("CertificacionesTecnicos");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.CodigoCertificacion).HasMaxLength(50).IsRequired();
        builder.HasIndex(c => new { c.TecnicoId, c.CodigoCertificacion });
    }
}

public sealed class RepuestoConfiguration : IEntityTypeConfiguration<Repuesto>
{
    public void Configure(EntityTypeBuilder<Repuesto> builder)
    {
        builder.ToTable("Repuestos");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Codigo).HasMaxLength(40).IsRequired();
        builder.Property(r => r.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(r => r.CostoUnitario).HasPrecision(18, 2).IsRequired();
        builder.Property(r => r.StockDisponible).IsRequired();

        builder.HasIndex(r => r.Codigo).IsUnique();
    }
}

// TODO: [21 - BLOQUE D/E] EF CORE INDICES: indices compuestos para escalar reportes a 50,000 ordenes.
public sealed class OrdenTrabajoConfiguration : IEntityTypeConfiguration<OrdenTrabajo>
{
    public void Configure(EntityTypeBuilder<OrdenTrabajo> builder)
    {
        builder.ToTable("OrdenesTrabajo");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Codigo).HasMaxLength(40).IsRequired();
        builder.Property(o => o.DescripcionFalla).HasMaxLength(500).IsRequired();
        builder.Property(o => o.ObservacionesCierre).HasMaxLength(1000);
        builder.Property(o => o.HorasTrabajadas).HasPrecision(10, 2);

        builder.HasIndex(o => o.Codigo).IsUnique();
        builder.HasIndex(o => new { o.Estado, o.FechaLimite });
        builder.HasIndex(o => new { o.TecnicoAsignadoId, o.Estado });
        builder.HasIndex(o => o.EquipoId);

        builder.HasOne(o => o.Equipo)
            .WithMany()
            .HasForeignKey(o => o.EquipoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.TecnicoAsignado)
            .WithMany()
            .HasForeignKey(o => o.TecnicoAsignadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.RepuestosUsados)
            .WithOne(r => r.OrdenTrabajo)
            .HasForeignKey(r => r.OrdenTrabajoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(o => o.RepuestosUsados)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class OrdenRepuestoConfiguration : IEntityTypeConfiguration<OrdenRepuesto>
{
    public void Configure(EntityTypeBuilder<OrdenRepuesto> builder)
    {
        builder.ToTable("OrdenRepuestos");
        builder.HasKey(or => or.Id);

        builder.Property(or => or.CostoUnitarioAplicado).HasPrecision(18, 2).IsRequired();
        builder.HasIndex(or => new { or.OrdenTrabajoId, or.RepuestoId }).IsUnique();

        builder.HasOne(or => or.Repuesto)
            .WithMany()
            .HasForeignKey(or => or.RepuestoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class RegistroNotificacionConfiguration : IEntityTypeConfiguration<RegistroNotificacion>
{
    public void Configure(EntityTypeBuilder<RegistroNotificacion> builder)
    {
        builder.ToTable("RegistrosNotificaciones");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.HotelNombre).HasMaxLength(150).IsRequired();
        builder.Property(n => n.CorreoDestino).HasMaxLength(150).IsRequired();
        builder.Property(n => n.Mensaje).HasMaxLength(600).IsRequired();
        builder.HasIndex(n => n.FechaEnvio);
    }
}
