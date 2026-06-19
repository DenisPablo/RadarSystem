using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using RadarSystem.Core.Interfaces;
using RadarSystem.WebApi.Hubs;

namespace RadarSystem.WebApi.Services;

/// <summary>
/// Implementación tecnológica concreta. La WebAPI une el contrato del Core con el poder de SignalR.
/// </summary>
public class TransmisionTacticaSignalR(IHubContext<RadarHub> hubContext) : IServicioTransmisionTactica
{
    private readonly IHubContext<RadarHub> _hubContext = hubContext;

    public async Task TransmitirAmenazaAsync(TramaTactica tramaTactica, CancellationToken cancellationToken)
    {
        await _hubContext.Clients.All.SendAsync("RecibirTramaRadar", tramaTactica, cancellationToken);
    }
}