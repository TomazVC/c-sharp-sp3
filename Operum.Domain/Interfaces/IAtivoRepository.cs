using Operum.Domain.Entities;
using Operum.Domain.Enums;

namespace Operum.Domain.Interfaces;

public interface IAtivoRepository
{
    Task<IEnumerable<Ativo>> GetAllAsync();
    Task<IEnumerable<Ativo>> GetAllActiveAsync();
    Task<IEnumerable<Ativo>> GetByClasseAsync(ClasseAtivo classe);
    Task<IEnumerable<Ativo>> GetByLiquidezAsync(int maxDias);
    Task<Ativo?> GetByIdAsync(Guid id);
    Task<Ativo?> GetByTickerAsync(string ticker);
    Task<Ativo> CreateAsync(Ativo ativo);
    Task<Ativo> UpdateAsync(Ativo ativo);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<bool> ExistsByTickerAsync(string ticker);
}
