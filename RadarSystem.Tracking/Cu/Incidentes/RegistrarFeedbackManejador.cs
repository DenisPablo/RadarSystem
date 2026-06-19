using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RadarSystem.Core.Entities;
using RadarSystem.Core.Interfaces;

namespace RadarSystem.Tracking.Cu.Incidentes;

public class RegistrarFeedbackManejador(IRepositorioIncidentes repositorioIncidentes)
    : IRequestHandler<RegistrarFeedbackComando, RegistroIncidente?>
{
    private readonly IRepositorioIncidentes _repositorioIncidentes = repositorioIncidentes;

    public async Task<RegistroIncidente?> Handle(RegistrarFeedbackComando request, CancellationToken cancellationToken)
    {
        var existente = await _repositorioIncidentes.ObtenerPorIdAmenazaAsync(request.IdAmenaza);
        if (existente == null)
        {
            return null;
        }

        bool? confirmadoValor = request.Confirmado?.ToLower() switch
        {
            "confirmado" or "true" => true,
            "falso positivo" or "false" => false,
            _ => null
        };

        await _repositorioIncidentes.ActualizarFeedbackAsync(request.IdAmenaza, confirmadoValor, request.CoincidePrediccion);

        // Retornamos el estado actualizado del incidente
        return await _repositorioIncidentes.ObtenerPorIdAmenazaAsync(request.IdAmenaza);
    }
}
