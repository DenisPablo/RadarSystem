using System;
using MediatR;
using RadarSystem.Core.Entities;

namespace RadarSystem.Tracking.Cu.Incidentes;

public record RegistrarFeedbackComando(
    Guid IdAmenaza,
    string? Confirmado,
    Clasificacion? TipoRealOperador
) : IRequest<RegistroIncidente?>;
