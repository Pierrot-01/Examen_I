using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Application.DTOs;

public class ActualizarEstadoIncidenciaDto
{
    public int IncidenciaId { get; set; }

    public EstadoIncidencia NuevoEstado { get; set; }

    public string? Comentario { get; set; }

    public int? UsuarioResponsableId { get; set; }
}