using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;

namespace Operum.Web.Pages.Ativos;

public class IndexModel : PageModel
{
    private readonly IAtivoRepository _ativoRepository;

    public IndexModel(IAtivoRepository ativoRepository)
    {
        _ativoRepository = ativoRepository;
    }

    public IEnumerable<Ativo> Ativos { get; set; } = new List<Ativo>();

    public async Task OnGetAsync()
    {
        Ativos = await _ativoRepository.GetAllAsync();
    }
}
