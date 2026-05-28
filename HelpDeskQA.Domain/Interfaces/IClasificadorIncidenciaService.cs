using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Domain.Interfaces;

public interface IClasificadorIncidenciaService
{
    CategoriaIncidencia ClasificarCategoria(string descripcion);

    PrioridadIncidencia CalcularPrioridad(string descripcion);
}