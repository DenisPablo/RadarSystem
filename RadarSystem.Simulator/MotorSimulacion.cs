using System;
using System.Collections.Generic;
using System.Numerics;
using RadarSystem.Core.Entities;
using RadarSystem.Simulator.Noise;
using RadarSystem.Simulator.Threat;

namespace RadarSystem.Simulator;

public class MotorFisico
{
    private readonly List<AmenazaAerea> _amenazas = [];
    private readonly object _lock = new();

    public MotorFisico()
    {
        // Spawneamos inicialmente 3 amenazas dinámicas para arrancar
        for (int i = 0; i < 3; i++)
        {
            SpawnAmenazaAleatoria();
        }
    }

    private void SpawnAmenazaAleatoria()
    {
        var random = Random.Shared;
        var id = Guid.NewGuid();
        
        // Dron = 0, Caza = 1, Misil = 2
        var tipo = (Clasificacion)random.Next(0, 3); 

        // Generar posición de spawn en el borde del radar (de 8,500 a 11,000 metros de distancia)
        double angulo = random.NextDouble() * 2 * Math.PI;
        float distancia = random.Next(8500, 11000);
        float spawnX = (float)(distancia * Math.Cos(angulo));
        float spawnY = (float)(distancia * Math.Sin(angulo));
        
        float spawnZ = tipo switch
        {
            Clasificacion.Dron => random.Next(150, 600),     // Baja cota
            Clasificacion.Caza => random.Next(4500, 9000),   // Media-alta cota
            Clasificacion.Misil => random.Next(60, 250),     // Vuelo muy bajo/NOE
            _ => 300f
        };

        var posicionInicial = new Vector3(spawnX, spawnY, spawnZ);

        // Velocidades escalares (m/s)
        // Dron: 25 - 45 m/s (~90 - 160 km/h)
        // Caza: 250 - 380 m/s (~900 - 1370 km/h)
        // Misil: 220 - 280 m/s (~800 - 1000 km/h)
        float velocidadMetersPerSec = tipo switch
        {
            Clasificacion.Dron => random.Next(25, 45),
            Clasificacion.Caza => random.Next(250, 380),
            Clasificacion.Misil => random.Next(220, 280),
            _ => 100f
        };

        // Dirección de vuelo: hacia el centro del radar con un desvío angular aleatorio (+/- 25 grados)
        Vector3 direccionHaciaCentro = -posicionInicial;
        direccionHaciaCentro.Z = 0; // Movimiento horizontal principal
        
        if (direccionHaciaCentro.LengthSquared() > 0)
        {
            direccionHaciaCentro = Vector3.Normalize(direccionHaciaCentro);
        }

        float desvioRad = (random.NextSingle() * 2.0f - 1.0f) * 0.436f; // aprox +/- 25 grados
        float cos = MathF.Cos(desvioRad);
        float sin = MathF.Sin(desvioRad);
        
        var direccionVuelo = new Vector3(
            direccionHaciaCentro.X * cos - direccionHaciaCentro.Y * sin,
            direccionHaciaCentro.X * sin + direccionHaciaCentro.Y * cos,
            0f
        );

        Vector3 velocidadInicial = direccionVuelo * velocidadMetersPerSec;

        AmenazaAerea amenaza;
        if (tipo == Clasificacion.Dron)
        {
            amenaza = new AmenazaDron(posicionInicial, velocidadInicial) { Id = id };
        }
        else if (tipo == Clasificacion.Caza)
        {
            amenaza = new AmenazaCaza(posicionInicial, velocidadInicial) { Id = id };
        }
        else // Misil
        {
            // El misil requiere una posición objetivo. Lo enviamos cruzando el radar hacia el lado opuesto.
            var desvioTarget = new Vector3(random.Next(-2000, 2000), random.Next(-2000, 2000), random.Next(50, 200));
            Vector3 posicionTarget = -posicionInicial + desvioTarget;
            amenaza = new AmenazaMisil(posicionInicial, posicionTarget, velocidadMetersPerSec) { Id = id };
        }

        _amenazas.Add(amenaza);
    }

    public void ActualizarPosiciones(float deltaTime)
    {
        lock (_lock)
        {
            // 1. Aplicamos comportamientos tácticos y actualizamos física
            foreach (var amenaza in _amenazas)
            {
                amenaza.ApplyTacticalBehavior(deltaTime);
                amenaza.UpdatePhysics(deltaTime);
            }

            // 2. Filtrar amenazas que salieron del radar (> 11,500m) o misiles que impactaron (vel ~ 0)
            var neutralizadas = new List<AmenazaAerea>();
            foreach (var amenaza in _amenazas)
            {
                float distanciaAlCentro = amenaza.Posicion.Length();
                bool misilImpactado = (amenaza is AmenazaMisil) && (amenaza.Velocidad.LengthSquared() < 1.0f);

                if (distanciaAlCentro > 11500f || misilImpactado)
                {
                    neutralizadas.Add(amenaza);
                }
            }

            // Remover
            foreach (var amenaza in neutralizadas)
            {
                _amenazas.Remove(amenaza);
            }

            // 3. Mantener siempre al menos 3 amenazas en el aire para un espacio dinámico infinito
            while (_amenazas.Count < 3)
            {
                SpawnAmenazaAleatoria();
            }
        }
    }

    public List<(AmenazaAerea Real, Vector3 Sucio)> GenerarLecturasConRuido()
    {
        var lecturas = new List<(AmenazaAerea Real, Vector3 Sucio)>();
        lock (_lock)
        {
            foreach (var amenaza in _amenazas)
            {
                Vector3 posicionSucia = SimuladorSensorRadar.GenerarDeteccionRuidosa(amenaza);
                lecturas.Add((amenaza, posicionSucia));
            }
        }
        return lecturas;
    }
}