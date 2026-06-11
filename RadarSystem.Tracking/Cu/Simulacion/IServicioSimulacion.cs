namespace RadarSystem.Tracking.Cu.Simulacion;

public interface IServicioSimulacion
{
    Task IniciarSimulacionAsync();
    Task DetenerSimulacionAsync();
    bool EstaActiva { get; }
}