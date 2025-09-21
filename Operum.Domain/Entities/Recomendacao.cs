namespace Operum.Domain.Entities;

public class Recomendacao
{
    public Guid Id { get; set; }
    public Guid CarteiraId { get; set; }
    public string ExplicacaoResumida { get; set; } = string.Empty;
    public string ExplicacaoDetalhada { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }

    // Navigation Properties
    public virtual Carteira Carteira { get; set; } = null!;

    public Recomendacao()
    {
        Id = Guid.NewGuid();
        DataCriacao = DateTime.UtcNow;
    }
}
