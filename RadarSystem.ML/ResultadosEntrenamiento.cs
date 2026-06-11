namespace RadarSystem.ML;

public record ResultadosEntrenamiento(
    long TiempoEntrenamientoMs,
    double MicroAccuracy,
    double MacroAccuracy,
    double LogLoss
);
