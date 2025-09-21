using Operum.Domain.Enums;

namespace Operum.Domain.DTOs;

public class AtivoImportDto
{
    public string Ticker { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Classe { get; set; } = string.Empty; // String para facilitar importação
    public int Risco { get; set; }
    public int LiquidezDias { get; set; }
    public string IndiceReferencia { get; set; } = string.Empty;
}
