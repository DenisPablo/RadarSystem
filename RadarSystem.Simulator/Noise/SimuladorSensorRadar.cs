using System;
using System.Numerics;
using RadarSystem.Core;
using RadarSystem.Core.Entities;

namespace RadarSystem.Simulator.Noise;

public static class SimuladorSensorRadar
{
    private static readonly Random _random = new();

    // Desviación estándar del error del radar en metros (σ).
    // Un valor de 15.0f significa que el 68% de las mediciones tendrán un error menor a 15 metros,
    // y el 95% tendrá un error menor a 30 metros (2σ).
    private const float RadarErrorStandardDeviation = 15.0f;

    /// <summary>
    /// Aplica la Transformación de Box-Muller para generar un número aleatorio
    /// con Distribución Normal (Gaussiana), media 0 y desviación estándar 1.
    /// </summary>
    private static float GenerateNextGaussian()
    {
        float u1 = 0;
        // Evitamos que u1 sea exactamente cero, ya que el logaritmo natural de 0 no existe (daría indeterminación)
        while (u1 == 0)
        {
            u1 = (float)_random.NextDouble();
        }

        float u2 = (float)_random.NextDouble();

        // Fórmula matemática pura de Box-Muller (usando la versión Coseno)
        float z0 = MathF.Sqrt(-2.0f * MathF.Log(u1)) * MathF.Cos(2.0f * MathF.PI * u2);

        return z0;
    }

    /// <summary>
    /// Escanea una amenaza en el espacio aéreo y devuelve su posición "sucia" o ruidosa,
    /// emulando el eco electromagnético real captado por la antena del radar.
    /// </summary>
    public static Vector3 GenerarDeteccionRuidosa(AmenazaAerea amenaza)
    {
        // Generamos un factor de ruido gaussiano independiente para cada uno de los tres ejes tridimensionales
        float noiseX = GenerateNextGaussian() * RadarErrorStandardDeviation;
        float noiseY = GenerateNextGaussian() * RadarErrorStandardDeviation;
        float noiseZ = GenerateNextGaussian() * RadarErrorStandardDeviation;

        // Creamos el vector de desplazamiento del ruido
        Vector3 radarNoise = new(noiseX, noiseY, noiseZ);

        // La posición percibida por el radar es la suma de la posición física real más el ruido ambiental
        return amenaza.Posicion + radarNoise;
    }
}