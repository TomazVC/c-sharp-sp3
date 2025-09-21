namespace Operum.Domain.Entities;

public class ItemCarteira
{
    public Guid Id { get; set; }
    public Guid CarteiraId { get; set; }
    public Guid AtivoId { get; set; }
    public decimal PesoPercentual { get; set; } // 0-100

    // Navigation Properties
    public virtual Carteira Carteira { get; set; } = null!;
    public virtual Ativo Ativo { get; set; } = null!;

    public ItemCarteira()
    {
        Id = Guid.NewGuid();
    }
}
