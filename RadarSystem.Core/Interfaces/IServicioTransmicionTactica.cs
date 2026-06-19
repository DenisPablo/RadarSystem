using System.Threading;
using System.Threading.Tasks;

namespace RadarSystem.Core.Interfaces;

public interface IServicioTransmisionTactica
{
    // El Core define qué datos se envían, pero no cómo se envían (puede ser SignalR, gRPC, MQTT, etc.)
    Task TransmitirAmenazaAsync(TramaTactica tramaTactica, CancellationToken cancellationToken);
}