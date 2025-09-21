using Microsoft.EntityFrameworkCore;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using Operum.Infrastructure.Data;

namespace Operum.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly OperumDbContext _context;

    public ClienteRepository(OperumDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cliente>> GetAllAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<Cliente?> GetByIdAsync(Guid id)
    {
        return await _context.Clientes
            .AsNoTracking()
            .Include(c => c.Carteiras)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cliente?> GetByCpfAsync(string cpf)
    {
        return await _context.Clientes
            .FirstOrDefaultAsync(c => c.Cpf == cpf);
    }

    public async Task<Cliente> CreateAsync(Cliente cliente)
    {
        cliente.DataCadastro = DateTime.UtcNow;
        cliente.DataAtualizacao = DateTime.UtcNow;
        
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<Cliente> UpdateAsync(Cliente cliente)
    {
        // Limpar qualquer tracking existente
        var tracked = _context.ChangeTracker.Entries<Cliente>()
            .FirstOrDefault(e => e.Entity.Id == cliente.Id);
        if (tracked != null)
        {
            _context.Entry(tracked.Entity).State = EntityState.Detached;
        }

        // Buscar a entidade existente para preservar dados
        var clienteExistente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == cliente.Id);
            
        if (clienteExistente == null)
        {
            throw new InvalidOperationException("Cliente não encontrado para atualização");
        }

        // Preservar a data de cadastro original
        cliente.DataCadastro = clienteExistente.DataCadastro;
        cliente.DataAtualizacao = DateTime.UtcNow;
        
        // Anexar e marcar como modificado
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
        
        // Retornar a entidade atualizada sem tracking
        return await _context.Clientes
            .AsNoTracking()
            .FirstAsync(c => c.Id == cliente.Id);
    }

    public async Task DeleteAsync(Guid id)
    {
        var cliente = await _context.Clientes
            .Include(c => c.Carteiras)
                .ThenInclude(cart => cart.Itens)
            .Include(c => c.Carteiras)
                .ThenInclude(cart => cart.Recomendacao)
            .FirstOrDefaultAsync(c => c.Id == id);
            
        if (cliente != null)
        {
            // Deletar todas as carteiras e dados associados do cliente
            foreach (var carteira in cliente.Carteiras.ToList())
            {
                // Deletar recomendação da carteira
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
            }
            
            // Deletar o cliente
            _context.Clientes.Remove(cliente);
            
            await _context.SaveChangesAsync();
            
            Console.WriteLine($"🗑️ Cliente {cliente.Nome} e {cliente.Carteiras.Count} carteiras deletados fisicamente do banco de dados");
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Clientes.AnyAsync(c => c.Id == id);
    }

    public async Task<bool> ExistsByCpfAsync(string cpf)
    {
        return await _context.Clientes.AnyAsync(c => c.Cpf == cpf);
    }
}
