using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RadarSystem.Tracking.Cu.Incidentes;
using RadarSystem.WebApi.DTOs;

namespace RadarSystem.WebApi.Controllers;

[ApiController]
[Route("api/radar/incidentes")]
public class IncidentesController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var incidentes = await _mediator.Send(new ObtenerIncidentesQuery());
        return Ok(incidentes);
    }

    [HttpPut("{idAmenaza}/feedback")]
    public async Task<IActionResult> RegistrarFeedback(Guid idAmenaza, [FromBody] FeedbackIncidenteDto dto)
    {
        var command = new RegistrarFeedbackComando(idAmenaza, dto.Confirmado, dto.TipoRealOperador);
        var incidente = await _mediator.Send(command);

        if (incidente == null)
        {
            return NotFound(new { Mensaje = $"No se encontró ningún incidente registrado para la amenaza con ID {idAmenaza}" });
        }

        return Ok(new
        {
            Mensaje = $"Feedback registrado con éxito para la traza #{idAmenaza.ToString()[..8].ToUpper()}.",
            incidente?.Confirmado,
            TipoRealOperador = incidente?.TipoRealOperador?.ToString()
        });
    }

    [HttpGet("exportar")]
    public async Task<IActionResult> Exportar([FromQuery] string formato = "entrenamiento")
    {
        var query = new ExportarIncidentesCsvQuery(formato);
        var csvBytes = await _mediator.Send(query);

        string nombreArchivo = formato.ToLower() == "crudo" 
            ? "incidentes_base_datos.csv" 
            : "dataset_operador_confirmado.csv";

        return File(csvBytes, "text/csv", nombreArchivo);
    }
}