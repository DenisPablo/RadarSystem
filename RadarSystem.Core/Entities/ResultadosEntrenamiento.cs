namespace RadarSystem.Core.Entities;

public record ResultadosEntrenamiento(
    long TiempoEntrenamientoMs,
    double MicroAccuracy,
    double MacroAccuracy,
    double LogLoss
);
