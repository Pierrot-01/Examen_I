using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public RolUsuario Rol { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<Incidencia> IncidenciasSolicitadas { get; set; } = new List<Incidencia>();

    public ICollection<Incidencia> IncidenciasAsignadas { get; set; } = new List<Incidencia>();

    public ICollection<HistorialIncidencia> HistorialesRegistrados { get; set; } = new List<HistorialIncidencia>();
}