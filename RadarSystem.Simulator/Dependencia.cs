using Microsoft.Extensions.DependencyInjection;
using RadarSystem.Tracking.Cu.Simulacion;

namespace RadarSystem.Simulator;

public static class Dependencias
{
    public static IServiceCollection AgregarSimulador(this IServiceCollection servicios)
    {
        // Enlazamos el motor real (ServicioSimulacion) a la interfaz de la aplicación
        // Lo registramos como Singleton para que todo el backend comparta el mismo estado del espacio aéreo
        servicios.AddSingleton<IServicioSimulacion, ServicioSimulacion>();

        return servicios;
    }
}