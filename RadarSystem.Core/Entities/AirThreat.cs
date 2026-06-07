using System.Numerics;

namespace RadarSystem.Core.Entities;

public abstract class AirThreat(Vector3 initialPosition, Vector3 initialVelocity)
{
    public Guid Id { get; } = Guid.NewGuid();
    public Classification Type { get; protected set; }
    public double RadarCrossSection { get; protected set; }

    public Vector3 Position { get; protected set; } = initialPosition;
    public Vector3 Velocity { get; protected set; } = initialVelocity;
    public Vector3 Acceleration { get; protected set; } = Vector3.Zero;

    ///<summary>
    /// Actualiza la fisica ideal del objeto basado en cinemática clasica paso a paso
    /// </summary>
    /// <param name="deltaTime"></param>
    public virtual void UpdatePhysics(float deltaTime)
    {
        Velocity += Acceleration * deltaTime;
        Position += Velocity * deltaTime;
    }

    ///<summary>
    /// Método abstracto que representa el comportamiento de la aeronave (Modificación de su vector de aceleracion)
    ///</summary>
    public abstract void ApplyTacticalBehavior(float deltaTime);
}