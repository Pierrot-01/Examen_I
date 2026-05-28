using System.Security.Cryptography;
using System.Text;
using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskQA.Infrastructure.Seed;

public static class SeedData
{
    public static async Task InicializarAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        await CrearOActualizarUsuarioAsync(
            context,
            "Estudiante Solicitante",
            "estudiante@unsch.edu.pe",
            "Usuario123",
            RolUsuario.Solicitante);

        await CrearOActualizarUsuarioAsync(
            context,
            "Técnico de Soporte",
            "tecnico@unsch.edu.pe",
            "Tecnico123",
            RolUsuario.Tecnico);

        await CrearOActualizarUsuarioAsync(
            context,
            "Administrador HelpDeskQA",
            "admin@unsch.edu.pe",
            "Admin123",
            RolUsuario.Administrador);

        await context.SaveChangesAsync();
    }

    private static async Task CrearOActualizarUsuarioAsync(
        ApplicationDbContext context,
        string nombre,
        string correo,
        string password,
        RolUsuario rol)
    {
        correo = correo.Trim().ToLower();

        var usuario = await context.Usuarios
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == correo);

        if (usuario == null)
        {
            usuario = new Usuario
            {
                Nombre = nombre,
                Correo = correo,
                PasswordHash = GenerarHash(password),
                Rol = rol,
                Activo = true
            };

            await context.Usuarios.AddAsync(usuario);
        }
        else
        {
            usuario.Nombre = nombre;
            usuario.Correo = correo;
            usuario.PasswordHash = GenerarHash(password);
            usuario.Rol = rol;
            usuario.Activo = true;
        }
    }

    private static string GenerarHash(string password)
    {
        using var sha256 = SHA256.Create();

        var bytes = Encoding.UTF8.GetBytes(password.Trim());
        var hash = sha256.ComputeHash(bytes);

        return Convert.ToBase64String(hash);
    }
}