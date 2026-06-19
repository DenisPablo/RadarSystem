using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace RadarSystem.Tracking.Cu.Simulacion;

public class DetenerSimulacionManejador(IServicioSimulacion servicioSimulacion) : IRequestHandler<DetenerSimulacionComando, bool>
{
    public async Task<bool> Handle(DetenerSimulacionComando request, CancellationToken cancellationToken)
    {
        if (!servicioSimulacion.EstaActiva)
        {
            Console.WriteLine("La simulación no está activa.");
            return false;
        }

        Console.WriteLine("Deteniendo simulación...");
        await servicioSimulacion.DetenerSimulacionAsync();
        return true;
    }
}
