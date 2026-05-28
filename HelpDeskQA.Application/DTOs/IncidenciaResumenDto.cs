using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Application.DTOs;

public class IncidenciaResumenDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public CategoriaIncidencia Categoria { get; set; }

    public PrioridadIncidencia Prioridad { get; set; }

    public EstadoIncidencia Estado { get; set; }

    public string Ambiente { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }
}