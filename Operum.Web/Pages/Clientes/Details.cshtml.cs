using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using FluentValidation;

namespace Operum.Web.Pages.Clientes;

public class DetailsModel : PageModel
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ICarteiraRepository _carteiraRepository;
    private readonly IValidator<Cliente> _validator;

    public DetailsModel(
        IClienteRepository clienteRepository,
        ICarteiraRepository carteiraRepository,
        IValidator<Cliente> validator)
    {
        _clienteRepository = clienteRepository;
        _carteiraRepository = carteiraRepository;
        _validator = validator;
    }

    [BindProperty]
    public Cliente? Cliente { get; set; }
    
    public int CarteirasCount { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid? id)
    {
        if (!id.HasValue)
        {
            return RedirectToPage("Index");
        }

        Cliente = await _clienteRepository.GetByIdAsync(id.Value);
        
        if (Cliente == null)
        {
            TempData["Error"] = "Cliente não encontrado.";
            return RedirectToPage("Index");
        }

        // Buscar número de carteiras do cliente
        var carteiras = await _carteiraRepository.GetByClienteIdAsync(id.Value);
        CarteirasCount = carteiras.Count();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Cliente == null)
        {
            TempData["Error"] = "Dados do cliente não encontrados.";
            return RedirectToPage("Index");
        }

        // Validar dados
        var validationResult = await _validator.ValidateAsync(Cliente);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError($"Cliente.{error.PropertyName}", error.ErrorMessage);
            }
            
            // Recarregar dados necessários para exibir a página
            var carteiras = await _carteiraRepository.GetByClienteIdAsync(Cliente.Id);
            CarteirasCount = carteiras.Count();
            
            return Page();
        }

        try
        {
            // Criar um cliente limpo para atualização
            var clienteParaAtualizar = new Cliente
            {
                Id = Cliente.Id,
                Nome = Cliente.Nome?.Trim() ?? "",
                Cpf = Cliente.Cpf?.Trim() ?? "",
                LiquidezDisponivel = Cliente.LiquidezDisponivel,
                Perfil = Cliente.Perfil,
                Objetivo = Cliente.Objetivo,
                PreferenciasJson = string.IsNullOrWhiteSpace(Cliente.PreferenciasJson) ? "" : Cliente.PreferenciasJson.Trim()
            };

            // Buscar cliente original para validações
            var clienteOriginal = await _clienteRepository.GetByIdAsync(Cliente.Id);
            if (clienteOriginal == null)
            {
                TempData["Error"] = "Cliente não encontrado.";
                return RedirectToPage("Index");
            }

            // Verificar se CPF já existe (apenas se foi alterado)
            if (clienteOriginal.Cpf != clienteParaAtualizar.Cpf)
            {
                if (await _clienteRepository.ExistsByCpfAsync(clienteParaAtualizar.Cpf))
                {
                    ModelState.AddModelError("Cliente.Cpf", "CPF já cadastrado para outro cliente.");
                    
                    // Recarregar dados necessários para exibir a página
                    var carteiras = await _carteiraRepository.GetByClienteIdAsync(Cliente.Id);
                    CarteirasCount = carteiras.Count();
                    
                    return Page();
                }
            }

            // Validar JSON se fornecido
            if (!string.IsNullOrWhiteSpace(clienteParaAtualizar.PreferenciasJson))
            {
                try
                {
                    System.Text.Json.JsonDocument.Parse(clienteParaAtualizar.PreferenciasJson);
                }
                catch
                {
                    ModelState.AddModelError("Cliente.PreferenciasJson", "Formato JSON inválido.");
                    
                    // Recarregar dados necessários para exibir a página
                    var carteiras = await _carteiraRepository.GetByClienteIdAsync(Cliente.Id);
                    CarteirasCount = carteiras.Count();
                    
                    return Page();
                }
            }

            // Atualizar cliente
            await _clienteRepository.UpdateAsync(clienteParaAtualizar);
            
            TempData["Success"] = $"Dados do cliente {clienteParaAtualizar.Nome} atualizados com sucesso!";
            
            return RedirectToPage("Details", new { id = Cliente.Id });
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Erro ao atualizar cliente: {ex.Message}";
            
            // Recarregar dados necessários para exibir a página
            var carteiras = await _carteiraRepository.GetByClienteIdAsync(Cliente.Id);
            CarteirasCount = carteiras.Count();
            
            return Page();
        }
    }
}
