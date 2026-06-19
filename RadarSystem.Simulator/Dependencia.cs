using Microsoft.Extensions.DependencyInjection;
using RadarSystem.Core.Interfaces;
using RadarSystem.ML;
using RadarSystem.Tracking.Cu.Simulacion;

namespace RadarSystem.Simulator;

public static class Dependencias
{
    public static IServiceCollection AgregarSimulador(this IServiceCollection servicios)
    {
        // Enlazamos el motor real (ServicioSimulacion) a la interfaz de la aplicación
        // Lo registramos como Singleton para que todo el backend comparta el mismo estado del espacio aéreo
        servicios.AddSingleton<IServicioSimulacion, ServicioSimulacion>();
        
        // Registramos el clasificador IA como Singleton para que el hot-swap afecte a todo el sistema
        servicios.AddSingleton<IClasificadorIa, ClasificadorIa>();

        // Registramos el entrenador unificado
        servicios.AddTransient<IEntrenadorModelo, EntrenadorModeloUnificado>();

        return servicios;
    }
}