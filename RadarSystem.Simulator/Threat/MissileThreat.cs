using System.Numerics;
using RadarSystem.Core.Entities;

namespace RadarSystem.Simulator.Threat;

public class MissileThreat : AirThreat
{
    public Vector3 TargetPosition { get; }
    private readonly float _cruiseSpeed;

    public MissileThreat(Vector3 initialPosition, Vector3 targetPosition, float speedMetersPerSecond)
        : base(initialPosition, Vector3.Zero)
    {
        Type = Classification.Missile;
        TargetPosition = targetPosition;
        _cruiseSpeed = speedMetersPerSecond;
        
        // Los misiles modernos tienen tecnologias furtivas (Stealth), su seccion de radar es pequeña.
        RadarCrossSection = 0.05;
    }

    /// <summary>
    /// Aplica la logica del misil: Mantiene el rumbo directo
    /// </summary>
    /// <param name="deltaTime"></param>
    public override void ApplyTacticalBehavior(float deltaTime)
    {
        Vector3 directionToTarget = TargetPosition - Position;
        float distance = directionToTarget.Length();

        if (distance < 10f)
        {
            Velocity = Vector3.Zero;
            Acceleration = Vector3.Zero;
            return;
        }

        // Normalizamos el vector de direccion usando la optimizacion nativa de .NET
        Vector3 direction = Vector3.Normalize(directionToTarget);

        // Asignamos la velociadad directamente direccion del objetivo
        // En un misil de crucero balistico puro, la aceleracion es cero durante el vuelo estable
        // Porque sus motores mantienen la velocidad de crucero constante.
        Velocity = direction * _cruiseSpeed;
        Acceleration = Vector3.Zero;
    }
}
