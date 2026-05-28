using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskQA.Web.Controllers;

public class ReportesController : Controller
{
    private readonly IIncidenciaRepository _incidenciaRepository;
    private readonly IReporteService _reporteService;

    public ReportesController(
        IIncidenciaRepository incidenciaRepository,
        IReporteService reporteService)
    {
        _incidenciaRepository = incidenciaRepository;
        _reporteService = reporteService;
    }

    public async Task<IActionResult> Index()
    {
        var incidencias = await _incidenciaRepository.ObtenerTodasAsync();

        ViewBag.Total = _reporteService.ContarTotal(incidencias);

        ViewBag.Pendientes = _reporteService.ContarPorEstado(incidencias, EstadoIncidencia.Pendiente);
        ViewBag.EnProceso = _reporteService.ContarPorEstado(incidencias, EstadoIncidencia.EnProceso);
        ViewBag.Resueltas = _reporteService.ContarPorEstado(incidencias, EstadoIncidencia.Resuelta);
        ViewBag.Canceladas = _reporteService.ContarPorEstado(incidencias, EstadoIncidencia.Cancelada);

        ViewBag.Baja = _reporteService.ContarPorPrioridad(incidencias, PrioridadIncidencia.Baja);
        ViewBag.Media = _reporteService.ContarPorPrioridad(incidencias, PrioridadIncidencia.Media);
        ViewBag.Alta = _reporteService.ContarPorPrioridad(incidencias, PrioridadIncidencia.Alta);
        ViewBag.Critica = _reporteService.ContarPorPrioridad(incidencias, PrioridadIncidencia.Critica);

        ViewBag.Red = _reporteService.ContarPorCategoria(incidencias, CategoriaIncidencia.Red);
        ViewBag.Hardware = _reporteService.ContarPorCategoria(incidencias, CategoriaIncidencia.Hardware);
        ViewBag.Software = _reporteService.ContarPorCategoria(incidencias, CategoriaIncidencia.Software);
        ViewBag.Servidor = _reporteService.ContarPorCategoria(incidencias, CategoriaIncidencia.Servidor);
        ViewBag.Impresora = _reporteService.ContarPorCategoria(incidencias, CategoriaIncidencia.Impresora);
        ViewBag.SistemaAcademico = _reporteService.ContarPorCategoria(incidencias, CategoriaIncidencia.SistemaAcademico);
        ViewBag.Seguridad = _reporteService.ContarPorCategoria(incidencias, CategoriaIncidencia.Seguridad);
        ViewBag.Otro = _reporteService.ContarPorCategoria(incidencias, CategoriaIncidencia.Otro);

        return View();
    }
}