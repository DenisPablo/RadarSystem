using System;
using System.Numerics;

namespace RadarSystem.Core.Entities;

public readonly record struct RegistroIncidente(
    Guid IdAmenaza,
    Clasificacion TipoAmenaza,
    DateTime HoraDeteccion,
    Vector3 PosicionOrigen,
    Vector3 UltimaPosicionConocida,
    bool EstaNeutralizado,
    bool? Confirmado = null,
    Clasificacion? TipoRealOperador = null,
    float VelocidadMedia = 0f,
    float AceleracionMax = 0f,
    float DeltaAltitud = 0f,
    float VariabilidadGiro = 0f,
    float RcsPromedio = 0f
);
