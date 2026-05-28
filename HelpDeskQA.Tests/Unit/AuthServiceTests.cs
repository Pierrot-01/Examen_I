using HelpDeskQA.Application.DTOs;
using HelpDeskQA.Application.Services;
using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

[TestClass]
public class AuthServiceTests
{
    private AuthService _authService = null!;

    [TestInitialize]
    public void Setup()
    {
        _authService = new AuthService();
    }

    [TestMethod]
    public void ValidarLogin_CuandoDatosSonValidos_NoLanzaExcepcion()
    {
        var dto = new LoginDto
        {
            Correo = "admin@unsch.edu.pe",
            Password = "Admin123"
        };

        _authService.ValidarLogin(dto);

        Assert.IsTrue(true);
    }

    [TestMethod]
    public void ValidarLogin_CuandoCorreoEstaVacio_LanzaExcepcion()
    {
        var dto = new LoginDto
        {
            Correo = "",
            Password = "Admin123"
        };

        TestHelper.DebeLanzar<ArgumentException>(() => _authService.ValidarLogin(dto));
    }

    [TestMethod]
    public void ValidarLogin_CuandoPasswordEstaVacio_LanzaExcepcion()
    {
        var dto = new LoginDto
        {
            Correo = "admin@unsch.edu.pe",
            Password = ""
        };

        TestHelper.DebeLanzar<ArgumentException>(() => _authService.ValidarLogin(dto));
    }

    [TestMethod]
    public void ValidarLogin_CuandoCorreoNoEsInstitucional_LanzaExcepcion()
    {
        var dto = new LoginDto
        {
            Correo = "admin@gmail.com",
            Password = "Admin123"
        };

        TestHelper.DebeLanzar<ArgumentException>(() => _authService.ValidarLogin(dto));
    }

    [TestMethod]
    public void GenerarHash_CuandoPasswordEsIgual_RetornaMismoHash()
    {
        var hash1 = _authService.GenerarHash("Admin123");
        var hash2 = _authService.GenerarHash("Admin123");

        Assert.AreEqual(hash1, hash2);
    }

    [TestMethod]
    public void VerificarPassword_CuandoPasswordEsCorrecta_RetornaTrue()
    {
        var hash = _authService.GenerarHash("Admin123");

        var resultado = _authService.VerificarPassword("Admin123", hash);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void VerificarPassword_CuandoPasswordEsIncorrecta_RetornaFalse()
    {
        var hash = _authService.GenerarHash("Admin123");

        var resultado = _authService.VerificarPassword("OtroPassword", hash);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void UsuarioActivo_CuandoUsuarioEstaActivo_RetornaTrue()
    {
        var usuario = new Usuario
        {
            Nombre = "Administrador",
            Correo = "admin@unsch.edu.pe",
            PasswordHash = "hash",
            Rol = RolUsuario.Administrador,
            Activo = true
        };

        var resultado = _authService.UsuarioActivo(usuario);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void UsuarioActivo_CuandoUsuarioEstaInactivo_RetornaFalse()
    {
        var usuario = new Usuario
        {
            Nombre = "Administrador",
            Correo = "admin@unsch.edu.pe",
            PasswordHash = "hash",
            Rol = RolUsuario.Administrador,
            Activo = false
        };

        var resultado = _authService.UsuarioActivo(usuario);

        Assert.IsFalse(resultado);
    }
}