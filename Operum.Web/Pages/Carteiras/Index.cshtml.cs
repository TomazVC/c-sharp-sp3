using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;

namespace Operum.Web.Pages.Carteiras;

public class IndexModel : PageModel
{
    private readonly ICarteiraRepository _carteiraRepository;

    public IndexModel(ICarteiraRepository carteiraRepository)
    {
        _carteiraRepository = carteiraRepository;
    }

    public IEnumerable<Carteira> Carteiras { get; set; } = new List<Carteira>();

    public async Task OnGetAsync()
    {
        Carteiras = await _carteiraRepository.GetAllAsync();
    }
}
