using Microsoft.AspNetCore.Mvc;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using Operum.Domain.DTOs;
using System.Text.Json;
using System.Text;

namespace Operum.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarteirasController : ControllerBase
{
    private readonly ICarteiraRepository _carteiraRepository;
    private readonly IRecomendacaoService _recomendacaoService;

    public CarteirasController(
        ICarteiraRepository carteiraRepository,
        IRecomendacaoService recomendacaoService)
    {
        _carteiraRepository = carteiraRepository;
        _recomendacaoService = recomendacaoService;
    }

    /// <summary>
    /// Retorna todas as carteiras
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Carteira>>> GetCarteiras()
    {
        var carteiras = await _carteiraRepository.GetAllAsync();
        return Ok(carteiras);
    }

    /// <summary>
    /// Retorna carteiras de um cliente específico
    /// </summary>
    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<IEnumerable<Carteira>>> GetCarteirasByCliente(Guid clienteId)
    {
        var carteiras = await _carteiraRepository.GetByClienteIdAsync(clienteId);
        return Ok(carteiras);
    }

    /// <summary>
    /// Retorna uma carteira específica por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Carteira>> GetCarteira(Guid id)
    {
        var carteira = await _carteiraRepository.GetByIdAsync(id);
        if (carteira == null)
        {
            return NotFound("Carteira não encontrada");
        }
        return Ok(carteira);
    }

    /// <summary>
    /// Retorna uma carteira com todos os detalhes
    /// </summary>
    [HttpGet("{id}/detalhes")]
    public async Task<ActionResult<Carteira>> GetCarteiraDetalhes(Guid id)
    {
        var carteira = await _carteiraRepository.GetByIdWithDetailsAsync(id);
        if (carteira == null)
        {
            return NotFound("Carteira não encontrada");
        }
        return Ok(carteira);
    }

    /// <summary>
    /// Gera carteiras recomendadas para um cliente
    /// </summary>
    [HttpPost("gerar")]
    public async Task<ActionResult<List<Carteira>>> GerarCarteiras([FromQuery] Guid clienteId)
    {
        try
        {
            var carteiras = await _recomendacaoService.GerarCarteirasRecomendadasAsync(clienteId);
            return Ok(carteiras);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao gerar carteiras: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza uma carteira existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Carteira>> UpdateCarteira(Guid id, Carteira carteira)
    {
        if (id != carteira.Id)
        {
            return BadRequest("ID da carteira não confere");
        }

        if (!await _carteiraRepository.ExistsAsync(id))
        {
            return NotFound("Carteira não encontrada");
        }

        var carteiraAtualizada = await _carteiraRepository.UpdateAsync(carteira);
        return Ok(carteiraAtualizada);
    }

    /// <summary>
    /// Remove uma carteira (marca como inativa)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCarteira(Guid id)
    {
        if (!await _carteiraRepository.ExistsAsync(id))
        {
            return NotFound("Carteira não encontrada");
        }

        await _carteiraRepository.DeleteAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/export/carteiras")]
public class ExportCarteirasController : ControllerBase
{
    private readonly IRecomendacaoService _recomendacaoService;

    public ExportCarteirasController(IRecomendacaoService recomendacaoService)
    {
        _recomendacaoService = recomendacaoService;
    }

    /// <summary>
    /// Exporta carteira em formato JSON
    /// </summary>
    [HttpGet("{id}.json")]
    public async Task<ActionResult> ExportCarteiraJson(Guid id)
    {
        try
        {
            var carteiraExport = await _recomendacaoService.ExportarCarteiraAsync(id);
            
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            
            var json = JsonSerializer.Serialize(carteiraExport, options);
            
            return File(
                Encoding.UTF8.GetBytes(json),
                "application/json",
                $"carteira-{id:N}.json"
            );
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao exportar carteira: {ex.Message}");
        }
    }

    /// <summary>
    /// Exporta carteira em formato TXT
    /// </summary>
    [HttpGet("{id}.txt")]
    public async Task<ActionResult> ExportCarteiraTxt(Guid id)
    {
        try
        {
            var txtContent = await _recomendacaoService.ExportarCarteiraTxtAsync(id);
            
            return File(
                Encoding.UTF8.GetBytes(txtContent),
                "text/plain",
                $"carteira-{id:N}.txt"
            );
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao exportar carteira: {ex.Message}");
        }
    }

    /// <summary>
    /// Retorna dados da carteira em JSON para visualização
    /// </summary>
    [HttpGet("{id}/preview")]
    public async Task<ActionResult<CarteiraExportDto>> PreviewCarteira(Guid id)
    {
        try
        {
            var carteiraExport = await _recomendacaoService.ExportarCarteiraAsync(id);
            return Ok(carteiraExport);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao gerar preview da carteira: {ex.Message}");
        }
    }
}
