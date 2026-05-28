namespace HelpDeskQA.Application.DTOs;

public class CrearIncidenciaDto
{
    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Ambiente { get; set; } = string.Empty;

    public int UsuarioSolicitanteId { get; set; }
}