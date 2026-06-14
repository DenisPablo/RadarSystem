using System.Numerics;

namespace RadarSystem.Core.Entities;

public abstract class AmenazaAerea(Vector3 initialPosition, Vector3 initialVelocity)
{
    public Guid Id { get; set; } = Guid.NewGuid(); // Set es temporal debe quitarse luego de las pruebas
    public Clasificacion Tipo { get; protected set; }
    public double SeccionEficazRadar { get; protected set; }

    public float Rcs => (float)SeccionEficazRadar;
    public Clasificacion TipoReal => Tipo;

    public Vector3 Posicion { get; protected set; } = initialPosition;
    public Vector3 Velocidad { get; protected set; } = initialVelocity;
    public Vector3 Aceleracion { get; protected set; } = Vector3.Zero;

    ///<summary>
    /// Actualiza la fisica ideal del objeto basado en cinemática clasica paso a paso
    /// </summary>
    /// <param name="deltaTime"></param>
    public virtual void UpdatePhysics(float deltaTime)
    {
        Velocidad += Aceleracion * deltaTime;
        Posicion += Velocidad * deltaTime;
    }

    ///<summary>
    /// Método abstracto que representa el comportamiento de la aeronave (Modificación de su vector de aceleracion)
    ///</summary>
    public abstract void ApplyTacticalBehavior(float deltaTime);
}