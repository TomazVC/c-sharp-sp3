using Operum.Domain.Entities;

namespace Operum.Domain.Interfaces;

public interface IMacroeconomiaRepository
{
    Task<IEnumerable<Macroeconomia>> GetAllAsync();
    Task<Macroeconomia?> GetByIdAsync(Guid id);
    Task<Macroeconomia?> GetByDataAsync(DateOnly data);
    Task<Macroeconomia?> GetLatestAsync();
    Task<Macroeconomia> CreateAsync(Macroeconomia macro);
    Task<Macroeconomia> UpdateAsync(Macroeconomia macro);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<bool> ExistsByDataAsync(DateOnly data);
}
