using Microsoft.AspNetCore.Mvc;
using Operum.Domain.Entities;
using Operum.Domain.Interfaces;
using Operum.Domain.DTOs;
using System.Globalization;

namespace Operum.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MacroeconomiaController : ControllerBase
{
    private readonly IMacroeconomiaRepository _macroRepository;

    public MacroeconomiaController(IMacroeconomiaRepository macroRepository)
    {
        _macroRepository = macroRepository;
    }

    /// <summary>
    /// Retorna todos os dados macroeconômicos
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Macroeconomia>>> GetMacroeconomias()
    {
        var macros = await _macroRepository.GetAllAsync();
        return Ok(macros);
    }

    /// <summary>
    /// Retorna dados macroeconômicos mais recentes
    /// </summary>
    [HttpGet("latest")]
    public async Task<ActionResult<Macroeconomia>> GetLatestMacroeconomia()
    {
        var macro = await _macroRepository.GetLatestAsync();
        if (macro == null)
        {
            return NotFound("Nenhum dado macroeconômico encontrado");
        }
        return Ok(macro);
    }

    /// <summary>
    /// Retorna dados macroeconômicos por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Macroeconomia>> GetMacroeconomia(Guid id)
    {
        var macro = await _macroRepository.GetByIdAsync(id);
        if (macro == null)
        {
            return NotFound("Dados macroeconômicos não encontrados");
        }
        return Ok(macro);
    }

    /// <summary>
    /// Retorna dados macroeconômicos por data
    /// </summary>
    [HttpGet("data/{data}")]
    public async Task<ActionResult<Macroeconomia>> GetMacroeconomiaByData(string data)
    {
        if (!DateOnly.TryParseExact(data, "yyyy-MM-dd", out var dataRef))
        {
            return BadRequest("Formato de data inválido. Use yyyy-MM-dd");
        }

        var macro = await _macroRepository.GetByDataAsync(dataRef);
        if (macro == null)
        {
            return NotFound("Dados macroeconômicos não encontrados para esta data");
        }
        return Ok(macro);
    }

    /// <summary>
    /// Cria novos dados macroeconômicos
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Macroeconomia>> CreateMacroeconomia(Macroeconomia macro)
    {
        // Verificar se já existem dados para esta data
        if (await _macroRepository.ExistsByDataAsync(macro.DataRef))
        {
            return Conflict("Já existem dados macroeconômicos para esta data");
        }

        var novaMacro = await _macroRepository.CreateAsync(macro);
        return CreatedAtAction(nameof(GetMacroeconomia), new { id = novaMacro.Id }, novaMacro);
    }

    /// <summary>
    /// Atualiza dados macroeconômicos existentes
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Macroeconomia>> UpdateMacroeconomia(Guid id, Macroeconomia macro)
    {
        if (id != macro.Id)
        {
            return BadRequest("ID dos dados macroeconômicos não confere");
        }

        if (!await _macroRepository.ExistsAsync(id))
        {
            return NotFound("Dados macroeconômicos não encontrados");
        }

        var macroAtualizada = await _macroRepository.UpdateAsync(macro);
        return Ok(macroAtualizada);
    }

    /// <summary>
    /// Remove dados macroeconômicos
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMacroeconomia(Guid id)
    {
        if (!await _macroRepository.ExistsAsync(id))
        {
            return NotFound("Dados macroeconômicos não encontrados");
        }

        await _macroRepository.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Importa dados macroeconômicos a partir de um arquivo JSON
    /// </summary>
    [HttpPost("import")]
    public async Task<ActionResult> ImportMacroeconomias([FromBody] List<MacroImportDto> macrosImport)
    {
        if (macrosImport == null || !macrosImport.Any())
        {
            return BadRequest("Lista de dados macroeconômicos não pode estar vazia");
        }

        var resultados = new List<object>();
        var erros = new List<string>();

        foreach (var macroDto in macrosImport)
        {
            try
            {
                // Converter string para DateOnly
                if (!DateOnly.TryParseExact(macroDto.DataRef, "yyyy-MM-dd", out var dataRef))
                {
                    erros.Add($"Formato de data inválido: {macroDto.DataRef}. Use yyyy-MM-dd");
                    continue;
                }

                // Verificar se já existem dados para esta data
                if (await _macroRepository.ExistsByDataAsync(dataRef))
                {
                    erros.Add($"Já existem dados para a data {macroDto.DataRef}");
                    continue;
                }

                var macro = new Macroeconomia
                {
                    DataRef = dataRef,
                    Selic = macroDto.Selic,
                    Ipca = macroDto.Ipca,
                    Cambio = macroDto.Cambio,
                    Observacao = macroDto.Observacao
                };

                var novaMacro = await _macroRepository.CreateAsync(macro);
                resultados.Add(new { Success = true, Data = novaMacro.DataRef.ToString("yyyy-MM-dd"), Id = novaMacro.Id });
            }
            catch (Exception ex)
            {
                erros.Add($"Erro ao importar dados da data {macroDto.DataRef}: {ex.Message}");
            }
        }

        return Ok(new
        {
            TotalProcessados = macrosImport.Count,
            Sucessos = resultados.Count,
            Erros = erros.Count,
            Resultados = resultados,
            ErrosDetalhes = erros
        });
    }
}
