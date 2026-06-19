using System;

namespace RadarSystem.Core.Interfaces;

public interface IClasificadorIa
{
    (string Tipo, float Certeza) PredecirTipo(float rcs, float velocidad);
    void CargarModelo(string rutaModelo, string algoritmo, string version);
    (string Algoritmo, string Version, string Ruta) ObtenerModeloActivo();
}
