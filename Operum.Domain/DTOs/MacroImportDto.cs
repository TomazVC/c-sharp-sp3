namespace Operum.Domain.DTOs;

public class MacroImportDto
{
    public string DataRef { get; set; } = string.Empty; // String para facilitar parsing
    public decimal Selic { get; set; }
    public decimal Ipca { get; set; }
    public decimal Cambio { get; set; }
    public string Observacao { get; set; } = string.Empty;
}
