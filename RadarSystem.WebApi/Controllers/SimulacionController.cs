using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using RadarSystem.Tracking.Cu.Simulacion;
using RadarSystem.WebApi.DTOs;

namespace RadarSystem.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SimulacionController : ControllerBase
{
    private readonly IMediator _mediator;

    public SimulacionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("Iniciar")]
    public async Task<IActionResult> IniciarSimulacion()
    {
        var comando = new IniciarSimulacionComando();
        bool exito = await _mediator.Send(comando);

        string marcaDeTiempo = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

        if (!exito)
        {
            var respuestaFallo = new RespuestaSimulacionDto
            (
                exito,
                "No se pudo iniciar la simulación.",
                marcaDeTiempo
            );

            return BadRequest(respuestaFallo);
        }

        var respuestaExito = new RespuestaSimulacionDto
        (
            exito,
            "Simulación iniciada correctamente.",
            marcaDeTiempo
        );

        return Ok(respuestaExito);
    }
}