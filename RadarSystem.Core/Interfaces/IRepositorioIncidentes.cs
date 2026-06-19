using System.Threading.Tasks;
using RadarSystem.Core.Entities;

namespace RadarSystem.Core.Interfaces;

public interface IRepositorioIncidentes
{
    Task RegistrarOActualizarIncidenteAsync(RegistroIncidente incidente);
}
