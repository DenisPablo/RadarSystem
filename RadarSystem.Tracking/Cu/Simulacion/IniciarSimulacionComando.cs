using MediatR;

namespace RadarSystem.Tracking.Cu.Simulacion;

public record IniciarSimulacionComando() : IRequest<bool>;
