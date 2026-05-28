using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;

namespace HelpDeskQA.Application.Services;

public class HistorialService : IHistorialService
{
    public HistorialIncidencia CrearCambioEstado(
        int incidenciaId,
        EstadoIncidencia estadoAnterior,
        EstadoIncidencia estadoNuevo,
        string? comentario,
        int? usuarioResponsableId)
    {
        if (incidenciaId <= 0)
            throw new ArgumentException("El Id de la incidencia no es válido.");

        if (estadoAnterior == estadoNuevo)
            throw new InvalidOperationException("El estado anterior y el nuevo estado no pueden ser iguales.");

        return new HistorialIncidencia
        {
            IncidenciaId = incidenciaId,
            EstadoAnterior = estadoAnterior,
            EstadoNuevo = estadoNuevo,
            Comentario = comentario,
            UsuarioResponsableId = usuarioResponsableId,
            FechaCambio = DateTime.Now
        };
    }
}