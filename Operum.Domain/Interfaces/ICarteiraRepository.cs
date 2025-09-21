using Operum.Domain.Entities;

namespace Operum.Domain.Interfaces;

public interface ICarteiraRepository
{
    Task<IEnumerable<Carteira>> GetAllAsync();
    Task<IEnumerable<Carteira>> GetByClienteIdAsync(Guid clienteId);
    Task<Carteira?> GetByIdAsync(Guid id);
    Task<Carteira?> GetByIdWithDetailsAsync(Guid id);
    Task<Carteira> CreateAsync(Carteira carteira);
    Task<Carteira> UpdateAsync(Carteira carteira);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}
