using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;
using HelpDeskQA.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskQA.Web.Controllers;

public class HomeController : Controller
{
    private readonly IIncidenciaRepository _incidenciaRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IReporteService _reporteService;

    public HomeController(
        IIncidenciaRepository incidenciaRepository,
        IUsuarioRepository usuarioRepository,
        IReporteService reporteService)
    {
        _incidenciaRepository = incidenciaRepository;
        _usuarioRepository = usuarioRepository;
        _reporteService = reporteService;
    }

    public async Task<IActionResult> Index()
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

        if (usuarioId == null)
        {
            return RedirectToAction("Login", "Cuenta");
        }

        var incidencias = await _incidenciaRepository.ObtenerTodasAsync();
        var tecnicos = await _usuarioRepository.ObtenerPorRolAsync(RolUsuario.Tecnico);

        var modelo = new DashboardViewModel
        {
            TotalIncidencias = _reporteService.ContarTotal(incidencias),

            Pendientes = _reporteService.ContarPorEstado(incidencias, EstadoIncidencia.Pendiente),
            EnProceso = _reporteService.ContarPorEstado(incidencias, EstadoIncidencia.EnProceso),
            Resueltas = _reporteService.ContarPorEstado(incidencias, EstadoIncidencia.Resuelta),
            Canceladas = _reporteService.ContarPorEstado(incidencias, EstadoIncidencia.Cancelada),

            PrioridadBaja = _reporteService.ContarPorPrioridad(incidencias, PrioridadIncidencia.Baja),
            PrioridadMedia = _reporteService.ContarPorPrioridad(incidencias, PrioridadIncidencia.Media),
            PrioridadAlta = _reporteService.ContarPorPrioridad(incidencias, PrioridadIncidencia.Alta),
            PrioridadCritica = _reporteService.ContarPorPrioridad(incidencias, PrioridadIncidencia.Critica),

            IncidenciasRegistradas = incidencias
                .OrderByDescending(i => i.FechaCreacion)
                .Take(10)
                .ToList(),

            Tecnicos = tecnicos.Select(t => new TecnicoResumenViewModel
            {
                Id = t.Id,
                Nombre = t.Nombre,
                Correo = t.Correo,
                Activo = t.Activo,
                IncidenciasAsignadas = incidencias.Count(i => i.TecnicoAsignadoId == t.Id)
            }).ToList()
        };

        return View(modelo);
    }
}