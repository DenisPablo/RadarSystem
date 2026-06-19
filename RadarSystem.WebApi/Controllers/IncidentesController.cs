using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RadarSystem.Infrastructure.Data;
using RadarSystem.WebApi.DTOs;

namespace RadarSystem.WebApi.Controllers;

[ApiController]
[Route("api/radar/incidentes")]
public class IncidentesController(RadarDbContext context) : ControllerBase
{
    private readonly RadarDbContext _context = context;

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var incidentes = await _context.Incidentes
            .OrderByDescending(x => x.HoraDeteccion)
            .ToListAsync();

        return Ok(incidentes);
    }

    [HttpPut("{idAmenaza}/feedback")]
    public async Task<IActionResult> RegistrarFeedback(Guid idAmenaza, [FromBody] FeedbackIncidenteDto dto)
    {
        var incidente = await _context.Incidentes.FirstOrDefaultAsync(x => x.IdAmenaza == idAmenaza);

        if (incidente == null)
        {
            return NotFound(new { Mensaje = $"No se encontró ningún incidente registrado para la amenaza con ID {idAmenaza}" });
        }

        incidente.Confirmado = dto.Confirmado?.ToLower() switch
        {
            "confirmado" or "true" => true,
            "falso positivo" or "false" => false,
            _ => null
        };
        incidente.CoincidePrediccion = dto.CoincidePrediccion;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Mensaje = $"Feedback registrado con éxito para la traza #{idAmenaza.ToString()[..8].ToUpper()}.",
            Confirmado = incidente.Confirmado,
            CoincidePrediccion = incidente.CoincidePrediccion
        });
    }
}