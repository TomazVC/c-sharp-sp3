namespace Operum.Domain.Entities;

public class Macroeconomia
{
    public Guid Id { get; set; }
    public DateOnly DataRef { get; set; }
    public decimal Selic { get; set; }
    public decimal Ipca { get; set; }
    public decimal Cambio { get; set; }
    public string Observacao { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
    public DateTime DataAtualizacao { get; set; }

    public Macroeconomia()
    {
        Id = Guid.NewGuid();
        DataCadastro = DateTime.UtcNow;
        DataAtualizacao = DateTime.UtcNow;
    }
}
