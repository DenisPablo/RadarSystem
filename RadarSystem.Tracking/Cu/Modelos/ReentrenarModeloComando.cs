using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RadarSystem.Core.Entities;
using RadarSystem.Core.Interfaces;

namespace RadarSystem.Tracking.Cu.Modelos;

public record RespuestaReentrenamientoDto(
    bool Exito,
    string Mensaje,
    long TiempoEntrenamientoMs,
    double MicroAccuracy,
    double MacroAccuracy,
    double LogLoss
);

public record ReentrenarModeloComando(string Algoritmo) : IRequest<RespuestaReentrenamientoDto>;

public class ReentrenarModeloManejador(
    IRepositorioIncidentes repositorioIncidentes,
    IEntrenadorModelo entrenadorModelo
) : IRequestHandler<ReentrenarModeloComando, RespuestaReentrenamientoDto>
{
    private readonly IRepositorioIncidentes _repositorioIncidentes = repositorioIncidentes;
    private readonly IEntrenadorModelo _entrenadorModelo = entrenadorModelo;

    public async Task<RespuestaReentrenamientoDto> Handle(ReentrenarModeloComando request, CancellationToken cancellationToken)
    {
        var incidentes = await _repositorioIncidentes.ObtenerTodosAsync();
        var confirmados = incidentes.Where(x => x.Confirmado == true).ToList();

        if (confirmados.Count == 0)
        {
            return new RespuestaReentrenamientoDto(
                Exito: false,
                Mensaje: "No hay registros confirmados por el operador para realizar el entrenamiento.",
                TiempoEntrenamientoMs: 0,
                MicroAccuracy: 0,
                MacroAccuracy: 0,
                LogLoss: 0
            );
        }

        // Crear archivo CSV temporal en el directorio de la app
        string dirTemp = Path.Combine(AppContext.BaseDirectory, "Temp");
        if (!Directory.Exists(dirTemp))
        {
            Directory.CreateDirectory(dirTemp);
        }
        string tempCsvPath = Path.Combine(dirTemp, $"datos_entrenamiento_{Guid.NewGuid():N}.csv");

        try
        {
            using (var writer = new StreamWriter(tempCsvPath, false, Encoding.UTF8))
            {
                writer.WriteLine("velocidad_media,aceleracion_max,delta_altitud,variabilidad_giro,rcs_promedio,tipo_amenaza");
                foreach (var inc in confirmados)
                {
                    writer.WriteLine(string.Format(CultureInfo.InvariantCulture,
                        "{0:F4},{1:F4},{2:F4},{3:F4},{4:F4},{5}",
                        inc.VelocidadMedia,
                        inc.AceleracionMax,
                        inc.DeltaAltitud,
                        inc.VariabilidadGiro,
                        inc.RcsPromedio,
                        inc.TipoRealOperador.HasValue ? (int)inc.TipoRealOperador.Value : (int)inc.TipoAmenaza
                    ));
                }
            }

            // Entrenar el modelo
            var resultados = await _entrenadorModelo.EntrenarAsync(tempCsvPath, request.Algoritmo);

            return new RespuestaReentrenamientoDto(
                Exito: true,
                Mensaje: $"Modelo entrenado y guardado correctamente como activo para el algoritmo '{request.Algoritmo}'.",
                TiempoEntrenamientoMs: resultados.TiempoEntrenamientoMs,
                MicroAccuracy: resultados.MicroAccuracy,
                MacroAccuracy: resultados.MacroAccuracy,
                LogLoss: resultados.LogLoss
            );
        }
        catch (Exception ex)
        {
            return new RespuestaReentrenamientoDto(
                Exito: false,
                Mensaje: $"Error durante el entrenamiento: {ex.Message}",
                TiempoEntrenamientoMs: 0,
                MicroAccuracy: 0,
                MacroAccuracy: 0,
                LogLoss: 0
            );
        }
        finally
        {
            // Limpieza
            try
            {
                if (File.Exists(tempCsvPath))
                {
                    File.Delete(tempCsvPath);
                }
            }
            catch
            {
                // Ignorar error de limpieza
            }
        }
    }
}
