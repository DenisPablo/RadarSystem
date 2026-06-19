using System;
using System.IO;
using Microsoft.ML;
using RadarSystem.Core.Entities;
using RadarSystem.Core.Interfaces;

namespace RadarSystem.ML;

public class ClasificadorIa : IClasificadorIa
{
    private string _algoritmoActivo = "Heurístico";
    private string _versionActiva = "N/A";
    private string _rutaActiva = "Ninguna";
    private PredictionEngine<DatosAmenaza, PrediccionAmenaza>? _predEngine;
    private readonly object _lock = new();

    public ClasificadorIa()
    {
        try
        {
            // Ruta por defecto inicial
            string rutaModelo = Path.Combine(AppContext.BaseDirectory, "Modelos", "modelo.zip");

            if (File.Exists(rutaModelo))
            {
                CargarModelo(rutaModelo, "sdca", "activo");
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

    public void CargarModelo(string rutaModelo, string algoritmo, string version)
    {
        lock (_lock)
        {
            try
            {
                if (File.Exists(rutaModelo))
                {
                    var mlContext = new MLContext(seed: 42);
                    var modelo = mlContext.Model.Load(rutaModelo, out _);
                    _predEngine = mlContext.Model.CreatePredictionEngine<DatosAmenaza, PrediccionAmenaza>(modelo);
                    _algoritmoActivo = algoritmo;
                    _versionActiva = version;
                    _rutaActiva = rutaModelo;
                    Console.WriteLine($"[IA] Modelo cargado con éxito ({algoritmo} - {version}) desde: {rutaModelo}");
                }
                else
                {
                    throw new FileNotFoundException($"No se encontró el archivo del modelo en: {rutaModelo}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[IA] Error al inicializar el modelo ML.NET desde {rutaModelo}: {ex.Message}");
                throw;
            }
        }
    }

    public (string Algoritmo, string Version, string Ruta) ObtenerModeloActivo()
    {
        lock (_lock)
        {
            return (_algoritmoActivo, _versionActiva, _rutaActiva);
        }
    }

    public (string Tipo, float Certeza) PredecirTipo(float rcs, float velocidad)
    {
        PredictionEngine<DatosAmenaza, PrediccionAmenaza>? engine;
        lock (_lock)
        {
            engine = _predEngine;
        }

        if (engine != null)
        {
            try
            {
                var input = new DatosAmenaza
                {
                    RcsPromedio = rcs,
                    VelocidadMedia = velocidad,
                    AceleracionMax = 0,
                    DeltaAltitud = 0,
                    VariabilidadGiro = 0
                };

                var prediccion = engine.Predict(input);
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
