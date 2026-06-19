using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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
                Confirmado = incidente.Confirmado,
                TipoRealOperador = (int?)incidente.TipoRealOperador,
                VelocidadMedia = incidente.VelocidadMedia,
                AceleracionMax = incidente.AceleracionMax,
                DeltaAltitud = incidente.DeltaAltitud,
                VariabilidadGiro = incidente.VariabilidadGiro,
                RcsPromedio = incidente.RcsPromedio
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
            existente.VelocidadMedia = incidente.VelocidadMedia;
            existente.AceleracionMax = incidente.AceleracionMax;
            existente.DeltaAltitud = incidente.DeltaAltitud;
            existente.VariabilidadGiro = incidente.VariabilidadGiro;
            existente.RcsPromedio = incidente.RcsPromedio;
        }

        // Confirmamos los cambios de forma asíncrona en PostgreSQL
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<RegistroIncidente>> ObtenerTodosAsync()
    {
        var dbIncidentes = await _context.Incidentes
            .OrderByDescending(x => x.HoraDeteccion)
            .ToListAsync();

        return dbIncidentes.Select(db => new RegistroIncidente(
            IdAmenaza: db.IdAmenaza,
            TipoAmenaza: (Clasificacion)db.TipoAmenaza,
            HoraDeteccion: db.HoraDeteccion,
            PosicionOrigen: new Vector3(db.OrigenX, db.OrigenY, db.OrigenZ),
            UltimaPosicionConocida: new Vector3(db.UltimoX, db.UltimoY, db.UltimoZ),
            EstaNeutralizado: db.EstaNeutralizado,
            Confirmado: db.Confirmado,
            TipoRealOperador: db.TipoRealOperador.HasValue ? (Clasificacion)db.TipoRealOperador.Value : null,
            VelocidadMedia: db.VelocidadMedia,
            AceleracionMax: db.AceleracionMax,
            DeltaAltitud: db.DeltaAltitud,
            VariabilidadGiro: db.VariabilidadGiro,
            RcsPromedio: db.RcsPromedio
        ));
    }

    public async Task<RegistroIncidente?> ObtenerPorIdAmenazaAsync(Guid idAmenaza)
    {
        var db = await _context.Incidentes
            .FirstOrDefaultAsync(x => x.IdAmenaza == idAmenaza);

        if (db == null) return null;

        return new RegistroIncidente(
            IdAmenaza: db.IdAmenaza,
            TipoAmenaza: (Clasificacion)db.TipoAmenaza,
            HoraDeteccion: db.HoraDeteccion,
            PosicionOrigen: new Vector3(db.OrigenX, db.OrigenY, db.OrigenZ),
            UltimaPosicionConocida: new Vector3(db.UltimoX, db.UltimoY, db.UltimoZ),
            EstaNeutralizado: db.EstaNeutralizado,
            Confirmado: db.Confirmado,
            TipoRealOperador: db.TipoRealOperador.HasValue ? (Clasificacion)db.TipoRealOperador.Value : null,
            VelocidadMedia: db.VelocidadMedia,
            AceleracionMax: db.AceleracionMax,
            DeltaAltitud: db.DeltaAltitud,
            VariabilidadGiro: db.VariabilidadGiro,
            RcsPromedio: db.RcsPromedio
        );
    }

    public async Task ActualizarFeedbackAsync(Guid idAmenaza, bool? confirmado, Clasificacion? tipoRealOperador)
    {
        var existente = await _context.Incidentes
            .FirstOrDefaultAsync(x => x.IdAmenaza == idAmenaza);

        if (existente != null)
        {
            existente.Confirmado = confirmado;
            existente.TipoRealOperador = (int?)tipoRealOperador;
            await _context.SaveChangesAsync();
        }
    }
}