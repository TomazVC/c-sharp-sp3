using Microsoft.AspNetCore.Mvc;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using FluentValidation;

namespace Operum.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IDiagnosticoService _diagnosticoService;
    private readonly IValidator<Cliente> _validator;

    public ClientesController(
        IClienteRepository clienteRepository,
        IDiagnosticoService diagnosticoService,
        IValidator<Cliente> validator)
    {
        _clienteRepository = clienteRepository;
        _diagnosticoService = diagnosticoService;
        _validator = validator;
    }

    /// <summary>
    /// Retorna todos os clientes
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
    {
        var clientes = await _clienteRepository.GetAllAsync();
        return Ok(clientes);
    }

    /// <summary>
    /// Retorna um cliente específico por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Cliente>> GetCliente(Guid id)
    {
        var cliente = await _clienteRepository.GetByIdAsync(id);
        if (cliente == null)
        {
            return NotFound("Cliente não encontrado");
        }
        return Ok(cliente);
    }

    /// <summary>
    /// Retorna um cliente por CPF
    /// </summary>
    [HttpGet("cpf/{cpf}")]
    public async Task<ActionResult<Cliente>> GetClienteByCpf(string cpf)
    {
        var cliente = await _clienteRepository.GetByCpfAsync(cpf);
        if (cliente == null)
        {
            return NotFound("Cliente não encontrado");
        }
        return Ok(cliente);
    }

    /// <summary>
    /// Cria um novo cliente
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Cliente>> CreateCliente(Cliente cliente)
    {
        // Validar dados
        var validationResult = await _validator.ValidateAsync(cliente);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        // Verificar se CPF já existe
        if (await _clienteRepository.ExistsByCpfAsync(cliente.Cpf))
        {
            return Conflict("CPF já cadastrado");
        }

        var novoCliente = await _clienteRepository.CreateAsync(cliente);
        return CreatedAtAction(nameof(GetCliente), new { id = novoCliente.Id }, novoCliente);
    }

    /// <summary>
    /// Atualiza um cliente existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Cliente>> UpdateCliente(Guid id, Cliente cliente)
    {
        if (id != cliente.Id)
        {
            return BadRequest("ID do cliente não confere");
        }

        if (!await _clienteRepository.ExistsAsync(id))
        {
            return NotFound("Cliente não encontrado");
        }

        // Validar dados
        var validationResult = await _validator.ValidateAsync(cliente);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var clienteAtualizado = await _clienteRepository.UpdateAsync(cliente);
        return Ok(clienteAtualizado);
    }

    /// <summary>
    /// Remove um cliente
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCliente(Guid id)
    {
        if (!await _clienteRepository.ExistsAsync(id))
        {
            return NotFound("Cliente não encontrado");
        }

        await _clienteRepository.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Realiza diagnóstico de suitability para o cliente
    /// </summary>
    [HttpPost("{id}/diagnostico")]
    public async Task<ActionResult<Cliente>> RealizarDiagnostico(Guid id, DiagnosticoRequest request)
    {
        if (!await _clienteRepository.ExistsAsync(id))
        {
            return NotFound("Cliente não encontrado");
        }

        try
        {
            var cliente = await _diagnosticoService.AtualizarPerfilClienteAsync(id, request);
            return Ok(new
            {
                Cliente = cliente,
                Perfil = cliente.Perfil.ToString(),
                Objetivo = cliente.Objetivo.ToString(),
                Diagnostico = request
            });
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao realizar diagnóstico: {ex.Message}");
        }
    }
}
