using HelpDeskQA.Domain.Entities;

namespace HelpDeskQA.Domain.Interfaces;

public interface IHistorialRepository
{
    Task<List<HistorialIncidencia>> ObtenerPorIncidenciaAsync(int incidenciaId);

    Task AgregarAsync(HistorialIncidencia historial);

    Task GuardarCambiosAsync();
}