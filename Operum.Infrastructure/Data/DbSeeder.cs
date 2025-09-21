using Microsoft.EntityFrameworkCore;
using Operum.Domain.Entities;
using Operum.Domain.Enums;

namespace Operum.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(OperumDbContext context)
    {
        try
        {
            Console.WriteLine("🌱 Iniciando seed do banco de dados...");

            // Seed Ativos (verifica cada ticker individualmente)
            var tickersDesejados = new[]
            {
                ("CDBXP", "CDB Pós CDI XP", ClasseAtivo.RendaFixa, 10, 1, "CDI"),
                ("IPCA2035", "Tesouro IPCA+ 2035", ClasseAtivo.RendaFixa, 20, 1, "IPCA"),
                ("PETR4", "Petrobras ON", ClasseAtivo.RendaVariavel, 70, 0, "IBOVESPA"),
                ("VALE3", "Vale ON", ClasseAtivo.RendaVariavel, 75, 0, "IBOVESPA"),
                ("BOVA11", "iShares Ibovespa", ClasseAtivo.Fundo, 65, 0, "IBOVESPA"),
                ("HASH11", "ETF Nasdaq", ClasseAtivo.Internacional, 80, 0, "NASDAQ"),
                ("SELIC", "Tesouro Selic", ClasseAtivo.RendaFixa, 5, 1, "SELIC"),
                ("REIT11", "FII Tijuca", ClasseAtivo.Fundo, 50, 1, "IFIX")
            };

            var ativosParaAdicionar = new List<Ativo>();
            
            foreach (var (ticker, nome, classe, risco, liquidez, indice) in tickersDesejados)
            {
                var ativoExistente = await context.Ativos.FirstOrDefaultAsync(a => a.Ticker == ticker);
                if (ativoExistente == null)
                {
                    ativosParaAdicionar.Add(new Ativo
                    {
                        Ticker = ticker,
                        Nome = nome,
                        Classe = classe,
                        Risco = risco,
                        LiquidezDias = liquidez,
                        IndiceReferencia = indice
                    });
                }
            }

            if (ativosParaAdicionar.Any())
            {
                await context.Ativos.AddRangeAsync(ativosParaAdicionar);
                Console.WriteLine($"✅ Adicionando {ativosParaAdicionar.Count} novos ativos");
            }
            else
            {
                Console.WriteLine("ℹ️  Todos os ativos já existem no banco");
            }

            // Seed Macroeconomia
            var macroCount = await context.Macroeconomias.CountAsync();
            if (macroCount == 0)
            {
                var macro = new Macroeconomia
                {
                    DataRef = DateOnly.FromDateTime(DateTime.Today),
                    Selic = 10.75m,
                    Ipca = 4.62m,
                    Cambio = 5.42m,
                    Observacao = "Cenário base para demonstração - SELIC em 10,75%, IPCA em 4,62%"
                };

                await context.Macroeconomias.AddAsync(macro);
                Console.WriteLine("✅ Adicionando dados macroeconômicos");
            }
            else
            {
                Console.WriteLine("ℹ️  Dados macroeconômicos já existem");
            }

            await context.SaveChangesAsync();
            
            var totalAtivos = await context.Ativos.CountAsync();
            Console.WriteLine($"🎯 Seed concluído! Total de ativos no banco: {totalAtivos}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro no seed: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            // Não relança a exceção para não quebrar a aplicação
        }
    }
}
