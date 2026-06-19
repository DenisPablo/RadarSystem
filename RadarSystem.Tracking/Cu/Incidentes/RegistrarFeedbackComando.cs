using System;
using MediatR;
using RadarSystem.Core.Entities;

namespace RadarSystem.Tracking.Cu.Incidentes;

public record RegistrarFeedbackComando(
    Guid IdAmenaza,
    string? Confirmado,
    bool CoincidePrediccion
) : IRequest<RegistroIncidente?>;
