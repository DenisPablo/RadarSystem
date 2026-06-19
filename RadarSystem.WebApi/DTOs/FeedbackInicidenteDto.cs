using RadarSystem.Core.Entities;

namespace RadarSystem.WebApi.DTOs;

public record FeedbackIncidenteDto(
    string Confirmado,
    Clasificacion? TipoRealOperador
    );