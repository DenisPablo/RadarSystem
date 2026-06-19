using MediatR;

namespace RadarSystem.Tracking.Cu.Simulacion;

public record DetenerSimulacionComando() : IRequest<bool>;
