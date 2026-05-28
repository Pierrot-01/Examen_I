using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Enums;
using HelpDeskQA.Domain.Interfaces;
using HelpDeskQA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskQA.Infrastructure.Repositories;

public class IncidenciaRepository : IIncidenciaRepository
{
    private readonly ApplicationDbContext _context;

    public IncidenciaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Incidencia>> ObtenerTodasAsync()
    {
        return await _context.Incidencias
            .Include(i => i.UsuarioSolicitante)
            .Include(i => i.TecnicoAsignado)
            .OrderByDescending(i => i.FechaCreacion)
            .ToListAsync();
    }

    public async Task<Incidencia?> ObtenerPorIdAsync(int id)
    {
        return await _context.Incidencias
            .Include(i => i.UsuarioSolicitante)
            .Include(i => i.TecnicoAsignado)
            .Include(i => i.Historial)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<Incidencia>> ObtenerPorEstadoAsync(EstadoIncidencia estado)
    {
        return await _context.Incidencias
            .Where(i => i.Estado == estado)
            .OrderByDescending(i => i.FechaCreacion)
            .ToListAsync();
    }

    public async Task AgregarAsync(Incidencia incidencia)
    {
        await _context.Incidencias.AddAsync(incidencia);
    }

    public Task ActualizarAsync(Incidencia incidencia)
    {
        _context.Incidencias.Update(incidencia);
        return Task.CompletedTask;
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}