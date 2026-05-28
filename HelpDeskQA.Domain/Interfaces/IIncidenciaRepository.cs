using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Domain.Interfaces;

public interface IIncidenciaRepository
{
    Task<List<Incidencia>> ObtenerTodasAsync();

    Task<Incidencia?> ObtenerPorIdAsync(int id);

    Task<List<Incidencia>> ObtenerPorEstadoAsync(EstadoIncidencia estado);

    Task AgregarAsync(Incidencia incidencia);

    Task ActualizarAsync(Incidencia incidencia);

    Task GuardarCambiosAsync();
}