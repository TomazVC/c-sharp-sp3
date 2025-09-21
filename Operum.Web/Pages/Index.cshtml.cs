using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;

namespace Operum.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IAtivoRepository _ativoRepository;
    private readonly ICarteiraRepository _carteiraRepository;
    private readonly IMacroeconomiaRepository _macroRepository;

    public IndexModel(
        IClienteRepository clienteRepository,
        IAtivoRepository ativoRepository,
        ICarteiraRepository carteiraRepository,
        IMacroeconomiaRepository macroRepository)
    {
        _clienteRepository = clienteRepository;
        _ativoRepository = ativoRepository;
        _carteiraRepository = carteiraRepository;
        _macroRepository = macroRepository;
    }

    public int TotalClientes { get; set; }
    public int TotalAtivos { get; set; }
    public int TotalCarteiras { get; set; }
    public Macroeconomia? UltimaMacro { get; set; }

    public async Task OnGetAsync()
    {
        var clientes = await _clienteRepository.GetAllAsync();
        TotalClientes = clientes.Count();

        var ativos = await _ativoRepository.GetAllActiveAsync();
        TotalAtivos = ativos.Count();

        var carteiras = await _carteiraRepository.GetAllAsync();
        TotalCarteiras = carteiras.Count();

        UltimaMacro = await _macroRepository.GetLatestAsync();
    }
}
