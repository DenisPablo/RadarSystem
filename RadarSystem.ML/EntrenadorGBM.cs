using System;
using System.IO;
using Microsoft.ML;
using RadarSystem.Core.Entities;

namespace RadarSystem.ML;

public class EntrenadorGbm(string rutaDatosCsv, string rutaSalidaModelo)
{
    private readonly MLContext _mlContext = new(seed: 42);
    private readonly string _rutaDatosCsv = rutaDatosCsv;
    private readonly string _rutaSalidaModelo = rutaSalidaModelo;

    public ResultadosEntrenamiento EntrenarEvaluarYGuardar()
    {
        Console.WriteLine("\n[FÁBRICA IA - LightGBM] Cargando registros para entrenamiento avanzado...");

        if (!File.Exists(_rutaDatosCsv))
        {
            throw new FileNotFoundException($"No se encontró el archivo de datos en: {_rutaDatosCsv}");
        }

        // 1. Cargar el dataset CSV
        IDataView datosBase = _mlContext.Data.LoadFromTextFile<DatosAmenaza>(
            path: _rutaDatosCsv,
            hasHeader: true,
            separatorChar: ','
        );

        // 2. Particionar los datos (80% Entrenamiento / 20% Testeo de control)
        var particionDatos = _mlContext.Data.TrainTestSplit(datosBase, testFraction: 0.2, seed: 42);
        IDataView conjuntoEntrenamiento = particionDatos.TrainSet;
        IDataView conjuntoTesteo = particionDatos.TestSet;

        // 3. Pipeline de Transformación de Datos (Idéntico a SDCA para mantener consistencia)
        var pipelineProcesamiento = _mlContext.Transforms.Conversion.MapValueToKey(
                outputColumnName: "Label",
                inputColumnName: nameof(DatosAmenaza.TipoAmenaza)
            )
            .Append(_mlContext.Transforms.Concatenate(
                outputColumnName: "Features",
                nameof(DatosAmenaza.VelocidadMedia),
                nameof(DatosAmenaza.AceleracionMax),
                nameof(DatosAmenaza.DeltaAltitud),
                nameof(DatosAmenaza.VariabilidadGiro),
                nameof(DatosAmenaza.RcsPromedio)
            ));

        // 4. Configurar el algoritmo LightGBM (Gradient Boosting Multiclass Trainer)
        var algoritmoGbm = _mlContext.MulticlassClassification.Trainers.LightGbm(
            labelColumnName: "Label",
            featureColumnName: "Features"
        );

        // Enlazamos el algoritmo y configuramos la reconversión de etiquetas de salida
        var pipelineCompleto = pipelineProcesamiento
            .Append(algoritmoGbm)
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        Console.WriteLine("[INFO] Cultivando el bosque de árboles de decisión indexados (LightGBM)...");

        // 5. Entrenamiento puro (Cómputo pesado de ramificaciones en la CPU)
        var cronometro = System.Diagnostics.Stopwatch.StartNew();
        ITransformer modeloEntrenado = pipelineCompleto.Fit(conjuntoEntrenamiento);
        cronometro.Stop();

        Console.WriteLine($"[OK] Bosque de decisión estructurado en: {cronometro.ElapsedMilliseconds} ms");

        // 6. Evaluación de Calidad cruzada con el 20% de control
        IDataView prediccionesTesteo = modeloEntrenado.Transform(conjuntoTesteo);
        var metricas = _mlContext.MulticlassClassification.Evaluate(prediccionesTesteo, "Label", "Score", "PredictedLabel");

        // 7. Imprimir Reporte Estadístico de Alta Precisión
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=============================================================");
        Console.WriteLine("📊 REPORTE DE CALIDAD: ARQUITECTURA LIGHTGBM (ÁRBOLES)");
        Console.WriteLine("=============================================================");
        Console.ResetColor();
        Console.WriteLine($"⏱️  Tiempo de Cómputo: {cronometro.ElapsedMilliseconds} ms");
        Console.WriteLine($"🎯 Precisión Global (MicroAccuracy): {metricas.MicroAccuracy:P2}");
        Console.WriteLine($"📈 Precisión Promedio General (MacroAccuracy): {metricas.MacroAccuracy:P2}");
        Console.WriteLine($"📉 Pérdida Logarítmica (LogLoss): {metricas.LogLoss:F4}");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=============================================================");
        Console.ResetColor();

        // 8. Guardar el nuevo cerebro de clasificación no lineal (.zip)
        string? directorioSalida = Path.GetDirectoryName(_rutaSalidaModelo);
        if (!string.IsNullOrEmpty(directorioSalida) && !Directory.Exists(directorioSalida))
        {
            Directory.CreateDirectory(directorioSalida);
        }

        _mlContext.Model.Save(modeloEntrenado, conjuntoEntrenamiento.Schema, _rutaSalidaModelo);
        Console.WriteLine($"[ÉXITO] Archivo binario de LightGBM guardado en: {_rutaSalidaModelo}\n");

        return new ResultadosEntrenamiento(
            cronometro.ElapsedMilliseconds,
            metricas.MicroAccuracy,
            metricas.MacroAccuracy,
            metricas.LogLoss
        );
    }
}