using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Domain.Interfaces;

public interface IReporteService
{
    int ContarTotal(IEnumerable<Incidencia> incidencias);

    int ContarPorEstado(IEnumerable<Incidencia> incidencias, EstadoIncidencia estado);

    int ContarPorPrioridad(IEnumerable<Incidencia> incidencias, PrioridadIncidencia prioridad);

    int ContarPorCategoria(IEnumerable<Incidencia> incidencias, CategoriaIncidencia categoria);
}