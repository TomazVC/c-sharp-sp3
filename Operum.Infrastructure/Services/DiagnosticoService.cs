using Operum.Domain.Entities;
using Operum.Domain.Enums;
using Operum.Domain.Interfaces;
using System.Text.Json;

namespace Operum.Infrastructure.Services;

public class DiagnosticoService : IDiagnosticoService
{
    private readonly IClienteRepository _clienteRepository;

    public DiagnosticoService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Perfil> CalcularPerfilAsync(DiagnosticoRequest request)
    {
        // Algoritmo simples de scoring para determinação do perfil
        int score = 0;

        // Critério 1: Idade (peso 20%)
        if (request.IdadeInvestidor < 30) score += 3;
        else if (request.IdadeInvestidor < 50) score += 2;
        else score += 1;

        // Critério 2: Experiência em investimentos (peso 25%)
        score += request.ExperienciaInvestimentos;

        // Critério 3: Tolerância ao risco (peso 30%)
        score += request.ToleranciaRisco;

        // Critério 4: Horizonte temporal (peso 15%)
        if (request.HorizonteTemporal > 10) score += 3;
        else if (request.HorizonteTemporal > 5) score += 2;
        else score += 1;

        // Critério 5: Reserva de emergência (peso 10%)
        if (request.TemReservaMergencia) score += 2;
        else score += 0;

        // Determinar perfil baseado no score total
        return score switch
        {
            <= 8 => Perfil.Conservador,
            <= 14 => Perfil.Moderado,
            _ => Perfil.Agressivo
        };
    }

    public async Task<Objetivo> DeterminarObjetivoAsync(DiagnosticoRequest request)
    {
        // Determinar objetivo baseado no horizonte temporal
        return request.HorizonteTemporal switch
        {
            <= 2 => Objetivo.CurtoPrazo,
            <= 7 => Objetivo.MedioPrazo,
            _ => Objetivo.LongoPrazo
        };
    }

    public async Task<Cliente> AtualizarPerfilClienteAsync(Guid clienteId, DiagnosticoRequest request)
    {
        var cliente = await _clienteRepository.GetByIdAsync(clienteId);
        if (cliente == null)
            throw new ArgumentException("Cliente não encontrado", nameof(clienteId));

        var perfil = await CalcularPerfilAsync(request);
        var objetivo = await DeterminarObjetivoAsync(request);

        cliente.Perfil = perfil;
        cliente.Objetivo = objetivo;
        cliente.PreferenciasJson = JsonSerializer.Serialize(request);
        cliente.DataAtualizacao = DateTime.UtcNow;

        return await _clienteRepository.UpdateAsync(cliente);
    }
}
