using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;
using HelpDeskQA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskQA.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Usuario>> ObtenerTodosAsync()
    {
        return await _context.Usuarios
            .OrderBy(u => u.Nombre)
            .ToListAsync();
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<Usuario>> ObtenerPorRolAsync(RolUsuario rol)
    {
        return await _context.Usuarios
            .Where(u => u.Rol == rol)
            .OrderBy(u => u.Nombre)
            .ToListAsync();
    }

    public async Task AgregarAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}