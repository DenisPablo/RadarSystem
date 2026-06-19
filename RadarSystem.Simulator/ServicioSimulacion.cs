using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using RadarSystem.Core.Entities;
using RadarSystem.Core.Interfaces;
using RadarSystem.ML;
using RadarSystem.Tracking;
using RadarSystem.Tracking.Algoritmos;
using RadarSystem.Tracking.Cu.Simulacion;

namespace RadarSystem.Simulator;

public class ServicioSimulacion(IServicioTransmisionTactica transmisor, IServiceScopeFactory scopeFactory) : IServicioSimulacion
{
    private CancellationTokenSource? _cts;
    private Task? _tareaSimulacion;

    private readonly MotorFisico _motorFisico = new();
    private readonly Dictionary<Guid, FiltroKalman3D> _filtrosPorAmenaza = new();
    private readonly Dictionary<Guid, Vector3> _origenesPorAmenaza = new();
    private readonly ClasificadorIa _clasificadorIa = new();
    private readonly IServicioTransmisionTactica _transmisor = transmisor;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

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
                if (!_filtrosPorAmenaza.TryGetValue(amenaza.Id, out var filtro))
                {
                    filtro = new FiltroKalman3D();
                    _filtrosPorAmenaza[amenaza.Id] = filtro;
                }

                // Calculamos la velocidad escalar actual del vector para la preclasificación
                float velocidadEstimada = amenaza.Velocidad.Length();

                // 3. PURIFICACIÓN (CAPA DE BACKEND): Filtro de Kalman auto-calibrado dinámicamente con RCS y velocidad
                Vector3 posicionLimpia = filtro.Purificar(ecoSucio, amenaza.Rcs, velocidadEstimada);

                // 4. CLASIFICACIÓN CON IA: Evaluamos el perfil libre de ruido
                var (tipoPredicho, certeza) = _clasificadorIa.PredecirTipo(amenaza.Rcs, velocidadEstimada);

                // =========================================================================
                // LOGS DE DEPURACIÓN EN CONSOLA (Visualización del Pipeline)
                // =========================================================================
                var tramaTactica = new TramaTactica(
                    amenaza.Id,
                    tipoPredicho,
                    certeza,
                    posicionLimpia.X,
                    posicionLimpia.Y,
                    posicionLimpia.Z,
                    velocidadEstimada * 3.6f,
                    DateTime.UtcNow
                );

                await _transmisor.TransmitirAmenazaAsync(tramaTactica, tokenCancelacion);

                if (!_origenesPorAmenaza.TryGetValue(amenaza.Id, out var posicionOrigen))
                {
                    posicionOrigen = posicionLimpia;
                    _origenesPorAmenaza[amenaza.Id] = posicionOrigen;
                }

                var tipoEnum = Enum.TryParse<Clasificacion>(tipoPredicho, out var parsedEnum) ? parsedEnum : Clasificacion.Otro;

                var incidenteTactico = new RegistroIncidente(
                    IdAmenaza: amenaza.Id,
                    TipoAmenaza: tipoEnum,
                    HoraDeteccion: DateTime.UtcNow,
                    PosicionOrigen: posicionOrigen,
                    UltimaPosicionConocida: posicionLimpia,
                    EstaNeutralizado: false
                );

                using (var scope = _scopeFactory.CreateScope())
                {
                    var repositorioIncidentes = scope.ServiceProvider.GetRequiredService<IRepositorioIncidentes>();
                    await repositorioIncidentes.RegistrarOActualizarIncidenteAsync(incidenteTactico);
                }
            }
            await Task.Delay(1000, tokenCancelacion);
        }
    }
}
