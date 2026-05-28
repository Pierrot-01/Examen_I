using HelpDeskQA.Application.DTOs;
using HelpDeskQA.Application.Services;
using HelpDeskQA.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskQA.Web.Controllers;

public class CuentaController : Controller
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly AuthService _authService;

    public CuentaController(
        IUsuarioRepository usuarioRepository,
        AuthService authService)
    {
        _usuarioRepository = usuarioRepository;
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetInt32("UsuarioId") != null)
        {
            return RedirectToAction("Index", "Home");
        }

        Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";

        return View(new LoginDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            _authService.ValidarLogin(dto);

            var usuarios = await _usuarioRepository.ObtenerTodosAsync();

            var usuario = usuarios.FirstOrDefault(u =>
                u.Correo.Equals(dto.Correo.Trim(), StringComparison.OrdinalIgnoreCase));

            if (usuario == null)
            {
                ModelState.AddModelError("", "El correo o la contraseña no son correctos.");
                return View(dto);
            }

            if (!_authService.UsuarioActivo(usuario))
            {
                ModelState.AddModelError("", "El usuario se encuentra inactivo.");
                return View(dto);
            }

            bool passwordValido = _authService.VerificarPassword(dto.Password, usuario.PasswordHash);

            if (!passwordValido)
            {
                ModelState.AddModelError("", "El correo o la contraseña no son correctos.");
                return View(dto);
            }

            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre);
            HttpContext.Session.SetString("UsuarioCorreo", usuario.Correo);
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol.ToString());

            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Cuenta");
    }
}