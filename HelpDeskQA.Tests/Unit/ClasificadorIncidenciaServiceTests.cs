using HelpDeskQA.Application.Services;
using HelpDeskQA.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

[TestClass]
public class ClasificadorIncidenciaServiceTests
{
    private ClasificadorIncidenciaService _clasificador = null!;

    [TestInitialize]
    public void Setup()
    {
        _clasificador = new ClasificadorIncidenciaService();
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoEsRed_RetornaCategoriaRed()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Internet / Red No hay internet en el laboratorio 2 y los estudiantes no pueden trabajar.");

        Assert.AreEqual(CategoriaIncidencia.Red, resultado.Categoria);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoEsHardware_RetornaCategoriaHardware()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Computadora / Hardware La computadora no enciende y no responde al botón de encendido.");

        Assert.AreEqual(CategoriaIncidencia.Hardware, resultado.Categoria);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoEsSoftware_RetornaCategoriaSoftware()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Software El programa del laboratorio se cierra inesperadamente al iniciar.");

        Assert.AreEqual(CategoriaIncidencia.Software, resultado.Categoria);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoEsServidor_RetornaCategoriaServidor()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Servidor El servidor del sistema no responde y los servicios están caídos.");

        Assert.AreEqual(CategoriaIncidencia.Servidor, resultado.Categoria);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoEsImpresora_RetornaCategoriaImpresora()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Impresora La impresora del laboratorio no imprime documentos.");

        Assert.AreEqual(CategoriaIncidencia.Impresora, resultado.Categoria);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoEsSistemaAcademico_RetornaCategoriaSistemaAcademico()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Sistema académico No se puede ingresar al sistema académico para registrar asistencia.");

        Assert.AreEqual(CategoriaIncidencia.SistemaAcademico, resultado.Categoria);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoEsSeguridad_RetornaCategoriaSeguridad()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Seguridad Se detectó phishing y acceso no autorizado a una cuenta institucional.");

        Assert.AreEqual(CategoriaIncidencia.Seguridad, resultado.Categoria);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoNoCoincide_RetornaCategoriaOtro()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Problema general no identificado en el laboratorio.");

        Assert.AreEqual(CategoriaIncidencia.Otro, resultado.Categoria);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoIndicaCritico_RetornaPrioridadCritica()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Servidor caído y nadie puede ingresar al sistema académico.");

        Assert.AreEqual(PrioridadIncidencia.Critica, resultado.Prioridad);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoIndicaAlta_RetornaPrioridadAlta()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "No hay internet en todo el laboratorio y varios estudiantes no pueden continuar la práctica.");

        Assert.AreEqual(PrioridadIncidencia.Alta, resultado.Prioridad);
    }

    [TestMethod]
    public void AnalizarIncidencia_CuandoTextoNormal_RetornaPrioridadMedia()
    {
        var resultado = _clasificador.AnalizarIncidencia(
            "Una computadora presenta lentitud al abrir programas de laboratorio.");

        Assert.AreEqual(PrioridadIncidencia.Media, resultado.Prioridad);
    }
}