using HelpDeskQA.Domain.Entities;

namespace HelpDeskQA.Web.ViewModels;

public class DashboardViewModel
{
    public int TotalIncidencias { get; set; }
    public int Pendientes { get; set; }
    public int EnProceso { get; set; }
    public int Resueltas { get; set; }
    public int Canceladas { get; set; }

    public int PrioridadBaja { get; set; }
    public int PrioridadMedia { get; set; }
    public int PrioridadAlta { get; set; }
    public int PrioridadCritica { get; set; }

    public List<TecnicoResumenViewModel> Tecnicos { get; set; } = new();

    public List<Incidencia> IncidenciasRegistradas { get; set; } = new();
}

public class TecnicoResumenViewModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int IncidenciasAsignadas { get; set; }
    public bool Activo { get; set; }
}