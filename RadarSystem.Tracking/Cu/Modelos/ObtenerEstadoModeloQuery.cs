using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RadarSystem.Core.Interfaces;

namespace RadarSystem.Tracking.Cu.Modelos;

public record InfoModeloDto(
    string AlgoritmoActivo,
    string VersionActiva,
    string RutaActiva,
    bool SdcaActivoDisponible,
    bool SdcaAnteriorDisponible,
    bool GbmActivoDisponible,
    bool GbmAnteriorDisponible
);

public record ObtenerEstadoModeloQuery : IRequest<InfoModeloDto>;

public class ObtenerEstadoModeloManejador(IClasificadorIa clasificadorIa) 
    : IRequestHandler<ObtenerEstadoModeloQuery, InfoModeloDto>
{
    private readonly IClasificadorIa _clasificadorIa = clasificadorIa;

    public Task<InfoModeloDto> Handle(ObtenerEstadoModeloQuery request, CancellationToken cancellationToken)
    {
        var (alg, ver, ruta) = _clasificadorIa.ObtenerModeloActivo();
        
        string baseDir = Path.Combine(AppContext.BaseDirectory, "Modelos");
        
        bool sdcaActivo = File.Exists(Path.Combine(baseDir, "sdca", "activo.zip"));
        bool sdcaAnterior = File.Exists(Path.Combine(baseDir, "sdca", "anterior.zip"));
        
        bool gbmActivo = File.Exists(Path.Combine(baseDir, "gbm", "activo.zip"));
        bool gbmAnterior = File.Exists(Path.Combine(baseDir, "gbm", "anterior.zip"));
        
        var dto = new InfoModeloDto(
            AlgoritmoActivo: alg,
            VersionActiva: ver,
            RutaActiva: ruta,
            SdcaActivoDisponible: sdcaActivo,
            SdcaAnteriorDisponible: sdcaAnterior,
            GbmActivoDisponible: gbmActivo,
            GbmAnteriorDisponible: gbmAnterior
        );
        
        return Task.FromResult(dto);
    }
}
