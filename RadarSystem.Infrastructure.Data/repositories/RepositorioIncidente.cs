using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RadarSystem.Core.Entities;
using RadarSystem.Core.Interfaces;
using RadarSystem.Infrastructure.Data;
using RadarSystem.Infrastructure.Data.Entities;

namespace RadarSystem.Infrastructure.Data.Repositories;

public class RepositorioIncidentes : IRepositorioIncidentes
{
    private readonly RadarDbContext _context;

    public RepositorioIncidentes(RadarDbContext context)
    {
        _context = context;
    }

    public async Task RegistrarOActualizarIncidenteAsync(RegistroIncidente incidente)
    {
        var existente = await _context.Incidentes
            .FirstOrDefaultAsync(x => x.IdAmenaza == incidente.IdAmenaza);

        if (existente == null)
        {
            var nuevoIncidente = new IncidenteDb
            {
                IdAmenaza = incidente.IdAmenaza,
                TipoAmenaza = (int)incidente.TipoAmenaza,
                HoraDeteccion = incidente.HoraDeteccion,
                OrigenX = incidente.PosicionOrigen.X,
                OrigenY = incidente.PosicionOrigen.Y,
                OrigenZ = incidente.PosicionOrigen.Z,
                UltimoX = incidente.UltimaPosicionConocida.X,
                UltimoY = incidente.UltimaPosicionConocida.Y,
                UltimoZ = incidente.UltimaPosicionConocida.Z,
                EstaNeutralizado = incidente.EstaNeutralizado,
                Confirmado = null, // Inicialmente sin verificar por el operador humano
                CoincidePrediccion = null
            };

            await _context.Incidentes.AddAsync(nuevoIncidente);
        }
        else
        {
            // SEGUIMIENTO EN VIVO: El objeto sigue volando, actualizamos su telemetría más reciente
            existente.UltimoX = incidente.UltimaPosicionConocida.X;
            existente.UltimoY = incidente.UltimaPosicionConocida.Y;
            existente.UltimoZ = incidente.UltimaPosicionConocida.Z;
            existente.EstaNeutralizado = incidente.EstaNeutralizado;
        }

        // Confirmamos los cambios de forma asíncrona en PostgreSQL
        await _context.SaveChangesAsync();
    }
}