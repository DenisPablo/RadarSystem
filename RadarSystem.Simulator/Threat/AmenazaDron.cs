using System;
using System.Numerics;
using RadarSystem.Core.Entities;

namespace RadarSystem.Simulator.Threat;

public class AmenazaDron : AmenazaAerea
{
    private readonly Random _random = new();
    private const float WindIntensity = 0.8f;//Magnitud maximo de perturbación del viento (m/s²)

    // Usamos el constructor base de AmenazaAerea
    public AmenazaDron(Vector3 initialPosition, Vector3 initialVelocity) : base(initialPosition, initialVelocity)
    {
        Tipo = Clasificacion.Dron;
        SeccionEficazRadar = 0.5; //Sección transversal de un drone pequeño
    }

    ///<summary>
    /// Aplica logica del Dron: Vuelo rectilineo afectado por turbulencias
    /// </summary>
    /// <param name="deltaTime"></param>

    public override void ApplyTacticalBehavior(float deltaTime)
    {
        //Generamos perturbaciones aleatorias (simula el viento)
        //Los drones suelen volar con movimientos mas erráticos que las aeronaves grandes
        float windX = (float)(_random.NextDouble() * 2.0 - 1.0);
        float windY = (float)(_random.NextDouble() * 2.0 - 1.0);

        // El dron intenta mantener su altitud, por lo que el viento en Z es casi nulo
        float windZ = (float)(_random.NextDouble() * 2.0 - 1.0) * 0.1f;

        //Asignamos el vector de aceleración ruidoso por el viento.
        Aceleracion = new Vector3(
            windX * WindIntensity,
            windY * WindIntensity,
            windZ * WindIntensity
        );
    }
}
