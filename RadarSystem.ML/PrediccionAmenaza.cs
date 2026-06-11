using Microsoft.ML.Data;

namespace RadarSystem.ML;

public class PrediccionAmenaza
{
    [ColumnName("PredictedLabel")]
    public uint EtiquetaPredicha { get; set; }

    [ColumnName("Score")]
    public float[] Puntaje { get; set; } = null!;
}