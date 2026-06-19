using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RadarSystem.Core.Entities;

namespace RadarSystem.Core.Interfaces;

public interface IRepositorioIncidentes
{
    Task RegistrarOActualizarIncidenteAsync(RegistroIncidente incidente);
    Task<IEnumerable<RegistroIncidente>> ObtenerTodosAsync();
    Task<RegistroIncidente?> ObtenerPorIdAmenazaAsync(Guid idAmenaza);
    Task ActualizarFeedbackAsync(Guid idAmenaza, bool? confirmado, Clasificacion? tipoRealOperador);
}
