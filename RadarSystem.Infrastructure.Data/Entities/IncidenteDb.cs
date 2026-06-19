using System;

namespace RadarSystem.Infrastructure.Data.Entities;

public class IncidenteDb
{
    // Usamos el Id de la amenaza como Clave Primaria (un incidente por amenaza detectada)
    public Guid IdAmenaza { get; set; }
    
    public int TipoAmenaza { get; set; } // Almacenado como INT (0: Drone, 1: Fighter, 2: Missile) según tu spec
    public DateTime HoraDeteccion { get; set; }
    
    // Almacenamos los componentes del Vector3 de forma plana en columnas de Postgres
    public float OrigenX { get; set; }
    public float OrigenY { get; set; }
    public float OrigenZ { get; set; }
    
    public float UltimoX { get; set; }
    public float UltimoY { get; set; }
    public float UltimoZ { get; set; }
    
    public bool EstaNeutralizado { get; set; }

    public bool? Confirmado { get; set; }
    public int? TipoRealOperador { get; set; }
    
    // Variables de telemetría física para entrenamiento de IA
    public float VelocidadMedia { get; set; }
    public float AceleracionMax { get; set; }
    public float DeltaAltitud { get; set; }
    public float VariabilidadGiro { get; set; }
    public float RcsPromedio { get; set; } 
}