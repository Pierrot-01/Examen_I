using HelpDeskQA.Application.DTOs;
using HelpDeskQA.Application.Services;
using HelpDeskQA.Application.Validators;
using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

[TestClass]
public class IncidenciaServiceTests
{
    private IncidenciaService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        var clasificador = new ClasificadorIncidenciaService();
        var validator = new IncidenciaValidator();
        var historialService = new FakeHistorialService();

        _service = new IncidenciaService(clasificador, validator, historialService);
    }

    [TestMethod]
    public void CrearIncidencia_CuandoDtoEsValido_CreaIncidenciaPendiente()
    {
        var dto = new CrearIncidenciaDto
        {
            Titulo = "Internet / Red",
            Descripcion = "No hay internet en el laboratorio 2 y varios estudiantes no pueden continuar la práctica.",
            Ambiente = "Laboratorio 2",
            UsuarioSolicitanteId = 1
        };

        var incidencia = _service.CrearIncidencia(dto);

        Assert.AreEqual("Internet / Red", incidencia.Titulo);
        Assert.AreEqual("Laboratorio 2", incidencia.Ambiente);
        Assert.AreEqual(EstadoIncidencia.Pendiente, incidencia.Estado);
        Assert.AreEqual(CategoriaIncidencia.Red, incidencia.Categoria);
        Assert.AreEqual(PrioridadIncidencia.Alta, incidencia.Prioridad);
        Assert.AreEqual(1, incidencia.UsuarioSolicitanteId);
    }

    [TestMethod]
    public void CrearIncidencia_CuandoDtoNoEsValido_LanzaExcepcion()
    {
        var dto = new CrearIncidenciaDto
        {
            Titulo = "asdasd",
            Descripcion = "asdasd asdasd asdasd asdasd",
            Ambiente = "Laboratorio 2",
            UsuarioSolicitanteId = 1
        };

        TestHelper.DebeLanzar<ArgumentException>(() => _service.CrearIncidencia(dto));
    }

    [TestMethod]
    public void RegistrarSolucion_CuandoDatosSonValidos_GuardaSolucion()
    {
        var incidencia = CrearIncidenciaBase();

        var dto = new RegistrarSolucionDto
        {
            IncidenciaId = incidencia.Id,
            UsuarioResponsableId = 2,
            SolucionAplicada = "Se reinició el router y se validó la conectividad."
        };

        _service.RegistrarSolucion(incidencia, dto);

        Assert.AreEqual("Se reinició el router y se validó la conectividad.", incidencia.SolucionAplicada);
    }

    [TestMethod]
    public void RegistrarSolucion_CuandoIncidenciaNoCoincide_LanzaExcepcion()
    {
        var incidencia = CrearIncidenciaBase();

        var dto = new RegistrarSolucionDto
        {
            IncidenciaId = 99,
            UsuarioResponsableId = 2,
            SolucionAplicada = "Se reinició el router y se validó la conectividad."
        };

        TestHelper.DebeLanzar<InvalidOperationException>(() => _service.RegistrarSolucion(incidencia, dto));
    }

    [TestMethod]
    public void CambiarEstado_CuandoEstadoEsValido_CambiaEstadoYGeneraHistorial()
    {
        var incidencia = CrearIncidenciaBase();

        var dto = new ActualizarEstadoIncidenciaDto
        {
            IncidenciaId = incidencia.Id,
            NuevoEstado = EstadoIncidencia.EnProceso,
            Comentario = "Se inició la revisión de la incidencia.",
            UsuarioResponsableId = 2
        };

        var historial = _service.CambiarEstado(incidencia, dto);

        Assert.AreEqual(EstadoIncidencia.EnProceso, incidencia.Estado);
        Assert.AreEqual(EstadoIncidencia.Pendiente, historial.EstadoAnterior);
        Assert.AreEqual(EstadoIncidencia.EnProceso, historial.EstadoNuevo);
    }

    [TestMethod]
    public void CambiarEstado_CuandoSeIntentaResolverSinSolucion_LanzaExcepcion()
    {
        var incidencia = CrearIncidenciaBase();

        var dto = new ActualizarEstadoIncidenciaDto
        {
            IncidenciaId = incidencia.Id,
            NuevoEstado = EstadoIncidencia.Resuelta,
            Comentario = "Se desea cerrar la incidencia.",
            UsuarioResponsableId = 2
        };

        TestHelper.DebeLanzar<InvalidOperationException>(() => _service.CambiarEstado(incidencia, dto));
    }

    [TestMethod]
    public void CambiarEstado_CuandoTieneSolucionYSeResuelve_RegistraFechaCierre()
    {
        var incidencia = CrearIncidenciaBase();
        incidencia.SolucionAplicada = "Se aplicó solución técnica al problema reportado.";

        var dto = new ActualizarEstadoIncidenciaDto
        {
            IncidenciaId = incidencia.Id,
            NuevoEstado = EstadoIncidencia.Resuelta,
            Comentario = "Incidencia resuelta correctamente.",
            UsuarioResponsableId = 2
        };

        var historial = _service.CambiarEstado(incidencia, dto);

        Assert.AreEqual(EstadoIncidencia.Resuelta, incidencia.Estado);
        Assert.IsTrue(incidencia.FechaCierre.HasValue);
        Assert.AreEqual(EstadoIncidencia.Resuelta, historial.EstadoNuevo);
    }

    [TestMethod]
    public void CerrarIncidencia_CuandoSolucionEsValida_CierraIncidencia()
    {
        var incidencia = CrearIncidenciaBase();

        var dto = new RegistrarSolucionDto
        {
            IncidenciaId = incidencia.Id,
            UsuarioResponsableId = 2,
            SolucionAplicada = "Se configuró correctamente el equipo afectado."
        };

        var historial = _service.CerrarIncidencia(incidencia, dto);

        Assert.AreEqual(EstadoIncidencia.Resuelta, incidencia.Estado);
        Assert.AreEqual("Se configuró correctamente el equipo afectado.", incidencia.SolucionAplicada);
        Assert.AreEqual(EstadoIncidencia.Resuelta, historial.EstadoNuevo);
        Assert.IsTrue(incidencia.FechaCierre.HasValue);
    }

    [TestMethod]
    public void CancelarIncidencia_CuandoDatosSonValidos_CambiaEstadoACancelada()
    {
        var incidencia = CrearIncidenciaBase();

        var historial = _service.CancelarIncidencia(
            incidencia,
            usuarioResponsableId: 2,
            comentario: "Incidencia cancelada por soporte.");

        Assert.AreEqual(EstadoIncidencia.Cancelada, incidencia.Estado);
        Assert.AreEqual(EstadoIncidencia.Cancelada, historial.EstadoNuevo);
    }

    private Incidencia CrearIncidenciaBase()
    {
        return new Incidencia
        {
            Id = 1,
            Titulo = "Internet / Red",
            Descripcion = "No hay internet en el laboratorio 2 y varios estudiantes no pueden continuar la práctica.",
            Ambiente = "Laboratorio 2",
            Categoria = CategoriaIncidencia.Red,
            Prioridad = PrioridadIncidencia.Alta,
            Estado = EstadoIncidencia.Pendiente,
            UsuarioSolicitanteId = 1,
            FechaCreacion = DateTime.Now
        };
    }

    private class FakeHistorialService : IHistorialService
    {
        public HistorialIncidencia CrearCambioEstado(
            int incidenciaId,
            EstadoIncidencia estadoAnterior,
            EstadoIncidencia estadoNuevo,
            string? comentario,
            int? usuarioResponsableId)
        {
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
}