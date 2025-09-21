namespace Operum.Domain.Entities;

public class Carteira
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public bool Ativa { get; set; } = true;

    // Navigation Properties
    public virtual Cliente Cliente { get; set; } = null!;
    public virtual ICollection<ItemCarteira> Itens { get; set; } = new List<ItemCarteira>();
    public virtual Recomendacao? Recomendacao { get; set; }

    public Carteira()
    {
        Id = Guid.NewGuid();
        DataCriacao = DateTime.UtcNow;
    }
}
