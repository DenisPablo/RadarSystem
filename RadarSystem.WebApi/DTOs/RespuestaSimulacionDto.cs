namespace RadarSystem.WebApi.DTOs;

public record RespuestaSimulacionDto
(
    bool exito,
    string Mensaje,
    string TimeStamp
);
