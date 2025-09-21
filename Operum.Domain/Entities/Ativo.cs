using Operum.Domain.Enums;

namespace Operum.Domain.Entities;

public class Ativo
{
    public Guid Id { get; set; }
    public string Ticker { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public ClasseAtivo Classe { get; set; }
    public int Risco { get; set; } // 0-100
    public int LiquidezDias { get; set; }
    public string IndiceReferencia { get; set; } = string.Empty; // CDI, IPCA, SELIC, etc.
    public bool IsAtivo { get; set; } = true;
    public DateTime DataCadastro { get; set; }
    public DateTime DataAtualizacao { get; set; }

    // Navigation Properties
    public virtual ICollection<ItemCarteira> ItensCarteira { get; set; } = new List<ItemCarteira>();

    public Ativo()
    {
        Id = Guid.NewGuid();
        DataCadastro = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
    }
}
