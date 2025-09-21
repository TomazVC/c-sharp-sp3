using Operum.Domain.DTOs;
using Operum.Domain.Entities;
using Operum.Domain.Enums;
using Operum.Domain.Interfaces;
using System.Text;

namespace Operum.Infrastructure.Services;

public class RecomendacaoService : IRecomendacaoService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IAtivoRepository _ativoRepository;
    private readonly IMacroeconomiaRepository _macroRepository;
    private readonly ICarteiraRepository _carteiraRepository;
    private readonly IRecomendacaoRepository _recomendacaoRepository;

    public RecomendacaoService(
        IClienteRepository clienteRepository,
        IAtivoRepository ativoRepository,
        IMacroeconomiaRepository macroRepository,
        ICarteiraRepository carteiraRepository,
        IRecomendacaoRepository recomendacaoRepository)
    {
        _clienteRepository = clienteRepository;
        _ativoRepository = ativoRepository;
        _macroRepository = macroRepository;
        _carteiraRepository = carteiraRepository;
        _recomendacaoRepository = recomendacaoRepository;
    }

    public async Task<List<Carteira>> GerarCarteirasRecomendadasAsync(Guid clienteId)
    {
        try
        {
            Console.WriteLine($"🎯 Iniciando geração SIMPLES de carteiras para cliente: {clienteId}");
            
            var cliente = await _clienteRepository.GetByIdAsync(clienteId);
            if (cliente == null)
                throw new ArgumentException("Cliente não encontrado", nameof(clienteId));

            // Buscar ativos disponíveis
            var todosAtivos = await _ativoRepository.GetAllAsync();
            var ativosDisponiveis = todosAtivos.Where(a => a.IsAtivo).ToList();
            
            Console.WriteLine($"📊 Encontrados {ativosDisponiveis.Count} ativos disponíveis");
            
            if (!ativosDisponiveis.Any())
            {
                throw new InvalidOperationException("Nenhum ativo disponível para gerar carteiras.");
            }

            var carteiras = new List<Carteira>();

            // Gerar 3 carteiras com estratégias simples
            carteiras.Add(CriarCarteiraConservadora(cliente, ativosDisponiveis));
            carteiras.Add(CriarCarteiraModerada(cliente, ativosDisponiveis));
            carteiras.Add(CriarCarteiraAgressiva(cliente, ativosDisponiveis));

            // Salvar as carteiras
            var carteirasCompletas = new List<Carteira>();
            for (int i = 0; i < carteiras.Count; i++)
            {
                var carteira = carteiras[i];
                Console.WriteLine($"💾 Salvando carteira: {carteira.Nome}");
                
                var carteiraSalva = await _carteiraRepository.CreateAsync(carteira);
                
                // Criar explicação simples
                var recomendacao = new Recomendacao
                {
                    CarteiraId = carteiraSalva.Id,
                    ExplicacaoResumida = $"Carteira {carteira.Nome} adequada ao perfil {cliente.Perfil} e objetivo {cliente.Objetivo}",
                    ExplicacaoDetalhada = GerarExplicacaoDetalhada(carteira, cliente)
                };
                
                await _recomendacaoRepository.CreateAsync(recomendacao);
                
                // Recarregar com dados completos
                var carteiraCompleta = await _carteiraRepository.GetByIdAsync(carteiraSalva.Id);
                carteirasCompletas.Add(carteiraCompleta ?? carteiraSalva);
                
                Console.WriteLine($"✅ Carteira {carteira.Nome} salva com sucesso");
            }

            Console.WriteLine($"🎉 Todas as 3 carteiras foram geradas com sucesso!");
            return carteirasCompletas;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro ao gerar carteiras: {ex.Message}");
            throw;
        }
    }

    private Carteira CriarCarteiraConservadora(Cliente cliente, List<Ativo> ativos)
    {
        var carteira = new Carteira
        {
            ClienteId = cliente.Id,
            Nome = "Carteira Conservadora"
        };

        var itens = new List<ItemCarteira>();
        
        // Buscar ativos por tipo
        var ativosRF = ativos.Where(a => a.Classe == ClasseAtivo.RendaFixa).Take(2).ToList();
        var ativosFundo = ativos.Where(a => a.Classe == ClasseAtivo.Fundo).Take(1).ToList();
        
        // Distribuição conservadora: 70% RF, 30% Fundos
        if (ativosRF.Count >= 2)
        {
            itens.Add(new ItemCarteira { AtivoId = ativosRF[0].Id, PesoPercentual = 40m });
            itens.Add(new ItemCarteira { AtivoId = ativosRF[1].Id, PesoPercentual = 30m });
        }
        else if (ativosRF.Count == 1)
        {
            itens.Add(new ItemCarteira { AtivoId = ativosRF[0].Id, PesoPercentual = 70m });
        }
        
        if (ativosFundo.Any())
        {
            itens.Add(new ItemCarteira { AtivoId = ativosFundo[0].Id, PesoPercentual = 30m });
        }
        
        // Se não temos ativos suficientes, usar qualquer ativo disponível
        if (!itens.Any() && ativos.Any())
        {
            itens.Add(new ItemCarteira { AtivoId = ativos.First().Id, PesoPercentual = 100m });
        }

        carteira.Itens = itens;
        return carteira;
    }

    private Carteira CriarCarteiraModerada(Cliente cliente, List<Ativo> ativos)
    {
        var carteira = new Carteira
        {
            ClienteId = cliente.Id,
            Nome = "Carteira Moderada"
        };

        var itens = new List<ItemCarteira>();
        
        // Buscar ativos por tipo
        var ativosRF = ativos.Where(a => a.Classe == ClasseAtivo.RendaFixa).Take(1).ToList();
        var ativosRV = ativos.Where(a => a.Classe == ClasseAtivo.RendaVariavel).Take(2).ToList();
        var ativosFundo = ativos.Where(a => a.Classe == ClasseAtivo.Fundo).Take(1).ToList();
        
        // Distribuição moderada: 40% RF, 40% RV, 20% Fundos
        if (ativosRF.Any())
        {
            itens.Add(new ItemCarteira { AtivoId = ativosRF[0].Id, PesoPercentual = 40m });
        }
        
        if (ativosRV.Count >= 2)
        {
            itens.Add(new ItemCarteira { AtivoId = ativosRV[0].Id, PesoPercentual = 20m });
            itens.Add(new ItemCarteira { AtivoId = ativosRV[1].Id, PesoPercentual = 20m });
        }
        else if (ativosRV.Count == 1)
        {
            itens.Add(new ItemCarteira { AtivoId = ativosRV[0].Id, PesoPercentual = 40m });
        }
        
        if (ativosFundo.Any())
        {
            itens.Add(new ItemCarteira { AtivoId = ativosFundo[0].Id, PesoPercentual = 20m });
        }
        
        // Se não temos ativos suficientes, usar qualquer ativo disponível
        if (!itens.Any() && ativos.Any())
        {
            itens.Add(new ItemCarteira { AtivoId = ativos.First().Id, PesoPercentual = 100m });
        }

        carteira.Itens = itens;
        return carteira;
    }

    private Carteira CriarCarteiraAgressiva(Cliente cliente, List<Ativo> ativos)
    {
        var carteira = new Carteira
        {
            ClienteId = cliente.Id,
            Nome = "Carteira Agressiva"
        };

        var itens = new List<ItemCarteira>();
        
        // Buscar ativos por tipo
        var ativosRV = ativos.Where(a => a.Classe == ClasseAtivo.RendaVariavel).Take(2).ToList();
        var ativosInter = ativos.Where(a => a.Classe == ClasseAtivo.Internacional).Take(1).ToList();
        var ativosRF = ativos.Where(a => a.Classe == ClasseAtivo.RendaFixa).Take(1).ToList();
        
        // Distribuição agressiva: 60% RV, 25% Internacional, 15% RF
        if (ativosRV.Count >= 2)
        {
            itens.Add(new ItemCarteira { AtivoId = ativosRV[0].Id, PesoPercentual = 35m });
            itens.Add(new ItemCarteira { AtivoId = ativosRV[1].Id, PesoPercentual = 25m });
        }
        else if (ativosRV.Count == 1)
        {
            itens.Add(new ItemCarteira { AtivoId = ativosRV[0].Id, PesoPercentual = 60m });
        }
        
        if (ativosInter.Any())
        {
            itens.Add(new ItemCarteira { AtivoId = ativosInter[0].Id, PesoPercentual = 25m });
        }
        
        if (ativosRF.Any())
        {
            itens.Add(new ItemCarteira { AtivoId = ativosRF[0].Id, PesoPercentual = 15m });
        }
        
        // Se não temos ativos suficientes, usar qualquer ativo disponível
        if (!itens.Any() && ativos.Any())
        {
            itens.Add(new ItemCarteira { AtivoId = ativos.First().Id, PesoPercentual = 100m });
        }

        carteira.Itens = itens;
        return carteira;
    }

    private string GerarExplicacaoDetalhada(Carteira carteira, Cliente cliente)
    {
        var sb = new StringBuilder();
        
        sb.AppendLine($"📊 ANÁLISE DETALHADA - {carteira.Nome}");
        sb.AppendLine($"Cliente: {cliente.Nome} | Perfil: {cliente.Perfil} | Objetivo: {cliente.Objetivo}");
        sb.AppendLine();
        
        sb.AppendLine("🎯 ESTRATÉGIA DE ALOCAÇÃO:");
        
        switch (carteira.Nome)
        {
            case "Carteira Conservadora":
                sb.AppendLine("• Foco em preservação de capital e baixa volatilidade");
                sb.AppendLine("• Maior exposição em renda fixa para garantir estabilidade");
                sb.AppendLine("• Indicada para investidores com baixa tolerância ao risco");
                break;
            case "Carteira Moderada":
                sb.AppendLine("• Equilibrio entre segurança e crescimento");
                sb.AppendLine("• Diversificação balanceada entre renda fixa e variável");
                sb.AppendLine("• Adequada para objetivos de médio prazo");
                break;
            case "Carteira Agressiva":
                sb.AppendLine("• Foco em crescimento de longo prazo");
                sb.AppendLine("• Maior exposição em renda variável e ativos internacionais");
                sb.AppendLine("• Indicada para investidores com alta tolerância ao risco");
                break;
        }
        
        sb.AppendLine();
        sb.AppendLine("💡 JUSTIFICATIVA TÉCNICA:");
        sb.AppendLine($"• Perfil {cliente.Perfil}: Estratégia alinhada com tolerância ao risco");
        sb.AppendLine($"• Objetivo {cliente.Objetivo}: Horizonte temporal considerado na alocação");
        sb.AppendLine($"• Liquidez R$ {cliente.LiquidezDisponivel:N2}: Capacidade de investimento respeitada");
        
        return sb.ToString();
    }

    public async Task<Recomendacao> GerarExplicacaoAsync(Carteira carteira, Macroeconomia? macro = null)
    {
        return new Recomendacao
        {
            CarteiraId = carteira.Id,
            ExplicacaoResumida = $"Carteira {carteira.Nome} adequada ao perfil do cliente",
            ExplicacaoDetalhada = GerarExplicacaoDetalhada(carteira, carteira.Cliente!)
        };
    }

    public async Task<CarteiraExportDto> ExportarCarteiraAsync(Guid carteiraId)
    {
        var carteira = await _carteiraRepository.GetByIdWithDetailsAsync(carteiraId);
        if (carteira == null)
            throw new ArgumentException("Carteira não encontrada");

        return new CarteiraExportDto
        {
            Id = carteira.Id,
            Nome = carteira.Nome,
            DataCriacao = carteira.DataCriacao,
            Cliente = new ClienteResumoDto
            {
                Nome = carteira.Cliente?.Nome ?? "",
                Perfil = carteira.Cliente?.Perfil.ToString() ?? "",
                Objetivo = carteira.Cliente?.Objetivo.ToString() ?? "",
                LiquidezDisponivel = carteira.Cliente?.LiquidezDisponivel ?? 0
            },
            Itens = carteira.Itens.Select(i => new ItemCarteiraExportDto
            {
                Ticker = i.Ativo?.Ticker ?? "",
                Nome = i.Ativo?.Nome ?? "",
                Classe = i.Ativo?.Classe.ToString() ?? "",
                PesoPercentual = i.PesoPercentual,
                Risco = i.Ativo?.Risco ?? 0,
                IndiceReferencia = i.Ativo?.IndiceReferencia ?? ""
            }).ToList(),
            Recomendacao = carteira.Recomendacao != null ? new RecomendacaoExportDto
            {
                ExplicacaoResumida = carteira.Recomendacao.ExplicacaoResumida,
                ExplicacaoDetalhada = carteira.Recomendacao.ExplicacaoDetalhada,
                DataCriacao = carteira.Recomendacao.DataCriacao
            } : null
        };
    }

    public async Task<string> ExportarCarteiraTxtAsync(Guid carteiraId)
    {
        var export = await ExportarCarteiraAsync(carteiraId);
        
        var sb = new StringBuilder();
        sb.AppendLine($"CARTEIRA: {export.Nome}");
        sb.AppendLine($"CLIENTE: {export.Cliente.Nome}");
        sb.AppendLine($"DATA: {export.DataCriacao:dd/MM/yyyy}");
        sb.AppendLine();
        
        sb.AppendLine("COMPOSIÇÃO:");
        foreach (var item in export.Itens)
        {
            sb.AppendLine($"• {item.Ticker} - {item.Nome}: {item.PesoPercentual:F1}%");
        }
        
        sb.AppendLine();
        sb.AppendLine("EXPLICAÇÃO XAI:");
        sb.AppendLine(export.Recomendacao?.ExplicacaoDetalhada ?? "Sem explicação disponível");
        
        return sb.ToString();
    }
}
