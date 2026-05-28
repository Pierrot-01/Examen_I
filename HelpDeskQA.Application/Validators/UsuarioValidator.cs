using System.Text.RegularExpressions;
using HelpDeskQA.Domain.Entities;

namespace HelpDeskQA.Application.Validators;

public class UsuarioValidator
{
    public void ValidarUsuario(Usuario usuario)
    {
        if (usuario == null)
            throw new ArgumentNullException(nameof(usuario));

        if (string.IsNullOrWhiteSpace(usuario.Nombre))
            throw new ArgumentException("El nombre del usuario es obligatorio.");

        if (usuario.Nombre.Length > 100)
            throw new ArgumentException("El nombre no debe superar los 100 caracteres.");

        if (string.IsNullOrWhiteSpace(usuario.Correo))
            throw new ArgumentException("El correo del usuario es obligatorio.");

        if (usuario.Correo.Length > 150)
            throw new ArgumentException("El correo no debe superar los 150 caracteres.");

        if (!EsCorreoValido(usuario.Correo))
            throw new ArgumentException("El correo del usuario no tiene un formato válido.");
    }

    private bool EsCorreoValido(string correo)
    {
        string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(correo, patron);
    }
}