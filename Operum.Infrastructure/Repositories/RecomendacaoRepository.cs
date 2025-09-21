using Microsoft.EntityFrameworkCore;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using Operum.Infrastructure.Data;

namespace Operum.Infrastructure.Repositories;

public class RecomendacaoRepository : IRecomendacaoRepository
{
    private readonly OperumDbContext _context;

    public RecomendacaoRepository(OperumDbContext context)
    {
        _context = context;
    }

    public async Task<Recomendacao> CreateAsync(Recomendacao recomendacao)
    {
        _context.Recomendacoes.Add(recomendacao);
        await _context.SaveChangesAsync();
        return recomendacao;
    }

    public async Task<Recomendacao> UpdateAsync(Recomendacao recomendacao)
    {
        _context.Recomendacoes.Update(recomendacao);
        await _context.SaveChangesAsync();
        return recomendacao;
    }

    public async Task<Recomendacao?> GetByCarteiraIdAsync(Guid carteiraId)
    {
        return await _context.Recomendacoes
            .FirstOrDefaultAsync(r => r.CarteiraId == carteiraId);
    }

    public async Task DeleteAsync(Guid id)
    {
        var recomendacao = await _context.Recomendacoes.FindAsync(id);
        if (recomendacao != null)
        {
            _context.Recomendacoes.Remove(recomendacao);
            await _context.SaveChangesAsync();
        }
    }
}
