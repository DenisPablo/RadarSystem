using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using RadarSystem.Core.Entities;
using RadarSystem.Tracking;
using RadarSystem.Tracking.Algoritmos;
using RadarSystem.Tracking.Cu.Simulacion;
using RadarSystem.ML;

namespace RadarSystem.Simulator;

public class ServicioSimulacion : IServicioSimulacion
{
    private CancellationTokenSource? _cts;
    private Task? _tareaSimulacion;

    private readonly MotorFisico _motorFisico = new();
    private readonly Dictionary<Guid, FiltroKalman3D> _filtrosPorAmenaza = new();
    private readonly ClasificadorIa _clasificadorIa = new();

    public bool EstaActiva => _tareaSimulacion != null && !_tareaSimulacion.IsCompleted;

    public Task IniciarSimulacionAsync()
    {
        if (EstaActiva)
        {
            return Task.CompletedTask;
        }

        _cts = new CancellationTokenSource();
        _tareaSimulacion = Task.Run(async () => await BucleSimulacionAsync(_cts.Token));

        return Task.CompletedTask;
    }

    public async Task DetenerSimulacionAsync()
    {
        if (_cts != null)
        {
            await _cts.CancelAsync();
        }

        if (_tareaSimulacion != null)
        {
            try
            {
                await _tareaSimulacion;
            }
            catch (TaskCanceledException)
            {
                // Silenciar cancelación esperada
            }
            finally
            {
                _tareaSimulacion = null;
                _cts?.Dispose();
                _cts = null;
            }
        }
    }

    private async Task BucleSimulacionAsync(CancellationToken tokenCancelacion)
    {
        float deltaTime = 1.0f; // Cada ciclo de simulación representa el paso de 1 segundo real

        while (!tokenCancelacion.IsCancellationRequested)
        {
            Console.WriteLine("\n=================== [BARRIDO DE ANTENA] ===================");

            // 1. ACTUALIZAR POSICIONES: Movemos las amenazas usando sus reglas concretas
            _motorFisico.ActualizarPosiciones(deltaTime);

            // 2. CAPTURAR LECTURAS: Obtenemos el par (Amenaza Real, Vector3 con Box-Muller)
            var lecturas = _motorFisico.GenerarLecturasConRuido();

            foreach (var lectura in lecturas)
            {
                var amenaza = lectura.Real;
                Vector3 ecoSucio = lectura.Sucio;

                // Le aplicamos el strip al GUID para que los logs sean un placer de depurar
                string idCorto = amenaza.Id.ToString()[..8].ToUpper();

                // Aseguramos que esta amenaza específica tenga su propio filtro de Kalman en el diccionario
                if (!_filtrosPorAmenaza.ContainsKey(amenaza.Id))
                {
                    _filtrosPorAmenaza[amenaza.Id] = new FiltroKalman3D();
                }

                // Calculamos la velocidad escalar actual del vector para la preclasificación
                float velocidadEstimada = amenaza.Velocidad.Length();

                // 3. PURIFICACIÓN (CAPA DE BACKEND): Filtro de Kalman auto-calibrado dinámicamente con RCS y velocidad
                Vector3 posicionLimpia = _filtrosPorAmenaza[amenaza.Id]
                    .Purificar(ecoSucio, amenaza.Rcs, velocidadEstimada);

                // 4. CLASIFICACIÓN CON IA: Evaluamos el perfil libre de ruido
                var (tipoPredicho, certeza) = _clasificadorIa.PredecirTipo(amenaza.Rcs, velocidadEstimada);

                // =========================================================================
                // LOGS DE DEPURACIÓN EN CONSOLA (Visualización del Pipeline)
                // =========================================================================
                Console.WriteLine($"\n🛸 [AMENAZA EN SEGUIMIENTO: #{idCorto}]");
                Console.WriteLine($"  ├─ Tipo Real   : {amenaza.TipoReal}");
                Console.WriteLine($"  ├─ Posición Real: X:{amenaza.Posicion.X:F1}, Y:{amenaza.Posicion.Y:F1}, Z:{amenaza.Posicion.Z:F1}");
                Console.WriteLine($"  ├─ Eco Sensor  : X:{ecoSucio.X:F1}, Y:{ecoSucio.Y:F1}, Z:{ecoSucio.Z:F1} (Ruido ~15m)");
                Console.WriteLine($"  ├─ Filtro Kalman: X:{posicionLimpia.X:F1}, Y:{posicionLimpia.Y:F1}, Z:{posicionLimpia.Z:F1} (Suave)");
                Console.WriteLine($"  └─ Veredicto IA : {tipoPredicho} ({certeza * 100:F2}% Certeza)");
            }
            await Task.Delay(1000, tokenCancelacion);
        }
    }
}
