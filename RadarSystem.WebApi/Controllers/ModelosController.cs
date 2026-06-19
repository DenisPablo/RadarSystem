using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RadarSystem.Tracking.Cu.Modelos;

namespace RadarSystem.WebApi.Controllers;

[ApiController]
[Route("api/radar/modelos")]
public class ModelosController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("estado")]
    public async Task<IActionResult> ObtenerEstado()
    {
        var res = await _mediator.Send(new ObtenerEstadoModeloQuery());
        return Ok(res);
    }

    [HttpPost("reentrenar")]
    public async Task<IActionResult> Reentrenar([FromQuery] string algoritmo = "sdca")
    {
        var res = await _mediator.Send(new ReentrenarModeloComando(algoritmo));
        if (!res.Exito)
        {
            return BadRequest(res);
        }
        return Ok(res);
    }

    [HttpPost("cambiar")]
    public async Task<IActionResult> Cambiar([FromQuery] string algoritmo, [FromQuery] string version)
    {
        var res = await _mediator.Send(new CambiarModeloComando(algoritmo, version));
        if (!res.Exito)
        {
            return BadRequest(res);
        }
        return Ok(res);
    }
}
