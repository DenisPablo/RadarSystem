using Microsoft.ML.Data;

namespace RadarSystem.ML;

public class ThreatPrediction
{
    [ColumnName("PredictedLabel")]
    public uint PredictedLabel { get; set; }

    [ColumnName("Score")]
    public float[] Score { get; set; }
}