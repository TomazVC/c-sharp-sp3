using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using FluentValidation;

namespace Operum.Web.Pages.Clientes;

public class CreateModel : PageModel
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IValidator<Cliente> _validator;

    public CreateModel(IClienteRepository clienteRepository, IValidator<Cliente> validator)
    {
        _clienteRepository = clienteRepository;
        _validator = validator;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Validar dados
        var validationResult = await _validator.ValidateAsync(Cliente);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError($"Cliente.{error.PropertyName}", error.ErrorMessage);
            }
            return Page();
        }

        // Verificar se CPF já existe
        if (await _clienteRepository.ExistsByCpfAsync(Cliente.Cpf))
        {
            ModelState.AddModelError("Cliente.Cpf", "CPF já cadastrado no sistema");
            return Page();
        }

        try
        {
            await _clienteRepository.CreateAsync(Cliente);
            TempData["Success"] = $"Cliente {Cliente.Nome} cadastrado com sucesso!";
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Erro ao cadastrar cliente: {ex.Message}");
            return Page();
        }
    }
}
