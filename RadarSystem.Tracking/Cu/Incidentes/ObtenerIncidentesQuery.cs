using System.Collections.Generic;
using MediatR;
using RadarSystem.Core.Entities;

namespace RadarSystem.Tracking.Cu.Incidentes;

public record ObtenerIncidentesQuery() : IRequest<IEnumerable<RegistroIncidente>>;
