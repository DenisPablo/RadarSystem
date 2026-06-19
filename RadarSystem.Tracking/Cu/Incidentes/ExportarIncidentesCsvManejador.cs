using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RadarSystem.Core.Entities;
using RadarSystem.Core.Interfaces;

namespace RadarSystem.Tracking.Cu.Incidentes;

public class ExportarIncidentesCsvManejador(
    IRepositorioIncidentes repositorioIncidentes
) : IRequestHandler<ExportarIncidentesCsvQuery, byte[]>
{
    private readonly IRepositorioIncidentes _repositorioIncidentes = repositorioIncidentes;

    public async Task<byte[]> Handle(ExportarIncidentesCsvQuery request, CancellationToken cancellationToken)
    {
        var incidentes = await _repositorioIncidentes.ObtenerTodosAsync();
        using var memoryStream = new MemoryStream();
        using (var writer = new StreamWriter(memoryStream, Encoding.UTF8))
        {
            if (request.Formato?.ToLower() == "crudo")
            {
                // Formato crudo: todas las columnas de la BD
                writer.WriteLine("id_amenaza,tipo_amenaza,hora_deteccion,origen_x,origen_y,origen_z,ultimo_x,ultimo_y,ultimo_z,esta_neutralizado,confirmado,tipo_real_operador,velocidad_media,aceleracion_max,delta_altitud,variabilidad_giro,rcs_promedio");

                foreach (var inc in incidentes)
                {
                    writer.WriteLine(string.Format(CultureInfo.InvariantCulture,
                         "{0},{1},{2:yyyy-MM-ddTHH:mm:ssZ},{3:F4},{4:F4},{5:F4},{6:F4},{7:F4},{8:F4},{9},{10},{11},{12:F4},{13:F4},{14:F4},{15:F4},{16:F4}",
                         inc.IdAmenaza,
                         (int)inc.TipoAmenaza,
                         inc.HoraDeteccion,
                         inc.PosicionOrigen.X,
                         inc.PosicionOrigen.Y,
                         inc.PosicionOrigen.Z,
                         inc.UltimaPosicionConocida.X,
                         inc.UltimaPosicionConocida.Y,
                         inc.UltimaPosicionConocida.Z,
                         inc.EstaNeutralizado,
                         inc.Confirmado?.ToString().ToLower() ?? "null",
                         inc.TipoRealOperador.HasValue ? ((int)inc.TipoRealOperador.Value).ToString() : "null",
                         inc.VelocidadMedia,
                         inc.AceleracionMax,
                         inc.DeltaAltitud,
                         inc.VariabilidadGiro,
                         inc.RcsPromedio
                    ));
                }
            }
            else
            {
                // Formato entrenamiento: compatible con ML.NET (SDCA/LightGBM)
                // Solo registros validados por el operador (Confirmado == true)
                writer.WriteLine("velocidad_media,aceleracion_max,delta_altitud,variabilidad_giro,rcs_promedio,tipo_amenaza");

                var incidentesConfirmados = incidentes.Where(x => x.Confirmado == true);

                foreach (var inc in incidentesConfirmados)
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
        }

        return memoryStream.ToArray();
    }
}
