using Microsoft.EntityFrameworkCore;
using RadarSystem.Infrastructure.Data.Entities;

namespace RadarSystem.Infrastructure.Data;

public class RadarDbContext : DbContext
{
    public RadarDbContext(DbContextOptions<RadarDbContext> options) : base(options)
    {
    }

    public DbSet<IncidenteDb> Incidentes => Set<IncidenteDb>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración explícita de la tabla
        modelBuilder.Entity<IncidenteDb>(entity =>
        {
            entity.ToTable("incidentes_tacticos");
            entity.HasKey(e => e.IdAmenaza); // Clave primaria

            // Mapeos de precisión numérica para coordenadas geográficas/cartesianas
            entity.Property(e => e.OrigenX).HasColumnType("real");
            entity.Property(e => e.UltimoX).HasColumnType("real");
            
            // Características cinemáticas de IA
            entity.Property(e => e.VelocidadMedia).HasColumnType("real");
            entity.Property(e => e.AceleracionMax).HasColumnType("real");
            entity.Property(e => e.DeltaAltitud).HasColumnType("real");
            entity.Property(e => e.VariabilidadGiro).HasColumnType("real");
            entity.Property(e => e.RcsPromedio).HasColumnType("real");
        });
    }
}
