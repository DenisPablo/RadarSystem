using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RadarSystem.Tracking.Cu.Simulacion;
using RadarSystem.WebApi.DTOs;

namespace RadarSystem.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SimulacionController(IServicioSimulacion servicioSimulacion, IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;
    private readonly IServicioSimulacion _servicioSimulacion = servicioSimulacion;

    [HttpPost("Iniciar")]
    public async Task<IActionResult> IniciarSimulacion()
    {
        if (_servicioSimulacion.EstaActiva)
        {
            return BadRequest(
                new RespuestaSimulacionDto(
                    false,
                    "La simulación ya está activa.",
                    DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
                    ));
        }

        await _servicioSimulacion.IniciarSimulacionAsync();

        return Ok(new RespuestaSimulacionDto(
            true,
            "Simulacion Iniciada",
            DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
            ));
    }

    [HttpPost("Detener")]
    public async Task<IActionResult> DetenerSimulacion()
    {
        if (!_servicioSimulacion.EstaActiva)
        {
            return BadRequest(
                new RespuestaSimulacionDto(
                    false,
                    "La simulación no está activa.",
                    DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
                    ));
        }

        await _servicioSimulacion.DetenerSimulacionAsync();

        return Ok(new RespuestaSimulacionDto(
            true,
            "Simulacion Detenida",
            DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
            ));
    }
}