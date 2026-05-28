using HelpDeskQA.Application.Services;
using HelpDeskQA.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

[TestClass]
public class HistorialServiceTests
{
    private HistorialService _historialService = null!;

    [TestInitialize]
    public void Setup()
    {
        _historialService = new HistorialService();
    }

    [TestMethod]
    public void CrearCambioEstado_CuandoDatosSonValidos_CreaHistorial()
    {
        var historial = _historialService.CrearCambioEstado(
            incidenciaId: 1,
            estadoAnterior: EstadoIncidencia.Pendiente,
            estadoNuevo: EstadoIncidencia.EnProceso,
            comentario: "Se inició la revisión de la incidencia.",
            usuarioResponsableId: 2);

        Assert.AreEqual(1, historial.IncidenciaId);
        Assert.AreEqual(EstadoIncidencia.Pendiente, historial.EstadoAnterior);
        Assert.AreEqual(EstadoIncidencia.EnProceso, historial.EstadoNuevo);
        Assert.AreEqual("Se inició la revisión de la incidencia.", historial.Comentario);
        Assert.AreEqual(2, historial.UsuarioResponsableId);
        Assert.IsTrue(historial.FechaCambio <= DateTime.Now);
    }

    [TestMethod]
    public void CrearCambioEstado_CuandoIncidenciaIdNoEsValido_LanzaArgumentException()
    {
        TestHelper.DebeLanzar<ArgumentException>(() =>
            _historialService.CrearCambioEstado(
                incidenciaId: 0,
                estadoAnterior: EstadoIncidencia.Pendiente,
                estadoNuevo: EstadoIncidencia.EnProceso,
                comentario: "Comentario válido.",
                usuarioResponsableId: 2));
    }

    [TestMethod]
    public void CrearCambioEstado_CuandoEstadosSonIguales_LanzaInvalidOperationException()
    {
        TestHelper.DebeLanzar<InvalidOperationException>(() =>
            _historialService.CrearCambioEstado(
                incidenciaId: 1,
                estadoAnterior: EstadoIncidencia.Pendiente,
                estadoNuevo: EstadoIncidencia.Pendiente,
                comentario: "Comentario válido.",
                usuarioResponsableId: 2));
    }

    [TestMethod]
    public void CrearCambioEstado_CuandoComentarioEsNull_CreaHistorial()
    {
        var historial = _historialService.CrearCambioEstado(
            incidenciaId: 1,
            estadoAnterior: EstadoIncidencia.Pendiente,
            estadoNuevo: EstadoIncidencia.Cancelada,
            comentario: null,
            usuarioResponsableId: 2);

        Assert.AreEqual(1, historial.IncidenciaId);
        Assert.AreEqual(EstadoIncidencia.Pendiente, historial.EstadoAnterior);
        Assert.AreEqual(EstadoIncidencia.Cancelada, historial.EstadoNuevo);
        Assert.IsNull(historial.Comentario);
        Assert.AreEqual(2, historial.UsuarioResponsableId);
    }

    [TestMethod]
    public void CrearCambioEstado_CuandoUsuarioResponsableEsNull_CreaHistorial()
    {
        var historial = _historialService.CrearCambioEstado(
            incidenciaId: 1,
            estadoAnterior: EstadoIncidencia.Pendiente,
            estadoNuevo: EstadoIncidencia.EnProceso,
            comentario: "Cambio realizado por el sistema.",
            usuarioResponsableId: null);

        Assert.AreEqual(1, historial.IncidenciaId);
        Assert.AreEqual(EstadoIncidencia.Pendiente, historial.EstadoAnterior);
        Assert.AreEqual(EstadoIncidencia.EnProceso, historial.EstadoNuevo);
        Assert.AreEqual("Cambio realizado por el sistema.", historial.Comentario);
        Assert.IsNull(historial.UsuarioResponsableId);
    }
}