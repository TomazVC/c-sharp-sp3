using Operum.Domain.Entities;
using Operum.Domain.Enums;

namespace Operum.Domain.Interfaces;

public class DiagnosticoRequest
{
    public int IdadeInvestidor { get; set; }
    public decimal RendaMensal { get; set; }
    public decimal PatrimonioTotal { get; set; }
    public int ExperienciaInvestimentos { get; set; } // 1-5
    public int ToleranciaRisco { get; set; } // 1-5
    public int HorizonteTemporal { get; set; } // Em anos
    public bool TemReservaMergencia { get; set; }
    public string ObjetivosFinanceiros { get; set; } = string.Empty;
}

public interface IDiagnosticoService
{
    Task<Perfil> CalcularPerfilAsync(DiagnosticoRequest request);
    Task<Objetivo> DeterminarObjetivoAsync(DiagnosticoRequest request);
    Task<Cliente> AtualizarPerfilClienteAsync(Guid clienteId, DiagnosticoRequest request);
}
