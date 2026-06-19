using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using RadarSystem.Core.Entities;
using RadarSystem.Core.Interfaces;

namespace RadarSystem.Tracking.Cu.Incidentes;

public class ObtenerIncidentesManejador(IRepositorioIncidentes repositorioIncidentes) 
    : IRequestHandler<ObtenerIncidentesQuery, IEnumerable<RegistroIncidente>>
{
    private readonly IRepositorioIncidentes _repositorioIncidentes = repositorioIncidentes;

    public async Task<IEnumerable<RegistroIncidente>> Handle(ObtenerIncidentesQuery request, CancellationToken cancellationToken)
    {
        return await _repositorioIncidentes.ObtenerTodosAsync();
    }
}
