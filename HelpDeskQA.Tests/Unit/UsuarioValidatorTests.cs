using HelpDeskQA.Application.Validators;
using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelpDeskQA.Tests.Unit;

[TestClass]
public class UsuarioValidatorTests
{
    private UsuarioValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new UsuarioValidator();
    }

    private Usuario CrearUsuarioValido()
    {
        return new Usuario
        {
            Id = 1,
            Nombre = "Estudiante Solicitante",
            Correo = "estudiante@unsch.edu.pe",
            PasswordHash = "hash-password",
            Rol = RolUsuario.Solicitante,
            Activo = true
        };
    }

    [TestMethod]
    public void ValidarUsuario_CuandoUsuarioEsValido_NoLanzaExcepcion()
    {
        var usuario = CrearUsuarioValido();

        _validator.ValidarUsuario(usuario);

        Assert.IsTrue(true);
    }

    [TestMethod]
    public void ValidarUsuario_CuandoUsuarioEsNull_LanzaArgumentNullException()
    {
        Usuario usuario = null!;

        TestHelper.DebeLanzar<ArgumentNullException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoNombreEstaVacio_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Nombre = "";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoNombreSoloTieneEspacios_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Nombre = "   ";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoNombreSupera100Caracteres_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Nombre = new string('A', 101);

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoCorreoEstaVacio_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Correo = "";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoCorreoSoloTieneEspacios_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Correo = "   ";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoCorreoSupera150Caracteres_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();

        usuario.Correo = new string('a', 146) + "@u.pe";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoCorreoNoTieneFormatoValido_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Correo = "correo-invalido";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoCorreoNoTieneArroba_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Correo = "estudiante.unsch.edu.pe";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoCorreoNoTieneDominio_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Correo = "estudiante@";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }

    [TestMethod]
    public void ValidarUsuario_CuandoCorreoNoTienePunto_LanzaArgumentException()
    {
        var usuario = CrearUsuarioValido();
        usuario.Correo = "estudiante@unsch";

        TestHelper.DebeLanzar<ArgumentException>(() => _validator.ValidarUsuario(usuario));
    }
}