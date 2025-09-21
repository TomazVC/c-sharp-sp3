using Microsoft.EntityFrameworkCore;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using Operum.Infrastructure.Data;

namespace Operum.Infrastructure.Repositories;

public class MacroeconomiaRepository : IMacroeconomiaRepository
{
    private readonly OperumDbContext _context;

    public MacroeconomiaRepository(OperumDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Macroeconomia>> GetAllAsync()
    {
        return await _context.Macroeconomias
            .AsNoTracking()
            .OrderByDescending(m => m.DataRef)
            .ToListAsync();
    }

    public async Task<Macroeconomia?> GetByIdAsync(Guid id)
    {
        return await _context.Macroeconomias.FindAsync(id);
    }

    public async Task<Macroeconomia?> GetByDataAsync(DateOnly data)
    {
        return await _context.Macroeconomias
            .FirstOrDefaultAsync(m => m.DataRef == data);
    }

    public async Task<Macroeconomia?> GetLatestAsync()
    {
        return await _context.Macroeconomias
            .AsNoTracking()
            .OrderByDescending(m => m.DataRef)
            .FirstOrDefaultAsync();
    }

    public async Task<Macroeconomia> CreateAsync(Macroeconomia macro)
    {
        macro.DataCadastro = DateTime.UtcNow;
        macro.DataAtualizacao = DateTime.UtcNow;
        
        _context.Macroeconomias.Add(macro);
        await _context.SaveChangesAsync();
        return macro;
    }

    public async Task<Macroeconomia> UpdateAsync(Macroeconomia macro)
    {
        macro.DataAtualizacao = DateTime.UtcNow;
        
        _context.Macroeconomias.Update(macro);
        await _context.SaveChangesAsync();
        return macro;
    }

    public async Task DeleteAsync(Guid id)
    {
        var macro = await _context.Macroeconomias.FindAsync(id);
        if (macro != null)
        {
            _context.Macroeconomias.Remove(macro);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Macroeconomias.AnyAsync(m => m.Id == id);
    }

    public async Task<bool> ExistsByDataAsync(DateOnly data)
    {
        return await _context.Macroeconomias.AnyAsync(m => m.DataRef == data);
    }
}
