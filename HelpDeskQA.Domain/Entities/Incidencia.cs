using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Domain.Entities;

public class Incidencia
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public CategoriaIncidencia Categoria { get; set; }

    public PrioridadIncidencia Prioridad { get; set; }

    public EstadoIncidencia Estado { get; set; } = EstadoIncidencia.Pendiente;

    public string Ambiente { get; set; } = string.Empty;

    public int UsuarioSolicitanteId { get; set; }

    public Usuario? UsuarioSolicitante { get; set; }

    public int? TecnicoAsignadoId { get; set; }

    public Usuario? TecnicoAsignado { get; set; }

    public string? SolucionAplicada { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public DateTime? FechaCierre { get; set; }

    public ICollection<HistorialIncidencia> Historial { get; set; } = new List<HistorialIncidencia>();
}