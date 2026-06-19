using System;
using RadarSystem.Core.Entities;

namespace RadarSystem.WebApi.Dtos;

public record AmenazaDto(
    Guid Id,
    Clasificacion TipoAmenaza,          
    float CertezaClasificacion,   
    float PosicionX,
    float PosicionY,
    float PosicionZ,
    float VelocidadKmh            
);