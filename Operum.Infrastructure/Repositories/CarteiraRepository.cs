using Microsoft.EntityFrameworkCore;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using Operum.Infrastructure.Data;

namespace Operum.Infrastructure.Repositories;

public class CarteiraRepository : ICarteiraRepository
{
    private readonly OperumDbContext _context;

    public CarteiraRepository(OperumDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Carteira>> GetAllAsync()
    {
        return await _context.Carteiras
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Itens)
                .ThenInclude(i => i.Ativo)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync();
    }

    public async Task<IEnumerable<Carteira>> GetByClienteIdAsync(Guid clienteId)
    {
        return await _context.Carteiras
            .AsNoTracking()
            .Include(c => c.Itens)
                .ThenInclude(i => i.Ativo)
            .Where(c => c.ClienteId == clienteId && c.Ativa)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync();
    }

    public async Task<Carteira?> GetByIdAsync(Guid id)
    {
        return await _context.Carteiras
            .Include(c => c.Cliente)
            .Include(c => c.Itens)
                .ThenInclude(i => i.Ativo)
            .Include(c => c.Recomendacao)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Carteira?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _context.Carteiras
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Itens)
                .ThenInclude(i => i.Ativo)
            .Include(c => c.Recomendacao)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Carteira> CreateAsync(Carteira carteira)
    {
        _context.Carteiras.Add(carteira);
        await _context.SaveChangesAsync();
        return carteira;
    }

    public async Task<Carteira> UpdateAsync(Carteira carteira)
    {
        _context.Carteiras.Update(carteira);
        await _context.SaveChangesAsync();
        return carteira;
    }

    public async Task DeleteAsync(Guid id)
    {
        var carteira = await _context.Carteiras
            .Include(c => c.Itens)
            .Include(c => c.Recomendacao)
            .FirstOrDefaultAsync(c => c.Id == id);
            
        if (carteira != null)
        {
            // Deletar recomendação associada (se existir)
            if (carteira.Recomendacao != null)
            {
                _context.Recomendacoes.Remove(carteira.Recomendacao);
            }
            
            // Deletar itens da carteira
            if (carteira.Itens.Any())
            {
                _context.ItensCarteira.RemoveRange(carteira.Itens);
            }
            
            // Deletar a carteira
            _context.Carteiras.Remove(carteira);
            
            await _context.SaveChangesAsync();
            
            Console.WriteLine($"🗑️ Carteira {carteira.Nome} deletada fisicamente do banco de dados");
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Carteiras.AnyAsync(c => c.Id == id);
    }
}
