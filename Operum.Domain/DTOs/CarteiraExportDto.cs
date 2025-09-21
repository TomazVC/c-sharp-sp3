namespace Operum.Domain.DTOs;

public class CarteiraExportDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public ClienteResumoDto Cliente { get; set; } = new();
    public List<ItemCarteiraExportDto> Itens { get; set; } = new();
    public RecomendacaoExportDto? Recomendacao { get; set; }
}

public class ClienteResumoDto
{
    public string Nome { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public string Objetivo { get; set; } = string.Empty;
    public decimal LiquidezDisponivel { get; set; }
}

public class ItemCarteiraExportDto
{
    public string Ticker { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Classe { get; set; } = string.Empty;
    public decimal PesoPercentual { get; set; }
    public int Risco { get; set; }
    public string IndiceReferencia { get; set; } = string.Empty;
}

public class RecomendacaoExportDto
{
    public string ExplicacaoResumida { get; set; } = string.Empty;
    public string ExplicacaoDetalhada { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
}
