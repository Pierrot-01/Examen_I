using HelpDeskQA.Application.DTOs;
using HelpDeskQA.Application.Services;
using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskQA.Web.Controllers;

public class IncidenciasController : Controller
{
    private readonly IIncidenciaRepository _incidenciaRepository;
    private readonly IHistorialRepository _historialRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IncidenciaService _incidenciaService;

    public IncidenciasController(
        IIncidenciaRepository incidenciaRepository,
        IHistorialRepository historialRepository,
        IUsuarioRepository usuarioRepository,
        IncidenciaService incidenciaService)
    {
        _incidenciaRepository = incidenciaRepository;
        _historialRepository = historialRepository;
        _usuarioRepository = usuarioRepository;
        _incidenciaService = incidenciaService;
    }

    private bool EstaLogueado()
    {
        return HttpContext.Session.GetInt32("UsuarioId") != null;
    }

    private bool EsSolicitante()
    {
        return HttpContext.Session.GetString("UsuarioRol") == "Solicitante";
    }

    private bool EsAdminOTecnico()
    {
        var rol = HttpContext.Session.GetString("UsuarioRol");
        return rol == "Administrador" || rol == "Tecnico";
    }

    private IActionResult RedirigirSiNoLogueado()
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        return null!;
    }

    public async Task<IActionResult> Index(
        string? buscar,
        EstadoIncidencia? estado,
        PrioridadIncidencia? prioridad,
        CategoriaIncidencia? categoria)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        if (EsSolicitante())
            return RedirectToAction(nameof(MisIncidencias));

        var incidencias = await _incidenciaRepository.ObtenerTodasAsync();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            incidencias = incidencias
                .Where(i =>
                    i.Titulo.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                    i.Descripcion.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                    i.Ambiente.Contains(buscar, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (estado.HasValue)
        {
            incidencias = incidencias
                .Where(i => i.Estado == estado.Value)
                .ToList();
        }

        if (prioridad.HasValue)
        {
            incidencias = incidencias
                .Where(i => i.Prioridad == prioridad.Value)
                .ToList();
        }

        if (categoria.HasValue)
        {
            incidencias = incidencias
                .Where(i => i.Categoria == categoria.Value)
                .ToList();
        }

        ViewBag.Buscar = buscar;
        ViewBag.Estado = estado;
        ViewBag.Prioridad = prioridad;
        ViewBag.Categoria = categoria;

        return View(incidencias);
    }

    public async Task<IActionResult> MisIncidencias()
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

        var incidencias = await _incidenciaRepository.ObtenerTodasAsync();

        var misIncidencias = incidencias
            .Where(i => i.UsuarioSolicitanteId == usuarioId!.Value)
            .OrderByDescending(i => i.FechaCreacion)
            .ToList();

        return View(misIncidencias);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(id);

        if (incidencia == null)
            return NotFound();

        if (EsSolicitante())
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (incidencia.UsuarioSolicitanteId != usuarioId)
                return RedirectToAction(nameof(MisIncidencias));
        }

        return View(incidencia);
    }

    public IActionResult Create()
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

        return View(new CrearIncidenciaDto
        {
            UsuarioSolicitanteId = usuarioId ?? 0
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CrearIncidenciaDto dto)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        try
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
                return RedirectToAction("Login", "Cuenta");

            dto.UsuarioSolicitanteId = usuarioId.Value;

            var usuario = await _usuarioRepository.ObtenerPorIdAsync(dto.UsuarioSolicitanteId);

            if (usuario == null)
            {
                ModelState.AddModelError("", "El usuario solicitante no existe.");
                return View(dto);
            }

            var incidencia = _incidenciaService.CrearIncidencia(dto);

            await _incidenciaRepository.AgregarAsync(incidencia);
            await _incidenciaRepository.GuardarCambiosAsync();

            TempData["Mensaje"] = "Incidencia registrada correctamente.";

            if (EsSolicitante())
                return RedirectToAction(nameof(MisIncidencias));

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    public async Task<IActionResult> Atender(int id)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        if (!EsAdminOTecnico())
            return RedirectToAction(nameof(MisIncidencias));

        var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(id);

        if (incidencia == null)
            return NotFound();

        if (incidencia.Estado == EstadoIncidencia.Cancelada)
        {
            TempData["Error"] = "No se puede atender una incidencia cancelada.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (incidencia.Estado == EstadoIncidencia.Resuelta)
        {
            TempData["Error"] = "No se puede atender una incidencia ya resuelta.";
            return RedirectToAction(nameof(Details), new { id });
        }

        ViewBag.Estados = Enum.GetValues(typeof(EstadoIncidencia));
        return View(incidencia);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int incidenciaId, EstadoIncidencia? nuevoEstado, string? comentario)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        if (!EsAdminOTecnico())
            return RedirectToAction(nameof(MisIncidencias));

        var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(incidenciaId);

        if (incidencia == null)
            return NotFound();

        if (nuevoEstado == null)
        {
            TempData["Error"] = "Debe seleccionar un nuevo estado.";
            return RedirectToAction(nameof(Atender), new { id = incidenciaId });
        }

        try
        {
            var usuarioResponsableId = HttpContext.Session.GetInt32("UsuarioId");

            if (nuevoEstado.Value == EstadoIncidencia.Resuelta &&
                string.IsNullOrWhiteSpace(incidencia.SolucionAplicada))
            {
                if (string.IsNullOrWhiteSpace(comentario))
                {
                    TempData["Error"] = "Para resolver una incidencia debe registrar una solución o escribirla en el comentario.";
                    return RedirectToAction(nameof(Atender), new { id = incidenciaId });
                }

                incidencia.SolucionAplicada = comentario.Trim();
            }

            var dto = new ActualizarEstadoIncidenciaDto
            {
                IncidenciaId = incidenciaId,
                NuevoEstado = nuevoEstado.Value,
                Comentario = comentario,
                UsuarioResponsableId = usuarioResponsableId
            };

            var historial = _incidenciaService.CambiarEstado(incidencia, dto);

            await _historialRepository.AgregarAsync(historial);
            await _incidenciaRepository.ActualizarAsync(incidencia);
            await _incidenciaRepository.GuardarCambiosAsync();

            TempData["Mensaje"] = "Estado actualizado correctamente.";
            return RedirectToAction(nameof(Details), new { id = incidenciaId });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Atender), new { id = incidenciaId });
        }
    }

    public async Task<IActionResult> RegistrarSolucion(int id)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        if (!EsAdminOTecnico())
            return RedirectToAction(nameof(MisIncidencias));

        var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(id);

        if (incidencia == null)
            return NotFound();

        if (incidencia.Estado == EstadoIncidencia.Cancelada)
        {
            TempData["Error"] = "No se puede registrar solución en una incidencia cancelada.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (incidencia.Estado == EstadoIncidencia.Resuelta)
        {
            TempData["Error"] = "No se puede modificar la solución de una incidencia ya resuelta.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var usuarioResponsableId = HttpContext.Session.GetInt32("UsuarioId");

        var dto = new RegistrarSolucionDto
        {
            IncidenciaId = id,
            UsuarioResponsableId = usuarioResponsableId
        };

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarSolucion(RegistrarSolucionDto dto)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        if (!EsAdminOTecnico())
            return RedirectToAction(nameof(MisIncidencias));

        var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(dto.IncidenciaId);

        if (incidencia == null)
            return NotFound();
        if (incidencia.Estado == EstadoIncidencia.Cancelada)
        {
            TempData["Error"] = "No se puede registrar solución en una incidencia cancelada.";
            return RedirectToAction(nameof(Details), new { id = dto.IncidenciaId });
        }

        if (incidencia.Estado == EstadoIncidencia.Resuelta)
        {
            TempData["Error"] = "No se puede modificar la solución de una incidencia ya resuelta.";
            return RedirectToAction(nameof(Details), new { id = dto.IncidenciaId });
        }

        try
        {
            dto.UsuarioResponsableId = HttpContext.Session.GetInt32("UsuarioId");

            _incidenciaService.RegistrarSolucion(incidencia, dto);

            await _incidenciaRepository.ActualizarAsync(incidencia);
            await _incidenciaRepository.GuardarCambiosAsync();

            TempData["Mensaje"] = "Solución registrada correctamente.";
            return RedirectToAction(nameof(Details), new { id = dto.IncidenciaId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cerrar(int id)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        if (!EsAdminOTecnico())
            return RedirectToAction(nameof(MisIncidencias));

        var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(id);

        if (incidencia == null)
            return NotFound();

        try
        {
            var usuarioResponsableId = HttpContext.Session.GetInt32("UsuarioId");

            var dto = new ActualizarEstadoIncidenciaDto
            {
                IncidenciaId = id,
                NuevoEstado = EstadoIncidencia.Resuelta,
                Comentario = "Incidencia cerrada.",
                UsuarioResponsableId = usuarioResponsableId
            };

            var historial = _incidenciaService.CambiarEstado(incidencia, dto);

            await _historialRepository.AgregarAsync(historial);
            await _incidenciaRepository.ActualizarAsync(incidencia);
            await _incidenciaRepository.GuardarCambiosAsync();

            TempData["Mensaje"] = "Incidencia cerrada correctamente.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        if (!EstaLogueado())
            return RedirectToAction("Login", "Cuenta");

        var incidencia = await _incidenciaRepository.ObtenerPorIdAsync(id);

        if (incidencia == null)
            return NotFound();

        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        var usuarioRol = HttpContext.Session.GetString("UsuarioRol");

        if (usuarioId == null)
            return RedirectToAction("Login", "Cuenta");

        bool esDueño = incidencia.UsuarioSolicitanteId == usuarioId.Value;
        bool esAdminOTecnico = usuarioRol == "Administrador" || usuarioRol == "Tecnico";

        if (!esAdminOTecnico && !esDueño)
        {
            return RedirectToAction(nameof(MisIncidencias));
        }

        if (incidencia.Estado == EstadoIncidencia.Resuelta)
        {
            TempData["Error"] = "No se puede cancelar una incidencia que ya fue resuelta.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (incidencia.Estado == EstadoIncidencia.Cancelada)
        {
            TempData["Error"] = "La incidencia ya se encuentra cancelada.";
            return RedirectToAction(nameof(Details), new { id });
        }

        string comentario = esAdminOTecnico
            ? "Incidencia cancelada por soporte."
            : "Incidencia cancelada por el usuario solicitante.";

        var historial = _incidenciaService.CancelarIncidencia(
            incidencia,
            usuarioId.Value,
            comentario);

        await _historialRepository.AgregarAsync(historial);
        await _incidenciaRepository.ActualizarAsync(incidencia);
        await _incidenciaRepository.GuardarCambiosAsync();

        TempData["Mensaje"] = "Incidencia cancelada correctamente.";

        if (usuarioRol == "Solicitante")
            return RedirectToAction(nameof(MisIncidencias));

        return RedirectToAction(nameof(Details), new { id });
    }
}