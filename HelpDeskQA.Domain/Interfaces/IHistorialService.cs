using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;

namespace HelpDeskQA.Domain.Interfaces;

public interface IHistorialService
{
    HistorialIncidencia CrearCambioEstado(
        int incidenciaId,
        EstadoIncidencia estadoAnterior,
        EstadoIncidencia estadoNuevo,
        string? comentario,
        int? usuarioResponsableId);
}