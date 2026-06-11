using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace RadarSystem.Tracking.Cu.Simulacion;

public class IniciarSimulacionManejador(IServicioSimulacion servicioSimulacion) : IRequestHandler<IniciarSimulacionComando, bool>
{

    public async Task<bool> Handle(IniciarSimulacionComando request, CancellationToken cancellationToken)
    {
        if(servicioSimulacion.EstaActiva)
        {
            Console.WriteLine("La simulacion ya esta activa");
            return false;
        }

        Console.WriteLine("Iniciando simulacion...");
        await servicioSimulacion.IniciarSimulacionAsync();
        return true;    
    }

}