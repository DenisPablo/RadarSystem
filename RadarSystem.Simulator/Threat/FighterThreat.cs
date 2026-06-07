using System;
using System.Numerics;
using RadarSystem.Core.Entities;

namespace RadarSystem.Simulator.Threat;

public class FighterThreat : AirThreat
{
    // Parámetros tácticos de maniobra
    private const float ManeuverFrequency = 0.5f; // Qué tan rápido cambia de dirección (ciclos por segundo)
    private const float ManeuverIntensity = 15.0f; // Fuerza lateral de los giros (en m/s², aprox 1.5 Gs)
    
    private readonly float _phaseOffset = Random.Shared.NextSingle() * 2.0f;

    public FighterThreat(Vector3 initialPosition, Vector3 initialVelocity)
        : base(initialPosition, initialVelocity)
    {
        Type = Classification.Fighter;

        // Un caza convencional es una masa enorme de metal y motores expuestos.
        // Su firma de radar (RCS) es alta, lo que facilita su detección a gran distancia.
        RadarCrossSection = 4.0;
    }

    /// <summary>
    /// Aplica la lógica táctica del Caza: Maniobras evasivas sinusoidales (zigzag) 
    /// en el plano horizontal para evadir sistemas de defensa aérea.
    /// </summary>
    public override void ApplyTacticalBehavior(float time)
    {
        // 1. Calculamos la oscilación usando la función Seno basada en el tiempo de simulación y el desfase aleatorio
        // MathF.Sin nos devuelve un valor suave entre -1.0 y 1.0
        float lateralOscillation = MathF.Sin((time + _phaseOffset) * ManeuverFrequency * 2.0f * MathF.PI);

        // 2. Obtenemos el vector de dirección horizontal actual en el plano X, Y
        // Para zigzaguear, necesitamos empujar el avión de forma PERPENDICULAR a su velocidad actual.
        // Si el avión va hacia adelante (Y), el vector perpendicular apunta hacia la derecha (X).
        Vector3 perpendicularVector = new Vector3(-Velocity.Y, Velocity.X, 0);

        // 3. Normalizamos el vector perpendicular para que mida exactamente 1 metro
        if (perpendicularVector.LengthSquared() > 0)
        {
            perpendicularVector = Vector3.Normalize(perpendicularVector);
        }

        // 4. La aceleración final será el vector perpendicular multiplicado por la intensidad del giro
        // y por la oscilación del seno (que lo hará ir a la izquierda, luego al centro, luego a la derecha)
        Acceleration = perpendicularVector * ManeuverIntensity * lateralOscillation;

        // El caza mantiene su altitud de combate estable, por lo que no aceleramos en el eje Z
    }
}