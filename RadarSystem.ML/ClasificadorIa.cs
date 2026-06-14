using System;
using System.IO;
using Microsoft.ML;
using RadarSystem.Core.Entities;

namespace RadarSystem.ML;

public class ClasificadorIa
{
    private readonly PredictionEngine<DatosAmenaza, PrediccionAmenaza>? _predEngine;

    public ClasificadorIa()
    {
        try
        {
            string rutaModelo = Path.Combine(AppContext.BaseDirectory, "Modelos", "modelo.zip");

            if (File.Exists(rutaModelo))
            {
                var mlContext = new MLContext(seed: 42);
                var modelo = mlContext.Model.Load(rutaModelo, out _);
                _predEngine = mlContext.Model.CreatePredictionEngine<DatosAmenaza, PrediccionAmenaza>(modelo);
                Console.WriteLine($"[IA] Modelo cargado con éxito desde: {rutaModelo}");
            }
            else
            {
                Console.WriteLine($"[IA] No se encontró el modelo entrenado en {rutaModelo}. Se utilizará clasificación heurística.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[IA] Error al inicializar el modelo ML.NET: {ex.Message}. Usando heurísticas.");
            _predEngine = null;
        }
    }

    public (string Tipo, float Certeza) PredecirTipo(double rcs, float velocidad)
    {
        if (_predEngine != null)
        {
            try
            {
                var input = new DatosAmenaza
                {
                    RcsPromedio = (float)rcs,
                    VelocidadMedia = velocidad,
                    AceleracionMax = 0,
                    DeltaAltitud = 0,
                    VariabilidadGiro = 0
                };

                var prediccion = _predEngine.Predict(input);
                Clasificacion tipo = (Clasificacion)prediccion.EtiquetaPredicha;

                float certeza = 1.0f;
                if (prediccion.Puntaje != null && prediccion.Puntaje.Length > 0)
                {
                    float maxScore = 0;
                    foreach (var s in prediccion.Puntaje)
                    {
                        if (s > maxScore) maxScore = s;
                    }
                    certeza = maxScore;
                }

                return (tipo.ToString(), certeza);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[IA] Falló la inferencia con ML.NET: {ex.Message}. Usando regla heurística.");
            }
        }

        // Lógica Heurística de Respaldo (Si no existe el modelo o falla la inferencia)
        if (rcs < 0.2f && velocidad > 100f)
        {
            return (Clasificacion.Misil.ToString(), 0.95f);
        }
        if (rcs < 0.6f && velocidad < 50f)
        {
            return (Clasificacion.Dron.ToString(), 0.90f);
        }
        
        return (Clasificacion.Caza.ToString(), 0.85f);
    }
}
