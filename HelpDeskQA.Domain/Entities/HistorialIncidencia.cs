using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Domain.Entities;

public class HistorialIncidencia
{
    public int Id { get; set; }

    public int IncidenciaId { get; set; }

    public Incidencia? Incidencia { get; set; }

    public EstadoIncidencia EstadoAnterior { get; set; }

    public EstadoIncidencia EstadoNuevo { get; set; }

    public string? Comentario { get; set; }

    public DateTime FechaCambio { get; set; } = DateTime.Now;

    public int? UsuarioResponsableId { get; set; }

    public Usuario? UsuarioResponsable { get; set; }
}