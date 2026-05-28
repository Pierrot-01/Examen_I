using HelpDeskQA.Application.DTOs;
using HelpDeskQA.Application.Validators;
using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;

namespace HelpDeskQA.Application.Services;

public class IncidenciaService
{
    private readonly ClasificadorIncidenciaService _clasificador;
    private readonly IncidenciaValidator _validator;
    private readonly IHistorialService _historialService;

    public IncidenciaService(
        ClasificadorIncidenciaService clasificador,
        IncidenciaValidator validator,
        IHistorialService historialService)
    {
        _clasificador = clasificador;
        _validator = validator;
        _historialService = historialService;
    }

    public Incidencia CrearIncidencia(CrearIncidenciaDto dto)
    {
        _validator.ValidarCreacion(dto);

        var textoParaClasificar = $"{dto.Titulo} {dto.Descripcion}";

        var resultado = _clasificador.AnalizarIncidencia(textoParaClasificar);

        var incidencia = new Incidencia
        {
            Titulo = dto.Titulo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            Ambiente = dto.Ambiente.Trim(),
            UsuarioSolicitanteId = dto.UsuarioSolicitanteId,
            Categoria = resultado.Categoria,
            Prioridad = resultado.Prioridad,
            Estado = EstadoIncidencia.Pendiente,
            FechaCreacion = DateTime.Now
        };

        return incidencia;
    }

    public void RegistrarSolucion(Incidencia incidencia, RegistrarSolucionDto dto)
    {
        if (incidencia == null)
            throw new ArgumentNullException(nameof(incidencia));

        _validator.ValidarSolucion(dto);

        if (incidencia.Id != dto.IncidenciaId)
            throw new InvalidOperationException("La incidencia no coincide con el registro de solución.");

        incidencia.SolucionAplicada = dto.SolucionAplicada.Trim();
    }

    public HistorialIncidencia CambiarEstado(
        Incidencia incidencia,
        ActualizarEstadoIncidenciaDto dto)
    {
        if (incidencia == null)
            throw new ArgumentNullException(nameof(incidencia));

        _validator.ValidarCambioEstado(dto);

        if (incidencia.Id != dto.IncidenciaId)
            throw new InvalidOperationException("La incidencia no coincide con el cambio de estado.");

        if (dto.NuevoEstado == EstadoIncidencia.Resuelta &&
            string.IsNullOrWhiteSpace(incidencia.SolucionAplicada))
        {
            throw new InvalidOperationException("No se puede resolver una incidencia sin registrar la solución aplicada.");
        }

        var estadoAnterior = incidencia.Estado;

        incidencia.Estado = dto.NuevoEstado;

        if (dto.NuevoEstado == EstadoIncidencia.Resuelta)
        {
            incidencia.FechaCierre = DateTime.Now;
        }

        var historial = _historialService.CrearCambioEstado(
            incidencia.Id,
            estadoAnterior,
            dto.NuevoEstado,
            dto.Comentario,
            dto.UsuarioResponsableId);

        return historial;
    }

    public HistorialIncidencia CerrarIncidencia(
        Incidencia incidencia,
        RegistrarSolucionDto dto)
    {
        RegistrarSolucion(incidencia, dto);

        var cambioEstadoDto = new ActualizarEstadoIncidenciaDto
        {
            IncidenciaId = incidencia.Id,
            NuevoEstado = EstadoIncidencia.Resuelta,
            Comentario = "Incidencia cerrada con solución registrada.",
            UsuarioResponsableId = dto.UsuarioResponsableId
        };

        return CambiarEstado(incidencia, cambioEstadoDto);
    }

    public HistorialIncidencia CancelarIncidencia(
        Incidencia incidencia,
        int? usuarioResponsableId,
        string? comentario)
    {
        if (incidencia == null)
            throw new ArgumentNullException(nameof(incidencia));

        var dto = new ActualizarEstadoIncidenciaDto
        {
            IncidenciaId = incidencia.Id,
            NuevoEstado = EstadoIncidencia.Cancelada,
            Comentario = comentario ?? "Incidencia cancelada.",
            UsuarioResponsableId = usuarioResponsableId
        };

        return CambiarEstado(incidencia, dto);
    }
}