using Microsoft.EntityFrameworkCore;
using Operum.Domain.Entities;
using Operum.Domain.Enums;
using Operum.Domain.Interfaces;
using Operum.Infrastructure.Data;

namespace Operum.Infrastructure.Repositories;

public class AtivoRepository : IAtivoRepository
{
    private readonly OperumDbContext _context;

    public AtivoRepository(OperumDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Ativo>> GetAllAsync()
    {
        return await _context.Ativos
            .AsNoTracking()
            .OrderBy(a => a.Nome)
            .ToListAsync();
    }

    public async Task<IEnumerable<Ativo>> GetAllActiveAsync()
    {
        return await _context.Ativos
            .AsNoTracking()
            .Where(a => a.IsAtivo)
            .OrderBy(a => a.Nome)
            .ToListAsync();
    }

    public async Task<IEnumerable<Ativo>> GetByClasseAsync(ClasseAtivo classe)
    {
        return await _context.Ativos
            .AsNoTracking()
            .Where(a => a.Classe == classe && a.IsAtivo)
            .OrderBy(a => a.Nome)
            .ToListAsync();
    }

    public async Task<IEnumerable<Ativo>> GetByLiquidezAsync(int maxDias)
    {
        return await _context.Ativos
            .AsNoTracking()
            .Where(a => a.LiquidezDias <= maxDias && a.IsAtivo)
            .OrderBy(a => a.LiquidezDias)
            .ThenBy(a => a.Nome)
            .ToListAsync();
    }

    public async Task<Ativo?> GetByIdAsync(Guid id)
    {
        return await _context.Ativos.FindAsync(id);
    }

    public async Task<Ativo?> GetByTickerAsync(string ticker)
    {
        return await _context.Ativos
            .FirstOrDefaultAsync(a => a.Ticker == ticker);
    }

    public async Task<Ativo> CreateAsync(Ativo ativo)
    {
        ativo.DataCadastro = DateTime.UtcNow;
        ativo.DataAtualizacao = DateTime.UtcNow;
        
        _context.Ativos.Add(ativo);
        await _context.SaveChangesAsync();
        return ativo;
    }

    public async Task<Ativo> UpdateAsync(Ativo ativo)
    {
        ativo.DataAtualizacao = DateTime.UtcNow;
        
        _context.Ativos.Update(ativo);
        await _context.SaveChangesAsync();
        return ativo;
    }

    public async Task DeleteAsync(Guid id)
    {
        var ativo = await _context.Ativos.FindAsync(id);
        if (ativo != null)
        {
            ativo.IsAtivo = false;
            ativo.DataAtualizacao = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Ativos.AnyAsync(a => a.Id == id);
    }

    public async Task<bool> ExistsByTickerAsync(string ticker)
    {
        return await _context.Ativos.AnyAsync(a => a.Ticker == ticker);
    }
}
