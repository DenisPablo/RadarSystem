using Microsoft.ML.Data;

namespace RadarSystem.ML;

public class DatosAmenaza
{
    [LoadColumn(0)]
    public float VelocidadMedia { get; set; }

    [LoadColumn(1)]
    public float AceleracionMax { get; set; }

    [LoadColumn(2)]
    public float DeltaAltitud { get; set; }

    [LoadColumn(3)]
    public float VariabilidadGiro { get; set; }

    [LoadColumn(4)]
    public float RcsPromedio { get; set; }

    [LoadColumn(5)]
    public float TipoAmenaza { get; set; }
}