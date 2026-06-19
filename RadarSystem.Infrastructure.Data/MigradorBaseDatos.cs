using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace RadarSystem.Infrastructure.Data;

public static class MigradorBaseDatos
{
    public static void Migrar(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RadarDbContext>();
        
        try
        {
            // Crea la base de datos y todas las tablas si no existen basadas en las entidades actuales
            context.Database.EnsureCreated();
            Console.WriteLine("[DB] Base de datos y tablas creadas/verificadas con éxito.");

            // DDL adicional para asegurar que las columnas nuevas existan por si la BD ya existía anteriormente
            context.Database.ExecuteSqlRaw(@"
                ALTER TABLE incidentes_tacticos DROP COLUMN IF EXISTS ""CoincidePrediccion"";
                
                ALTER TABLE incidentes_tacticos ADD COLUMN IF NOT EXISTS ""Confirmado"" boolean NULL;
                ALTER TABLE incidentes_tacticos ADD COLUMN IF NOT EXISTS ""TipoRealOperador"" integer NULL;
                
                ALTER TABLE incidentes_tacticos ADD COLUMN IF NOT EXISTS ""VelocidadMedia"" real NOT NULL DEFAULT 0;
                ALTER TABLE incidentes_tacticos ADD COLUMN IF NOT EXISTS ""AceleracionMax"" real NOT NULL DEFAULT 0;
                ALTER TABLE incidentes_tacticos ADD COLUMN IF NOT EXISTS ""DeltaAltitud"" real NOT NULL DEFAULT 0;
                ALTER TABLE incidentes_tacticos ADD COLUMN IF NOT EXISTS ""VariabilidadGiro"" real NOT NULL DEFAULT 0;
                ALTER TABLE incidentes_tacticos ADD COLUMN IF NOT EXISTS ""RcsPromedio"" real NOT NULL DEFAULT 0;
            ");
            Console.WriteLine("[DB] Migración de base de datos exitosa (columnas actualizadas).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DB] Error al migrar base de datos: {ex.Message}");
        }
    }
}
