using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;

namespace Operum.Web.Pages.Carteiras;

public class DetailsModel : PageModel
{
    private readonly ICarteiraRepository _carteiraRepository;

    public DetailsModel(ICarteiraRepository carteiraRepository)
    {
        _carteiraRepository = carteiraRepository;
    }

    public Carteira? Carteira { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Carteira = await _carteiraRepository.GetByIdWithDetailsAsync(id);
        
        if (Carteira == null)
        {
            return NotFound("Carteira não encontrada");
        }

        return Page();
    }
}
