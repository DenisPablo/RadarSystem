using System.Numerics;

namespace RadarSystem.Tracking.Algoritmos;

public class FiltroKalman3D
{
    private Vector3 _posicionEstimada;
    private bool _isInicializado = false;

    /// <summary>
    /// Recibe el eco ruidoso y el RCS (tamaño) del objeto para calibrar el filtro 
    /// dinámicamente y devolver la coordenada purificada.
    /// </summary>
    public Vector3 Purificar(Vector3 lecturaSucia, float rcs, float velocidadEstimada)
    {
        if (!_isInicializado)
        {
            _posicionEstimada = lecturaSucia;
            _isInicializado = true;
            return _posicionEstimada;
        }

        // =========================================================================
        // CALIBRACIÓN DINÁMICA DEL FILTRO (Preclasificación por Reglas de Física)
        // =========================================================================
        float alfaDinamico = CalibrarAlfa(rcs, velocidadEstimada);

        // =========================================================================
        // ECUACIÓN DE ACTUALIZACIÓN DE ESTADO (Usando la ganancia calibrada)
        // =========================================================================
        _posicionEstimada = _posicionEstimada + alfaDinamico * (lecturaSucia - _posicionEstimada);

        return _posicionEstimada;
    }

    /// <summary>
    /// Setea la balanza matemática (Alfa) según el perfil físico estimado del objeto.
    /// </summary>
    private static float CalibrarAlfa(float rcs, float velocidad)
    {
        // CASO 1: Objeto con firma electromagnética diminuta pero velocidad extrema -> Perfil de Misil
        // Necesitamos un filtro "pesado" (Alfa bajo) que ignore el ruido de Box-Muller y confíe en la inercia lineal.
        if (rcs < 0.2f && velocidad > 100f)
        {
            return 0.20f;
        }

        // CASO 2: Objeto chico/mediano y lento -> Perfil de Dron Táctico
        // El dron puede clavar los frenos o girar en 90° en un segundo. 
        // Necesitamos un filtro "nervioso" (Alfa alto) que reaccione rápido al rastro de la antena, sacrificando suavidad.
        if (rcs < 0.6f && velocidad < 40f)
        {
            return 0.75f;
        }

        // CASO 3: Perfil por defecto (Cazas, aviones comerciales o amenazas no identificadas)
        // Un equilibrio intermedio estándar de la industria.
        return 0.45f;
    }

    public void Resetear()
    {
        _isInicializado = false;
        _posicionEstimada = Vector3.Zero;
    }
}