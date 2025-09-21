using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;

namespace Operum.Web.Pages.Carteiras;

public class GerarModel : PageModel
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IRecomendacaoService _recomendacaoService;

    public GerarModel(
        IClienteRepository clienteRepository,
        IRecomendacaoService recomendacaoService)
    {
        _clienteRepository = clienteRepository;
        _recomendacaoService = recomendacaoService;
    }

    [BindProperty]
    public Guid ClienteId { get; set; }

    public Cliente? Cliente { get; set; }
    public List<Carteira>? CarteirasGeradas { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid? clienteId)
    {
        if (!clienteId.HasValue)
        {
            return RedirectToPage("../Clientes/Index");
        }

        ClienteId = clienteId.Value;
        Cliente = await _clienteRepository.GetByIdAsync(ClienteId);
        
        if (Cliente == null)
        {
            return NotFound("Cliente não encontrado");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Cliente = await _clienteRepository.GetByIdAsync(ClienteId);
        
        if (Cliente == null)
        {
            return NotFound("Cliente não encontrado");
        }

        try
        {
            CarteirasGeradas = await _recomendacaoService.GerarCarteirasRecomendadasAsync(ClienteId);
            TempData["Success"] = $"Foram geradas {CarteirasGeradas.Count} carteiras recomendadas para {Cliente.Nome}";
            
            return Page();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Erro ao gerar carteiras: {ex.Message}");
            return Page();
        }
    }
}
