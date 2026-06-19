using System;

namespace RadarSystem.Core.Interfaces;

public record TramaTactica(
    Guid IdAmenaza,
    string Clasificacion,
    float Certeza,
    float PosicionX,
    float PosicionY,
    float PosicionZ,
    float VelocidadKmh,
    DateTime Timestamp
);