using HelpDeskQA.Application.DTOs;
using HelpDeskQA.Application.Validators;
using HelpDeskQA.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

[TestClass]
public class IncidenciaValidatorTests
{
    private IncidenciaValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new IncidenciaValidator();
    }

    private CrearIncidenciaDto CrearDtoValido()
    {
        return new CrearIncidenciaDto
        {
            Titulo = "Internet / Red",
            Descripcion = "No hay internet en el laboratorio 2 y varios estudiantes no pueden continuar la práctica.",
            Ambiente = "Laboratorio 2",
            UsuarioSolicitanteId = 1
        };
    }

    [TestMethod]
    public void ValidarCreacion_CuandoDtoEsValido_NoLanzaExcepcion()
    {
        var dto = CrearDtoValido();

        _validator.ValidarCreacion(dto);

        Assert.IsTrue(true);
    }

    [TestMethod]
    public void ValidarCreacion_CuandoTituloEstaVacio_LanzaExcepcion()
    {
        var dto = CrearDtoValido();
        dto.Titulo = "";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCreacion(dto));
    }

    [TestMethod]
    public void ValidarCreacion_CuandoTituloEsBasura_LanzaExcepcion()
    {
        var dto = CrearDtoValido();
        dto.Titulo = "asdasd";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCreacion(dto));
    }

    [TestMethod]
    public void ValidarCreacion_CuandoDescripcionEstaVacia_LanzaExcepcion()
    {
        var dto = CrearDtoValido();
        dto.Descripcion = "";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCreacion(dto));
    }

    [TestMethod]
    public void ValidarCreacion_CuandoDescripcionEsMuyCorta_LanzaExcepcion()
    {
        var dto = CrearDtoValido();
        dto.Descripcion = "Falla";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCreacion(dto));
    }

    [TestMethod]
    public void ValidarCreacion_CuandoDescripcionEsBasura_LanzaExcepcion()
    {
        var dto = CrearDtoValido();
        dto.Descripcion = "asdasd asdasd asdasd asdasd";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCreacion(dto));
    }

    [TestMethod]
    public void ValidarCreacion_CuandoLaboratorioEstaVacio_LanzaExcepcion()
    {
        var dto = CrearDtoValido();
        dto.Ambiente = "";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCreacion(dto));
    }

    [TestMethod]
    public void ValidarCreacion_CuandoLaboratorioNoPermitido_LanzaExcepcion()
    {
        var dto = CrearDtoValido();
        dto.Ambiente = "Laboratorio 10";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCreacion(dto));
    }

    [TestMethod]
    public void ValidarCreacion_CuandoUsuarioSolicitanteNoValido_LanzaExcepcion()
    {
        var dto = CrearDtoValido();
        dto.UsuarioSolicitanteId = 0;

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCreacion(dto));
    }

    [TestMethod]
    public void ValidarSolucion_CuandoDtoEsValido_NoLanzaExcepcion()
    {
        var dto = new RegistrarSolucionDto
        {
            IncidenciaId = 1,
            UsuarioResponsableId = 2,
            SolucionAplicada = "Se reinició el router y se validó la conectividad del laboratorio."
        };

        _validator.ValidarSolucion(dto);

        Assert.IsTrue(true);
    }

    [TestMethod]
    public void ValidarSolucion_CuandoSolucionEstaVacia_LanzaExcepcion()
    {
        var dto = new RegistrarSolucionDto
        {
            IncidenciaId = 1,
            UsuarioResponsableId = 2,
            SolucionAplicada = ""
        };

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarSolucion(dto));
    }

    [TestMethod]
    public void ValidarSolucion_CuandoSolucionMuyCorta_LanzaExcepcion()
    {
        var dto = new RegistrarSolucionDto
        {
            IncidenciaId = 1,
            UsuarioResponsableId = 2,
            SolucionAplicada = "Ok"
        };

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarSolucion(dto));
    }

    [TestMethod]
    public void ValidarCambioEstado_CuandoDtoEsValido_NoLanzaExcepcion()
    {
        var dto = new ActualizarEstadoIncidenciaDto
        {
            IncidenciaId = 1,
            NuevoEstado = EstadoIncidencia.EnProceso,
            Comentario = "Se inició la revisión de la incidencia.",
            UsuarioResponsableId = 2
        };

        _validator.ValidarCambioEstado(dto);

        Assert.IsTrue(true);
    }

    [TestMethod]
    public void ValidarCambioEstado_CuandoIncidenciaIdNoValido_LanzaExcepcion()
    {
        var dto = new ActualizarEstadoIncidenciaDto
        {
            IncidenciaId = 0,
            NuevoEstado = EstadoIncidencia.EnProceso,
            Comentario = "Se inició la revisión.",
            UsuarioResponsableId = 2
        };

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCambioEstado(dto));
    }

    [TestMethod]
    public void ValidarCambioEstado_CuandoComentarioEsBasura_LanzaExcepcion()
    {
        var dto = new ActualizarEstadoIncidenciaDto
        {
            IncidenciaId = 1,
            NuevoEstado = EstadoIncidencia.EnProceso,
            Comentario = "asdasd asdasd asdasd",
            UsuarioResponsableId = 2
        };

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarCambioEstado(dto));
    }
}