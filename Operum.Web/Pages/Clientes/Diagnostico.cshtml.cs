using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;

namespace Operum.Web.Pages.Clientes;

public class DiagnosticoModel : PageModel
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IDiagnosticoService _diagnosticoService;

    public DiagnosticoModel(
        IClienteRepository clienteRepository,
        IDiagnosticoService diagnosticoService)
    {
        _clienteRepository = clienteRepository;
        _diagnosticoService = diagnosticoService;
    }

    [BindProperty]
    public DiagnosticoRequest DiagnosticoRequest { get; set; } = new();

    public Cliente? Cliente { get; set; }
    public Cliente? ResultadoDiagnostico { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Cliente = await _clienteRepository.GetByIdAsync(id);
        if (Cliente == null)
        {
            return NotFound("Cliente não encontrado");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        Cliente = await _clienteRepository.GetByIdAsync(id);
        if (Cliente == null)
        {
            return NotFound("Cliente não encontrado");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            ResultadoDiagnostico = await _diagnosticoService.AtualizarPerfilClienteAsync(id, DiagnosticoRequest);
            TempData["Success"] = $"Diagnóstico realizado com sucesso! Novo perfil: {ResultadoDiagnostico.Perfil}";
            
            return Page();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Erro ao realizar diagnóstico: {ex.Message}");
            return Page();
        }
    }
}
