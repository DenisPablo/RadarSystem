using System;
using System.IO;
using System.Threading.Tasks;
using RadarSystem.Core.Entities;
using RadarSystem.Core.Interfaces;

namespace RadarSystem.ML;

public class EntrenadorModeloUnificado : IEntrenadorModelo
{
    public Task<ResultadosEntrenamiento> EntrenarAsync(string rutaCsv, string algoritmo)
    {
        return Task.Run(() =>
        {
            string algoLower = algoritmo.ToLower();
            string folderModelos = Path.Combine(AppContext.BaseDirectory, "Modelos", algoLower);
            
            if (!Directory.Exists(folderModelos))
            {
                Directory.CreateDirectory(folderModelos);
            }
            
            string rutaActivo = Path.Combine(folderModelos, "activo.zip");
            string rutaAnterior = Path.Combine(folderModelos, "anterior.zip");
            
            // Si ya existe un modelo activo, rotar a anterior
            if (File.Exists(rutaActivo))
            {
                if (File.Exists(rutaAnterior))
                {
                    File.Delete(rutaAnterior);
                }
                File.Move(rutaActivo, rutaAnterior);
                Console.WriteLine($"[Entrenador] Rotando modelo activo a anterior para el algoritmo {algoritmo}");
            }
            
            ResultadosEntrenamiento resultados;
            
            if (algoLower == "gbm" || algoLower == "lightgbm")
            {
                var entrenador = new EntrenadorGbm(rutaCsv, rutaActivo);
                resultados = entrenador.EntrenarEvaluarYGuardar();
            }
            else
            {
                // Por defecto o sdca
                var entrenador = new EntrenadorSdca(rutaCsv, rutaActivo);
                resultados = entrenador.EntrenarEvaluarYGuardar();
            }

            // Copiar a la ruta principal para compatibilidad por defecto
            string rutaModeloGlobal = Path.Combine(AppContext.BaseDirectory, "Modelos", "modelo.zip");
            try
            {
                string? dirGlobal = Path.GetDirectoryName(rutaModeloGlobal);
                if (dirGlobal != null && !Directory.Exists(dirGlobal))
                {
                    Directory.CreateDirectory(dirGlobal);
                }
                File.Copy(rutaActivo, rutaModeloGlobal, overwrite: true);
                Console.WriteLine($"[Entrenador] Copiado nuevo modelo entrenado a la ruta global {rutaModeloGlobal}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Entrenador] Error al copiar modelo entrenado a ruta global: {ex.Message}");
            }

            return resultados;
        });
    }
}
