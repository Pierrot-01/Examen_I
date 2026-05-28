using HelpDeskQA.Application.Services;
using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

[TestClass]
public class ReporteServiceTests
{
    private ReporteService _reporteService = null!;
    private List<Incidencia> _incidencias = null!;

    [TestInitialize]
    public void Setup()
    {
        _reporteService = new ReporteService();

        _incidencias = new List<Incidencia>
        {
            new Incidencia
            {
                Id = 1,
                Titulo = "Internet / Red",
                Descripcion = "No hay internet en el laboratorio.",
                Ambiente = "Laboratorio 1",
                Categoria = CategoriaIncidencia.Red,
                Prioridad = PrioridadIncidencia.Alta,
                Estado = EstadoIncidencia.Pendiente,
                UsuarioSolicitanteId = 1,
                FechaCreacion = DateTime.Now
            },
            new Incidencia
            {
                Id = 2,
                Titulo = "Software",
                Descripcion = "El programa del laboratorio se cierra inesperadamente.",
                Ambiente = "Laboratorio 2",
                Categoria = CategoriaIncidencia.Software,
                Prioridad = PrioridadIncidencia.Media,
                Estado = EstadoIncidencia.EnProceso,
                UsuarioSolicitanteId = 1,
                FechaCreacion = DateTime.Now
            },
            new Incidencia
            {
                Id = 3,
                Titulo = "Seguridad",
                Descripcion = "Se detectó phishing y acceso no autorizado.",
                Ambiente = "Laboratorio 3",
                Categoria = CategoriaIncidencia.Seguridad,
                Prioridad = PrioridadIncidencia.Critica,
                Estado = EstadoIncidencia.Resuelta,
                UsuarioSolicitanteId = 2,
                FechaCreacion = DateTime.Now
            },
            new Incidencia
            {
                Id = 4,
                Titulo = "Hardware",
                Descripcion = "La computadora no enciende.",
                Ambiente = "Laboratorio 4",
                Categoria = CategoriaIncidencia.Hardware,
                Prioridad = PrioridadIncidencia.Baja,
                Estado = EstadoIncidencia.Cancelada,
                UsuarioSolicitanteId = 2,
                FechaCreacion = DateTime.Now
            },
            new Incidencia
            {
                Id = 5,
                Titulo = "Internet / Red",
                Descripcion = "La red está lenta en el laboratorio.",
                Ambiente = "Laboratorio 5",
                Categoria = CategoriaIncidencia.Red,
                Prioridad = PrioridadIncidencia.Media,
                Estado = EstadoIncidencia.Pendiente,
                UsuarioSolicitanteId = 3,
                FechaCreacion = DateTime.Now
            }
        };
    }

    [TestMethod]
    public void ContarTotal_RetornaCantidadTotal()
    {
        var resultado = _reporteService.ContarTotal(_incidencias);

        Assert.AreEqual(5, resultado);
    }

    [TestMethod]
    public void ContarPorEstado_CuandoEstadoPendiente_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorEstado(_incidencias, EstadoIncidencia.Pendiente);

        Assert.AreEqual(2, resultado);
    }

    [TestMethod]
    public void ContarPorEstado_CuandoEstadoEnProceso_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorEstado(_incidencias, EstadoIncidencia.EnProceso);

        Assert.AreEqual(1, resultado);
    }

    [TestMethod]
    public void ContarPorEstado_CuandoEstadoResuelta_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorEstado(_incidencias, EstadoIncidencia.Resuelta);

        Assert.AreEqual(1, resultado);
    }

    [TestMethod]
    public void ContarPorEstado_CuandoEstadoCancelada_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorEstado(_incidencias, EstadoIncidencia.Cancelada);

        Assert.AreEqual(1, resultado);
    }

    [TestMethod]
    public void ContarPorPrioridad_CuandoPrioridadAlta_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorPrioridad(_incidencias, PrioridadIncidencia.Alta);

        Assert.AreEqual(1, resultado);
    }

    [TestMethod]
    public void ContarPorPrioridad_CuandoPrioridadMedia_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorPrioridad(_incidencias, PrioridadIncidencia.Media);

        Assert.AreEqual(2, resultado);
    }

    [TestMethod]
    public void ContarPorPrioridad_CuandoPrioridadCritica_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorPrioridad(_incidencias, PrioridadIncidencia.Critica);

        Assert.AreEqual(1, resultado);
    }

    [TestMethod]
    public void ContarPorCategoria_CuandoCategoriaRed_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorCategoria(_incidencias, CategoriaIncidencia.Red);

        Assert.AreEqual(2, resultado);
    }

    [TestMethod]
    public void ContarPorCategoria_CuandoCategoriaSoftware_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorCategoria(_incidencias, CategoriaIncidencia.Software);

        Assert.AreEqual(1, resultado);
    }

    [TestMethod]
    public void ContarPorCategoria_CuandoCategoriaSeguridad_RetornaCantidadCorrecta()
    {
        var resultado = _reporteService.ContarPorCategoria(_incidencias, CategoriaIncidencia.Seguridad);

        Assert.AreEqual(1, resultado);
    }
}