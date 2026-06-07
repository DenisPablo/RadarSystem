using System;
using System.Numerics;

namespace RadarSystem.Core.Entities;

public readonly record struct IncidentRecord(
    Guid ThreatId,
    Classification ThreatType,
    DateTime DetectionTime,
    Vector3 OriginPosition,
    Vector3 LastKnownPosition,
    bool IsNeutralized
);
