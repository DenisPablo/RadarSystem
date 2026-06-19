using System.Threading.Tasks;
using RadarSystem.Core.Entities;

namespace RadarSystem.Core.Interfaces;

public interface IEntrenadorModelo
{
    Task<ResultadosEntrenamiento> EntrenarAsync(string rutaCsv, string algoritmo);
}
