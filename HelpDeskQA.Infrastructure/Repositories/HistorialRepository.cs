using HelpDeskQA.Domain.Entities;
using HelpDeskQA.Domain.Interfaces;
using HelpDeskQA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskQA.Infrastructure.Repositories;

public class HistorialRepository : IHistorialRepository
{
    private readonly ApplicationDbContext _context;

    public HistorialRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<HistorialIncidencia>> ObtenerPorIncidenciaAsync(int incidenciaId)
    {
        return await _context.HistorialIncidencias
            .Where(h => h.IncidenciaId == incidenciaId)
            .OrderByDescending(h => h.FechaCambio)
            .ToListAsync();
    }

    public async Task AgregarAsync(HistorialIncidencia historial)
    {
        await _context.HistorialIncidencias.AddAsync(historial);
    }

    public async Task GuardarCambiosAsync()
    {
        await _context.SaveChangesAsync();
    }
}