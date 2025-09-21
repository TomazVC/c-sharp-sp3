using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;

namespace Operum.Web.Pages.Clientes;

public class IndexModel : PageModel
{
    private readonly IClienteRepository _clienteRepository;

    public IndexModel(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public IEnumerable<Cliente> Clientes { get; set; } = new List<Cliente>();

    public async Task OnGetAsync()
    {
        Clientes = await _clienteRepository.GetAllAsync();
    }
}
