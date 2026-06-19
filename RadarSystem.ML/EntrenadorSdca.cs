using System;
using System.IO;
using Microsoft.ML;
using RadarSystem.Core.Entities;

namespace RadarSystem.ML;

public class EntrenadorSdca
{
    private readonly MLContext _mlContext;
    private readonly string _rutaDatosCsv;
    private readonly string _rutaSalidaModelo;

    public EntrenadorSdca(string rutaDatosCsv, string rutaSalidaModelo)
    {
        // Inicializamos el contexto de ML.NET con una semilla fija para que los test sean reproducibles
        _mlContext = new MLContext(seed: 42);
        _rutaDatosCsv = rutaDatosCsv;
        _rutaSalidaModelo = rutaSalidaModelo;
    }

    public ResultadosEntrenamiento EntrenarEvaluarYGuardar()
    {
        Console.WriteLine($"[Fabrica IA - SDCA] Cargando registros desde el dataset: {_rutaDatosCsv}");

        if (!File.Exists(_rutaDatosCsv))
        {
            throw new FileNotFoundException($"No se encontró el archivo: {_rutaDatosCsv}", _rutaDatosCsv);
        }

        IDataView datosBase = _mlContext.Data.LoadFromTextFile<DatosAmenaza>(
            path: _rutaDatosCsv,
            hasHeader: true,
            separatorChar: ','
        );

        // 2. Separar datos: 80% entrenamiento y 20% evaluación
        var particionDeDatos = _mlContext.Data.TrainTestSplit(datosBase, testFraction: 0.2, seed: 42);
        IDataView conjuntoDeEntrenamiento = particionDeDatos.TrainSet;
        IDataView conjuntoTesteo = particionDeDatos.TestSet;

        // 3. Crear la pipeline de ML.NET
        var pipelineProcesamiento = _mlContext.Transforms.Conversion.MapValueToKey(
            outputColumnName: "Label",
            inputColumnName: nameof(DatosAmenaza.TipoAmenaza)
        ).Append(_mlContext.Transforms.Concatenate(
            outputColumnName: "Features",
            nameof(DatosAmenaza.VelocidadMedia),
            nameof(DatosAmenaza.AceleracionMax),
            nameof(DatosAmenaza.DeltaAltitud),
            nameof(DatosAmenaza.VariabilidadGiro),
            nameof(DatosAmenaza.RcsPromedio)
        ));

        var algoritmoSdca = _mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(
            labelColumnName: "Label",
            featureColumnName: "Features"
        );

        // Enlazamos el Algoritmo a la Pipeline y reconvertimos al valor numérico Original
        var pipelineCompleto = pipelineProcesamiento
            .Append(algoritmoSdca)
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        // Entrenamos el Modelo y cronometramos
        var cronometro = System.Diagnostics.Stopwatch.StartNew();
        ITransformer modeloEntrenado = pipelineCompleto.Fit(conjuntoDeEntrenamiento);
        cronometro.Stop();

        Console.WriteLine($"[Fabrica IA - SDCA] Modelo entrenado en {cronometro.ElapsedMilliseconds} ms");

        // Evaluacion de calidad
        IDataView prediccionesTesteo = modeloEntrenado.Transform(conjuntoTesteo);
        
        var metricas = _mlContext.MulticlassClassification.Evaluate(prediccionesTesteo);

        // Imprimir Reporte Estadístico en Consola
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=============================================================");
        Console.WriteLine("📊 REPORTE DE CALIDAD: ARQUITECTURA SDCA (LINEAL)");
        Console.WriteLine("=============================================================");
        Console.ResetColor();
        Console.WriteLine($"🎯 Precisión Global (MicroAccuracy): {metricas.MicroAccuracy:P2}");
        Console.WriteLine($"📈 Precisión Promedio General (MacroAccuracy): {metricas.MacroAccuracy:P2}");
        Console.WriteLine($"📉 Pérdida Logarítmica (LogLoss): {metricas.LogLoss:F4}");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=============================================================");
        Console.ResetColor();

        // Guardamos el modelo
        string? directorioSalida = Path.GetDirectoryName(_rutaSalidaModelo);

        if (!string.IsNullOrEmpty(directorioSalida) && !Directory.Exists(directorioSalida))
        {
            Directory.CreateDirectory(directorioSalida);
            Console.WriteLine($"[Fabrica IA - SDCA] Directorio creado: {directorioSalida}");
        }
        
        _mlContext.Model.Save(modeloEntrenado, datosBase.Schema, _rutaSalidaModelo);
        Console.WriteLine($"[Fabrica IA - SDCA] Modelo guardado en: {_rutaSalidaModelo}");

        Console.ResetColor();
        return new ResultadosEntrenamiento(
            cronometro.ElapsedMilliseconds,
            metricas.MicroAccuracy,
            metricas.MacroAccuracy,
            metricas.LogLoss
        );
    }
}