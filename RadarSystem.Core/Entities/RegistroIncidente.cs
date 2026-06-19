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
    bool? CoincidePrediccion = null
);
