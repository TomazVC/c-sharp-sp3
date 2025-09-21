using Microsoft.AspNetCore.Mvc;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using Operum.Domain.DTOs;
using Operum.Domain.Enums;
using FluentValidation;
using System.Text.Json;

namespace Operum.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AtivosController : ControllerBase
{
    private readonly IAtivoRepository _ativoRepository;
    private readonly IValidator<Ativo> _validator;

    public AtivosController(IAtivoRepository ativoRepository, IValidator<Ativo> validator)
    {
        _ativoRepository = ativoRepository;
        _validator = validator;
    }

    /// <summary>
    /// Retorna todos os ativos
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Ativo>>> GetAtivos()
    {
        var ativos = await _ativoRepository.GetAllAsync();
        return Ok(ativos);
    }

    /// <summary>
    /// Retorna apenas ativos ativos (não removidos)
    /// </summary>
    [HttpGet("ativos")]
    public async Task<ActionResult<IEnumerable<Ativo>>> GetAtivosAtivos()
    {
        var ativos = await _ativoRepository.GetAllActiveAsync();
        return Ok(ativos);
    }

    /// <summary>
    /// Retorna ativos por classe
    /// </summary>
    [HttpGet("classe/{classe}")]
    public async Task<ActionResult<IEnumerable<Ativo>>> GetAtivosByClasse(ClasseAtivo classe)
    {
        var ativos = await _ativoRepository.GetByClasseAsync(classe);
        return Ok(ativos);
    }

    /// <summary>
    /// Retorna ativos com liquidez até X dias
    /// </summary>
    [HttpGet("liquidez/{maxDias}")]
    public async Task<ActionResult<IEnumerable<Ativo>>> GetAtivosByLiquidez(int maxDias)
    {
        var ativos = await _ativoRepository.GetByLiquidezAsync(maxDias);
        return Ok(ativos);
    }

    /// <summary>
    /// Retorna um ativo específico por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Ativo>> GetAtivo(Guid id)
    {
        var ativo = await _ativoRepository.GetByIdAsync(id);
        if (ativo == null)
        {
            return NotFound("Ativo não encontrado");
        }
        return Ok(ativo);
    }

    /// <summary>
    /// Retorna um ativo por ticker
    /// </summary>
    [HttpGet("ticker/{ticker}")]
    public async Task<ActionResult<Ativo>> GetAtivoByTicker(string ticker)
    {
        var ativo = await _ativoRepository.GetByTickerAsync(ticker);
        if (ativo == null)
        {
            return NotFound("Ativo não encontrado");
        }
        return Ok(ativo);
    }

    /// <summary>
    /// Cria um novo ativo
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Ativo>> CreateAtivo(Ativo ativo)
    {
        // Validar dados
        var validationResult = await _validator.ValidateAsync(ativo);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        // Verificar se ticker já existe
        if (await _ativoRepository.ExistsByTickerAsync(ativo.Ticker))
        {
            return Conflict("Ticker já cadastrado");
        }

        var novoAtivo = await _ativoRepository.CreateAsync(ativo);
        return CreatedAtAction(nameof(GetAtivo), new { id = novoAtivo.Id }, novoAtivo);
    }

    /// <summary>
    /// Atualiza um ativo existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Ativo>> UpdateAtivo(Guid id, Ativo ativo)
    {
        if (id != ativo.Id)
        {
            return BadRequest("ID do ativo não confere");
        }

        if (!await _ativoRepository.ExistsAsync(id))
        {
            return NotFound("Ativo não encontrado");
        }

        // Validar dados
        var validationResult = await _validator.ValidateAsync(ativo);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var ativoAtualizado = await _ativoRepository.UpdateAsync(ativo);
        return Ok(ativoAtualizado);
    }

    /// <summary>
    /// Remove um ativo (marca como inativo)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAtivo(Guid id)
    {
        if (!await _ativoRepository.ExistsAsync(id))
        {
            return NotFound("Ativo não encontrado");
        }

        await _ativoRepository.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Importa ativos a partir de um arquivo JSON
    /// </summary>
    [HttpPost("import")]
    public async Task<ActionResult> ImportAtivos([FromBody] List<AtivoImportDto> ativosImport)
    {
        if (ativosImport == null || !ativosImport.Any())
        {
            return BadRequest("Lista de ativos não pode estar vazia");
        }

        var resultados = new List<object>();
        var erros = new List<string>();

        foreach (var ativoDto in ativosImport)
        {
            try
            {
                // Verificar se ticker já existe
                if (await _ativoRepository.ExistsByTickerAsync(ativoDto.Ticker))
                {
                    erros.Add($"Ticker {ativoDto.Ticker} já existe");
                    continue;
                }

                // Converter string para enum
                if (!Enum.TryParse<ClasseAtivo>(ativoDto.Classe, true, out var classe))
                {
                    erros.Add($"Classe inválida para {ativoDto.Ticker}: {ativoDto.Classe}");
                    continue;
                }

                var ativo = new Ativo
                {
                    Ticker = ativoDto.Ticker,
                    Nome = ativoDto.Nome,
                    Classe = classe,
                    Risco = ativoDto.Risco,
                    LiquidezDias = ativoDto.LiquidezDias,
                    IndiceReferencia = ativoDto.IndiceReferencia
                };

                // Validar
                var validationResult = await _validator.ValidateAsync(ativo);
                if (!validationResult.IsValid)
                {
                    erros.Add($"Erro de validação para {ativoDto.Ticker}: {string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))}");
                    continue;
                }

                var novoAtivo = await _ativoRepository.CreateAsync(ativo);
                resultados.Add(new { Success = true, Ticker = novoAtivo.Ticker, Id = novoAtivo.Id });
            }
            catch (Exception ex)
            {
                erros.Add($"Erro ao importar {ativoDto.Ticker}: {ex.Message}");
            }
        }

        return Ok(new
        {
            TotalProcessados = ativosImport.Count,
            Sucessos = resultados.Count,
            Erros = erros.Count,
            Resultados = resultados,
            ErrosDetalhes = erros
        });
    }
}
