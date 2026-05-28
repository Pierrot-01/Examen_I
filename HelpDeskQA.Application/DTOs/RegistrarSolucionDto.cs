namespace HelpDeskQA.Application.DTOs;

public class RegistrarSolucionDto
{
    public int IncidenciaId { get; set; }

    public string SolucionAplicada { get; set; } = string.Empty;

    public int? UsuarioResponsableId { get; set; }
}