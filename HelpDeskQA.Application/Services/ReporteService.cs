using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;

namespace HelpDeskQA.Application.Services;

public class ReporteService : IReporteService
{
    public int ContarTotal(IEnumerable<Incidencia> incidencias)
    {
        return incidencias.Count();
    }

    public int ContarPorEstado(IEnumerable<Incidencia> incidencias, EstadoIncidencia estado)
    {
        return incidencias.Count(i => i.Estado == estado);
    }

    public int ContarPorPrioridad(IEnumerable<Incidencia> incidencias, PrioridadIncidencia prioridad)
    {
        return incidencias.Count(i => i.Prioridad == prioridad);
    }

    public int ContarPorCategoria(IEnumerable<Incidencia> incidencias, CategoriaIncidencia categoria)
    {
        return incidencias.Count(i => i.Categoria == categoria);
    }
}