using System.Threading;
using System.Threading.Tasks;
using RadarSystem.Tracking.Cu.Simulacion;

namespace RadarSystem.Simulator;

public class ServicioSimulacion : IServicioSimulacion
{
    private CancellationTokenSource? _cts;
    private Task? _simulationTask;

    public bool EstaActiva => _simulationTask != null && !_simulationTask.IsCompleted;

    public Task IniciarSimulacionAsync()
    {
        if (EstaActiva)
        {
            return Task.CompletedTask;
        }

        _cts = new CancellationTokenSource();
        _simulationTask = Task.Run(() => BucleSimulacionAsync(_cts.Token));

        return Task.CompletedTask;
    }

    public async Task DetenerSimulacionAsync()
    {
        if (_cts != null)
        {
            await _cts.CancelAsync();
        }

        if (_simulationTask != null)
        {
            try
            {
                await _simulationTask;
            }
            catch (TaskCanceledException)
            {
                // Silenciar cancelación esperada
            }
            finally
            {
                _simulationTask = null;
                _cts?.Dispose();
                _cts = null;
            }
        }
    }

    private async Task BucleSimulacionAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            // Aquí se ejecutaría el ciclo del motor físico en segundo plano
            await Task.Delay(1000, cancellationToken);
        }
    }
}
