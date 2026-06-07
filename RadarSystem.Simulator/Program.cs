using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Threading;
using RadarSystem.Core.Entities;
using RadarSystem.Simulator.Noise;
using RadarSystem.Simulator.Threat;

namespace RadarSystem.Simulator;

public class Program
{
    private static readonly Random _rand = new();

    public static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=============================================================");
            Console.WriteLine("🛰️  SISTEMA DE SIMULACIÓN DE ESPACIO AÉREO: RADARSISTEM");
            Console.WriteLine("=============================================================");
            Console.ResetColor();
            Console.WriteLine("1. Iniciar Simulación de Vuelo en Tiempo Real");
            Console.WriteLine("2. Generar y Exportar Dataset Sintético CSV (10,000 registros)");
            Console.WriteLine("3. Salir");
            Console.Write("\nSeleccione una opción: ");

            string? option = Console.ReadLine();
            if (option == "1")
            {
                RunRealTimeSimulation();
            }
            else if (option == "2")
            {
                RunDatasetGeneration();
            }
            else if (option == "3")
            {
                Console.WriteLine("Saliendo del simulador. ¡Hasta pronto!");
                break;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar...");
                Console.ResetColor();
                Console.ReadKey();
            }
        }
    }

    private static void RunRealTimeSimulation()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=============================================================");
        Console.WriteLine("🛰️  SISTEMA DE SIMULACIÓN DE ESPACIO AÉREO: RADARSISTEM ACTIVADO");
        Console.WriteLine("=============================================================");
        Console.ResetColor();

        // 1. Inicializamos nuestra "Escuadra" de amenazas en el espacio aéreo (Posiciones en metros)
        var airspaceThreats = new List<AirThreat>
        {
            // Dron: Vuela bajo (Z: 500m), lento (Velocidad Y: 35 m/s ≈ 126 km/h)
            new DroneThreat(new Vector3(0, 0, 500), new Vector3(0, 35, 0)),

            // Misil de Crucero: Ultra rápido (Velocidad Y: 250 m/s ≈ 900 km/h), va directo a destruir la base en (0, 5000, 10)
            new MissileThreat(new Vector3(-1000, 0, 100), new Vector3(0, 5000, 10), 250f),

            // Avión de Caza: Altura de combate (Z: 6000m), supersónico (Velocidad Y: 350 m/s ≈ 1260 km/h)
            new FighterThreat(new Vector3(2000, 0, 6000), new Vector3(0, 350, 0))
        };

        // 2. Parámetros del Bucle de Simulación
        float time = 0.0f;
        float deltaTime = 1.0f; // Cada ciclo de consola simula el paso de 1 segundo real
        int totalTicks = 15;    // Duración de la demostración en pantalla

        Console.WriteLine($"\n[INFO] Desplegando {airspaceThreats.Count} amenazas tácticas...\n");
        Thread.Sleep(1500); // Breve pausa dramática

        // 3. El ciclo principal (Simulation Loop)
        for (int tick = 1; tick <= totalTicks; tick++)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"--- TICK DIARIO: {tick} | TIEMPO SIMULADO: {time}s ---");
            Console.ResetColor();

            foreach (var threat in airspaceThreats)
            {
                // A. El objeto evalúa su entorno y calcula su aceleración táctica
                threat.ApplyTacticalBehavior(time);

                // B. El motor calcula las leyes de la física clásica en base al DeltaTime
                threat.UpdatePhysics(deltaTime);

                // C. El sensor del Radar escanea la zona e inyecta el Ruido Gaussiano de Box-Muller
                Vector3 radarPosition = RadarSensorSim.GenerateNoisyDetection(threat);

                // D. Formateamos la salida para visualizar la diferencia en consola
                PrintThreatTelemetry(threat, radarPosition);
            }

            time += deltaTime;
            Console.WriteLine();
            Thread.Sleep(800); // Retraso
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("=============================================================");
        Console.WriteLine("🏁 SIMULACIÓN MVP FINALIZADA CON ÉXITO");
        Console.WriteLine("=============================================================");
        Console.ResetColor();
        Console.WriteLine("Presione cualquier tecla para volver al menú...");
        Console.ReadKey();
    }

    private static void RunDatasetGeneration()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=============================================================");
        Console.WriteLine("📊 GENERACIÓN DE DATASET SINTÉTICO DE TELEMETRÍA");
        Console.WriteLine("=============================================================");
        Console.ResetColor();

        string filename = "dataset_sintetico.csv";
        string filepath = Path.Combine(AppContext.BaseDirectory, "../../../..", filename);
        string absolutePath = Path.GetFullPath(filepath);

        Console.WriteLine($"[INFO] Generando 10,000 registros (3,333 Drones, 3,333 Cazas, 3,334 Misiles)...");
        Console.WriteLine($"[INFO] Guardando dataset en: {absolutePath}");

        try
        {
            using (var writer = new StreamWriter(absolutePath, false, System.Text.Encoding.UTF8))
            {
                // Cabecera del dataset
                writer.WriteLine("velocidad_media,aceleracion_max,delta_altitud,variabilidad_giro,rcs_promedio,tipo_amenaza");

                // Generamos cada categoría
                GenerateThreatCategory(writer, Classification.Drone, 3333);
                GenerateThreatCategory(writer, Classification.Fighter, 3333);
                GenerateThreatCategory(writer, Classification.Missile, 3334);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[ÉXITO] ¡Dataset sintético exportado exitosamente!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] Ocurrió un problema al exportar el dataset: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
        Console.ReadKey();
    }

    private static void GenerateThreatCategory(StreamWriter writer, Classification category, int count)
    {
        // Alocamos arreglos una sola vez fuera del bucle para evitar Stack Overflow (CA2014) y optimizar el recolector de basura (GC)
        float[] speedsArray = new float[10];
        float[] accelerationsArray = new float[10];
        Vector3[] directionsArray = new Vector3[10];
        double[] rcsValuesArray = new double[10];
        float[] directionChangesArray = new float[9];

        Span<float> speeds = speedsArray;
        Span<float> accelerations = accelerationsArray;
        Span<Vector3> directions = directionsArray;
        Span<double> rcsValues = rcsValuesArray;
        Span<float> directionChanges = directionChangesArray;

        for (int i = 0; i < count; i++)
        {
            AirThreat threat = CreateRandomThreat(category);
            float initialZ = threat.Position.Z;

            for (int step = 0; step < 10; step++)
            {
                threat.ApplyTacticalBehavior(step * 1.0f);
                threat.UpdatePhysics(1.0f);

                speeds[step] = threat.Velocity.Length();
                accelerations[step] = threat.Acceleration.Length();
                directions[step] = threat.Velocity.LengthSquared() > 0 ? Vector3.Normalize(threat.Velocity) : Vector3.Zero;
                
                // Generamos ruido gaussiano para emular la fluctuación real del RCS en el sensor de radar (evita Data Leakage en ML.NET)
                double baseRcs = threat.RadarCrossSection;
                double u1 = _rand.NextDouble();
                double u2 = _rand.NextDouble();
                // Evitamos indeterminación logarítmica si u1 es cero
                double z0 = Math.Sqrt(-2.0 * Math.Log(u1 == 0 ? 1e-9 : u1)) * Math.Cos(2.0 * Math.PI * u2);
                double standardDeviation = baseRcs * 0.15; // 15% de desviación estándar
                rcsValues[step] = Math.Max(0.001, baseRcs + z0 * standardDeviation);
            }

            // Calcular velocidad_media
            float speedSum = 0;
            for (int k = 0; k < 10; k++) speedSum += speeds[k];
            float velocidad_media = speedSum / 10f;

            // Calcular aceleracion_max
            float aceleracion_max = 0;
            for (int k = 0; k < 10; k++)
            {
                if (accelerations[k] > aceleracion_max)
                {
                    aceleracion_max = accelerations[k];
                }
            }

            // Calcular delta_altitud
            float delta_altitud = threat.Position.Z - initialZ;

            // Calcular variabilidad_giro (desviación estándar de los cambios de dirección sucesivos)
            float changeSum = 0;
            for (int k = 1; k < 10; k++)
            {
                directionChanges[k - 1] = Vector3.Distance(directions[k], directions[k - 1]);
                changeSum += directionChanges[k - 1];
            }
            float changeMean = changeSum / 9f;
            float sumOfSquares = 0;
            for (int k = 0; k < 9; k++)
            {
                float diff = directionChanges[k] - changeMean;
                sumOfSquares += diff * diff;
            }
            float variabilidad_giro = MathF.Sqrt(sumOfSquares / 9f);

            // Calcular rcs_promedio
            double rcsSum = 0;
            for (int k = 0; k < 10; k++) rcsSum += rcsValues[k];
            double rcs_promedio = rcsSum / 10.0;

            int tipo_amenaza = (int)threat.Type;

            // Escribir en formato CSV
            writer.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "{0:F4},{1:F4},{2:F4},{3:F4},{4:F4},{5}",
                velocidad_media,
                aceleracion_max,
                delta_altitud,
                variabilidad_giro,
                rcs_promedio,
                tipo_amenaza));
        }
    }

    private static AirThreat CreateRandomThreat(Classification type)
    {
        Vector3 position;
        Vector3 velocity;

        switch (type)
        {
            case Classification.Drone:
                // Altura Z: 100 - 1000m
                position = new Vector3(
                    (float)(_rand.NextDouble() * 10000 - 5000),
                    (float)(_rand.NextDouble() * 10000 - 5000),
                    (float)(_rand.NextDouble() * 900 + 100)
                );
                // Velocidad: 100 - 150 km/h (27.7 - 41.6 m/s)
                float speedDrone = (float)(_rand.NextDouble() * 13.9 + 27.7);
                Vector3 dirDrone = Vector3.Normalize(new Vector3(
                    (float)(_rand.NextDouble() * 2 - 1),
                    (float)(_rand.NextDouble() * 2 - 1),
                    0 // El dron mantiene altitud aproximadamente
                ));
                velocity = dirDrone * speedDrone;
                return new DroneThreat(position, velocity);

            case Classification.Fighter:
                // Altura Z: 5000 - 12000m
                position = new Vector3(
                    (float)(_rand.NextDouble() * 20000 - 10000),
                    (float)(_rand.NextDouble() * 20000 - 10000),
                    (float)(_rand.NextDouble() * 7000 + 5000)
                );
                // Velocidad: 900 - 1500 km/h (250 - 416.6 m/s)
                float speedFighter = (float)(_rand.NextDouble() * 166.6 + 250);
                Vector3 dirFighter = Vector3.Normalize(new Vector3(
                    (float)(_rand.NextDouble() * 2 - 1),
                    (float)(_rand.NextDouble() * 2 - 1),
                    (float)(_rand.NextDouble() * 0.2 - 0.1) // El caza puede cambiar de altitud levemente
                ));
                velocity = dirFighter * speedFighter;
                return new FighterThreat(position, velocity);

            case Classification.Missile:
                // Altura Z: 10 - 100m
                position = new Vector3(
                    (float)(_rand.NextDouble() * 10000 - 5000),
                    (float)(_rand.NextDouble() * 10000 - 5000),
                    (float)(_rand.NextDouble() * 90 + 10)
                );
                // Objetivo aleatorio en el suelo
                Vector3 target = new Vector3(
                    (float)(_rand.NextDouble() * 2000 - 1000),
                    (float)(_rand.NextDouble() * 2000 - 1000),
                    10
                );
                // Velocidad: 250 - 400 m/s
                float speedMissile = (float)(_rand.NextDouble() * 150 + 250);
                return new MissileThreat(position, target, speedMissile);

            default:
                throw new ArgumentException("Clasificación de amenaza no soportada.");
        }
    }

    private static void PrintThreatTelemetry(AirThreat threat, Vector3 radarPos)
    {
        Console.Write($"[{threat.Id} - {threat.Type,-7}] ");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"Real: ({threat.Position.X:F1}, {threat.Position.Y:F1}, {threat.Position.Z:F1}) ");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write($"| Radar: ({radarPos.X:F1}, {radarPos.Y:F1}, {radarPos.Z:F1}) ");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        float errorDistance = Vector3.Distance(threat.Position, radarPos);
        Console.WriteLine($"-> Error: {errorDistance:F2}m");

        Console.ResetColor();
    }
}