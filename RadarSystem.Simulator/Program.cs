using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Threading;
using RadarSystem.Core.Entities;
using RadarSystem.Simulator.Noise;
using RadarSystem.Simulator.Threat;
using RadarSystem.ML;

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
            Console.WriteLine("3. Entrenar Modelo de IA (SDCA)");
            Console.WriteLine("4. Entrenar Modelo de IA (LightGBM)");
            Console.WriteLine("5. Ejecutar Comparativa (SDCA vs LightGBM)");
            Console.WriteLine("6. Salir");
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
                RunModelTraining();
            }
            else if (option == "4")
            {
                RunLightGbmTraining();
            }
            else if (option == "5")
            {
                RunModelComparison();
            }
            else if (option == "6")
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
        var airspaceThreats = new List<AmenazaAerea>
        {
            // Dron: Vuela bajo (Z: 500m), lento (Velocidad Y: 35 m/s ≈ 126 km/h)
            new AmenazaDron(new Vector3(0, 0, 500), new Vector3(0, 35, 0)),

            // Misil de Crucero: Ultra rápido (Velocidad Y: 250 m/s ≈ 900 km/h), va directo a destruir la base en (0, 5000, 10)
            new AmenazaMisil(new Vector3(-1000, 0, 100), new Vector3(0, 5000, 10), 250f),

            // Avión de Caza: Altura de combate (Z: 6000m), supersónico (Velocidad Y: 350 m/s ≈ 1260 km/h)
            new AmenazaCaza(new Vector3(2000, 0, 6000), new Vector3(0, 350, 0))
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
                Vector3 radarPosition = SimuladorSensorRadar.GenerarDeteccionRuidosa(threat);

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
                GenerateThreatCategory(writer, Clasificacion.Dron, 3333);
                GenerateThreatCategory(writer, Clasificacion.Caza, 3333);
                GenerateThreatCategory(writer, Clasificacion.Misil, 3334);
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

    private static void GenerateThreatCategory(StreamWriter writer, Clasificacion category, int count)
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
            AmenazaAerea threat = CreateRandomThreat(category);
            float initialZ = threat.Posicion.Z;

            for (int step = 0; step < 10; step++)
            {
                threat.ApplyTacticalBehavior(step * 1.0f);
                threat.UpdatePhysics(1.0f);

                speeds[step] = threat.Velocidad.Length();
                accelerations[step] = threat.Aceleracion.Length();
                directions[step] = threat.Velocidad.LengthSquared() > 0 ? Vector3.Normalize(threat.Velocidad) : Vector3.Zero;
                
                // Generamos ruido gaussiano para emular la fluctuación real del RCS en el sensor de radar (evita Data Leakage en ML.NET)
                double baseRcs = threat.SeccionEficazRadar;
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
            float delta_altitud = threat.Posicion.Z - initialZ;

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

            int tipo_amenaza = (int)threat.Tipo;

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

    private static AmenazaAerea CreateRandomThreat(Clasificacion type)
    {
        Vector3 position;
        Vector3 velocity;

        switch (type)
        {
            case Clasificacion.Dron:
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
                return new AmenazaDron(position, velocity);

            case Clasificacion.Caza:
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
                return new AmenazaCaza(position, velocity);

            case Clasificacion.Misil:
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
                return new AmenazaMisil(position, target, speedMissile);

            default:
                throw new ArgumentException("Clasificación de amenaza no soportada.");
        }
    }

    private static void RunModelTraining()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=============================================================");
        Console.WriteLine("🧠 ENTRENAMIENTO DE CLASIFICADOR DE AMENAZAS (SDCA)");
        Console.WriteLine("=============================================================");
        Console.ResetColor();

        string filenameCsv = "dataset_sintetico.csv";
        string filepathCsv = Path.Combine(AppContext.BaseDirectory, "../../../..", filenameCsv);
        string absolutePathCsv = Path.GetFullPath(filepathCsv);

        string filenameModelo = "modelo_entrenado.zip";
        string filepathModelo = Path.Combine(AppContext.BaseDirectory, "../../../../RadarSystem.ML/Modelos", filenameModelo);
        string absolutePathModelo = Path.GetFullPath(filepathModelo);

        if (!File.Exists(absolutePathCsv))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] No se encuentra el dataset en: {absolutePathCsv}");
            Console.WriteLine("Por favor, genere el dataset primero utilizando la opción 2 del menú.");
            Console.ResetColor();
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
            return;
        }

        try
        {
            var entrenador = new EntrenadorSdca(absolutePathCsv, absolutePathModelo);
            entrenador.EntrenarEvaluarYGuardar();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[ÉXITO] ¡Proceso de entrenamiento y evaluación finalizado!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] Ocurrió un error inesperado durante el entrenamiento: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
        Console.ReadKey();
    }

    private static void RunLightGbmTraining()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=============================================================");
        Console.WriteLine("🧠 ENTRENAMIENTO DE CLASIFICADOR DE AMENAZAS (LIGHTGBM)");
        Console.WriteLine("=============================================================");
        Console.ResetColor();

        string filenameCsv = "dataset_sintetico.csv";
        string filepathCsv = Path.Combine(AppContext.BaseDirectory, "../../../..", filenameCsv);
        string absolutePathCsv = Path.GetFullPath(filepathCsv);

        string filenameModelo = "modelo_entrenado_gbm.zip";
        string filepathModelo = Path.Combine(AppContext.BaseDirectory, "../../../../RadarSystem.ML/Modelos", filenameModelo);
        string absolutePathModelo = Path.GetFullPath(filepathModelo);

        if (!File.Exists(absolutePathCsv))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] No se encuentra el dataset en: {absolutePathCsv}");
            Console.WriteLine("Por favor, genere el dataset primero utilizando la opción 2 del menú.");
            Console.ResetColor();
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
            return;
        }

        try
        {
            var entrenador = new EntrenadorGbm(absolutePathCsv, absolutePathModelo);
            entrenador.EntrenarEvaluarYGuardar();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[ÉXITO] ¡Proceso de entrenamiento y evaluación finalizado!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] Ocurrió un error inesperado durante el entrenamiento: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
        Console.ReadKey();
    }

    private static void RunModelComparison()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=============================================================");
        Console.WriteLine("📊 COMPARATIVA DE MODELOS DE CLASIFICACIÓN (SDCA VS LIGHTGBM)");
        Console.WriteLine("=============================================================");
        Console.ResetColor();

        string filenameCsv = "dataset_sintetico.csv";
        string filepathCsv = Path.Combine(AppContext.BaseDirectory, "../../../..", filenameCsv);
        string absolutePathCsv = Path.GetFullPath(filepathCsv);

        string fileSdca = Path.Combine(AppContext.BaseDirectory, "../../../../RadarSystem.ML/Modelos", "modelo_entrenado.zip");
        string fileGbm = Path.Combine(AppContext.BaseDirectory, "../../../../RadarSystem.ML/Modelos", "modelo_entrenado_gbm.zip");

        if (!File.Exists(absolutePathCsv))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] No se encuentra el dataset en: {absolutePathCsv}");
            Console.WriteLine("Por favor, genere el dataset primero utilizando la opción 2 del menú.");
            Console.ResetColor();
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.WriteLine("\n[1/2] Entrenando Modelo Lineal (SDCA)...");
            var entrenadorSdca = new EntrenadorSdca(absolutePathCsv, Path.GetFullPath(fileSdca));
            var resSdca = entrenadorSdca.EntrenarEvaluarYGuardar();

            Console.WriteLine("\n[2/2] Entrenando Bosque de Decisión (LightGBM)...");
            var entrenadorGbm = new EntrenadorGbm(absolutePathCsv, Path.GetFullPath(fileGbm));
            var resGbm = entrenadorGbm.EntrenarEvaluarYGuardar();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=======================================================================");
            Console.WriteLine("📊 TABLA COMPARATIVA: CLASIFICADORES DE AMENAZAS TÁCTICAS");
            Console.WriteLine("=======================================================================");
            Console.ResetColor();

            Console.WriteLine("{0,-30} | {1,-18} | {2,-18}", "Métrica / Parámetro", "SDCA (Lineal)", "LightGBM (Árboles)");
            Console.WriteLine(new string('-', 71));

            Console.Write("{0,-30} | ", "Tiempo de Cómputo (ms)");
            PintarValorComparativo(resSdca.TiempoEntrenamientoMs, resGbm.TiempoEntrenamientoMs, true, $"{resSdca.TiempoEntrenamientoMs} ms", $"{resGbm.TiempoEntrenamientoMs} ms");

            Console.Write("{0,-30} | ", "Precisión Global (Micro)");
            PintarValorComparativo(resSdca.MicroAccuracy, resGbm.MicroAccuracy, false, $"{resSdca.MicroAccuracy:P2}", $"{resGbm.MicroAccuracy:P2}");

            Console.Write("{0,-30} | ", "Precisión Promedio (Macro)");
            PintarValorComparativo(resSdca.MacroAccuracy, resGbm.MacroAccuracy, false, $"{resSdca.MacroAccuracy:P2}", $"{resGbm.MacroAccuracy:P2}");

            Console.Write("{0,-30} | ", "Pérdida Logarítmica (LogLoss)");
            PintarValorComparativo(resSdca.LogLoss, resGbm.LogLoss, true, $"{resSdca.LogLoss:F4}", $"{resGbm.LogLoss:F4}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=======================================================================");
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("📌 CONCLUSIÓN:");
            Console.ResetColor();
            if (resGbm.MicroAccuracy > resSdca.MicroAccuracy)
            {
                Console.WriteLine("El modelo LightGBM (No Lineal) tiene una mejor precisión predictiva general.");
            }
            else if (resGbm.MicroAccuracy < resSdca.MicroAccuracy)
            {
                Console.WriteLine("El modelo SDCA (Lineal) tiene una precisión predictiva superior.");
            }
            else
            {
                Console.WriteLine("Ambos modelos tienen la misma precisión predictiva.");
            }

            if (resSdca.TiempoEntrenamientoMs < resGbm.TiempoEntrenamientoMs)
            {
                Console.WriteLine("El entrenamiento de SDCA fue más rápido que el de LightGBM.");
            }
            else if (resSdca.TiempoEntrenamientoMs > resGbm.TiempoEntrenamientoMs)
            {
                Console.WriteLine("El entrenamiento de LightGBM fue más rápido que el de SDCA.");
            }
            else
            {
                Console.WriteLine("Ambos modelos tardaron el mismo tiempo en entrenarse.");
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] Ocurrió un error al ejecutar la comparativa: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
        Console.ReadKey();
    }

    private static void PintarValorComparativo(double valSdca, double valGbm, bool menorEsMejor, string stringSdca, string stringGbm)
    {
        bool sdcaEsMejor = menorEsMejor ? (valSdca < valGbm) : (valSdca > valGbm);
        bool gbmEsMejor = menorEsMejor ? (valGbm < valSdca) : (valGbm > valSdca);

        if (sdcaEsMejor)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("{0,-18}", stringSdca + " (Mejor)");
            Console.ResetColor();
            Console.Write(" | ");
            Console.Write("{0,-18}", stringGbm);
            Console.WriteLine();
        }
        else if (gbmEsMejor)
        {
            Console.Write("{0,-18}", stringSdca);
            Console.Write(" | ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("{0,-18}", stringGbm + " (Mejor)");
            Console.ResetColor();
            Console.WriteLine();
        }
        else
        {
            Console.Write("{0,-18}", stringSdca);
            Console.Write(" | ");
            Console.Write("{0,-18}", stringGbm);
            Console.WriteLine();
        }
    }

    private static void PrintThreatTelemetry(AmenazaAerea threat, Vector3 radarPos)
    {
        Console.Write($"[{threat.Id} - {threat.Tipo,-7}] ");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"Real: ({threat.Posicion.X:F1}, {threat.Posicion.Y:F1}, {threat.Posicion.Z:F1}) ");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write($"| Radar: ({radarPos.X:F1}, {radarPos.Y:F1}, {radarPos.Z:F1}) ");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        float errorDistance = Vector3.Distance(threat.Posicion, radarPos);
        Console.WriteLine($"-> Error: {errorDistance:F2}m");

        Console.ResetColor();
    }
}