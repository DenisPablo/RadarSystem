using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RadarSystem.Core.Interfaces;

namespace RadarSystem.Tracking.Cu.Modelos;

public record RespuestaCambiarModeloDto(
    bool Exito,
    string Mensaje,
    string Algoritmo,
    string Version
);

public record CambiarModeloComando(string Algoritmo, string Version) : IRequest<RespuestaCambiarModeloDto>;

public class CambiarModeloManejador(IClasificadorIa clasificadorIa) 
    : IRequestHandler<CambiarModeloComando, RespuestaCambiarModeloDto>
{
    private readonly IClasificadorIa _clasificadorIa = clasificadorIa;

    public Task<RespuestaCambiarModeloDto> Handle(CambiarModeloComando request, CancellationToken cancellationToken)
    {
        string algoLower = request.Algoritmo.ToLower();
        string verLower = request.Version.ToLower();

        if (algoLower != "sdca" && algoLower != "gbm" && algoLower != "lightgbm")
        {
            return Task.FromResult(new RespuestaCambiarModeloDto(
                Exito: false,
                Mensaje: $"Algoritmo '{request.Algoritmo}' no soportado. Use 'sdca' o 'gbm'.",
                Algoritmo: request.Algoritmo,
                Version: request.Version
            ));
        }

        if (verLower != "activo" && verLower != "anterior")
        {
            return Task.FromResult(new RespuestaCambiarModeloDto(
                Exito: false,
                Mensaje: $"Versión '{request.Version}' no soportada. Use 'activo' o 'anterior'.",
                Algoritmo: request.Algoritmo,
                Version: request.Version
            ));
        }

        string folderModelos = Path.Combine(AppContext.BaseDirectory, "Modelos", algoLower);
        string rutaModelo = Path.Combine(folderModelos, $"{verLower}.zip");

        if (!File.Exists(rutaModelo))
        {
            return Task.FromResult(new RespuestaCambiarModeloDto(
                Exito: false,
                Mensaje: $"No se encontró el modelo solicitado en la ruta: {rutaModelo}",
                Algoritmo: request.Algoritmo,
                Version: request.Version
            ));
        }

        try
        {
            _clasificadorIa.CargarModelo(rutaModelo, algoLower, verLower);
            
            return Task.FromResult(new RespuestaCambiarModeloDto(
                Exito: true,
                Mensaje: $"Cambiado correctamente al modelo {algoLower} ({verLower}) en caliente.",
                Algoritmo: algoLower,
                Version: verLower
            ));
        }
        catch (Exception ex)
        {
            return Task.FromResult(new RespuestaCambiarModeloDto(
                Exito: false,
                Mensaje: $"Error al cargar el modelo: {ex.Message}",
                Algoritmo: request.Algoritmo,
                Version: request.Version
            ));
        }
    }
}
