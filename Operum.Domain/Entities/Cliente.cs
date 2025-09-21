using Operum.Domain.Enums;

namespace Operum.Domain.Entities;

public class Cliente
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public decimal LiquidezDisponivel { get; set; }
    public Objetivo Objetivo { get; set; }
    public Perfil Perfil { get; set; }
    public string? PreferenciasJson { get; set; }
    public DateTime DataCadastro { get; set; }
    public DateTime DataAtualizacao { get; set; }

    // Navigation Properties
    public virtual ICollection<Carteira> Carteiras { get; set; } = new List<Carteira>();

    public Cliente()
    {
        Id = Guid.NewGuid();
        DataCadastro = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
    }
}
