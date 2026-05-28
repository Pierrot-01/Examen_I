using System.Security.Cryptography;
using System.Text;
using HelpDeskQA.Application.DTOs;
using HelpDeskQA.Domain.Entities;

namespace HelpDeskQA.Application.Services;

public class AuthService
{
    public void ValidarLogin(LoginDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.Correo))
            throw new ArgumentException("El correo es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("La contraseña es obligatoria.");

        if (!dto.Correo.Trim().EndsWith("@unsch.edu.pe", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Debe ingresar con un correo institucional UNSCH.");
    }

    public bool VerificarPassword(string passwordIngresado, string passwordHashGuardado)
    {
        var hashIngresado = GenerarHash(passwordIngresado.Trim());
        return hashIngresado == passwordHashGuardado;
    }

    public string GenerarHash(string password)
    {
        using var sha256 = SHA256.Create();

        var bytes = Encoding.UTF8.GetBytes(password.Trim());
        var hash = sha256.ComputeHash(bytes);

        return Convert.ToBase64String(hash);
    }

    public bool UsuarioActivo(Usuario usuario)
    {
        return usuario.Activo;
    }
}