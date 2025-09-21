using Operum.Domain.Entities;
using Operum.Domain.DTOs;

namespace Operum.Domain.Interfaces;

public interface IRecomendacaoService
{
    Task<List<Carteira>> GerarCarteirasRecomendadasAsync(Guid clienteId);
    Task<Recomendacao> GerarExplicacaoAsync(Carteira carteira, Macroeconomia? macro = null);
    Task<CarteiraExportDto> ExportarCarteiraAsync(Guid carteiraId);
    Task<string> ExportarCarteiraTxtAsync(Guid carteiraId);
}
