using MediatR;

namespace RadarSystem.Tracking.Cu.Incidentes;

public record ExportarIncidentesCsvQuery(string Formato) : IRequest<byte[]>;
