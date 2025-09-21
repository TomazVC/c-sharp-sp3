using Operum.Domain.Entities;

namespace Operum.Domain.Interfaces;

public interface IRecomendacaoRepository
{
    Task<Recomendacao> CreateAsync(Recomendacao recomendacao);
    Task<Recomendacao> UpdateAsync(Recomendacao recomendacao);
    Task<Recomendacao?> GetByCarteiraIdAsync(Guid carteiraId);
    Task DeleteAsync(Guid id);
}
