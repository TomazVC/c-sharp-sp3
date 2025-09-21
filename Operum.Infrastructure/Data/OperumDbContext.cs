using Microsoft.EntityFrameworkCore;
using Operum.Domain.Entities;
using Operum.Domain.Enums;

namespace Operum.Infrastructure.Data;

public class OperumDbContext : DbContext
{
    public OperumDbContext(DbContextOptions<OperumDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Ativo> Ativos { get; set; }
    public DbSet<Macroeconomia> Macroeconomias { get; set; }
    public DbSet<Carteira> Carteiras { get; set; }
    public DbSet<ItemCarteira> ItensCarteira { get; set; }
    public DbSet<Recomendacao> Recomendacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração da entidade Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Cpf).IsRequired().HasMaxLength(14);
            entity.Property(e => e.LiquidezDisponivel).HasPrecision(18, 2);
            entity.Property(e => e.Perfil).HasConversion<int>();
            entity.Property(e => e.Objetivo).HasConversion<int>();
            entity.Property(e => e.PreferenciasJson).HasColumnType("TEXT").IsRequired(false);
            
            entity.HasIndex(e => e.Cpf).IsUnique();
        });

        // Configuração da entidade Ativo
        modelBuilder.Entity<Ativo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Ticker).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Classe).HasConversion<int>();
            entity.Property(e => e.IndiceReferencia).IsRequired().HasMaxLength(50);
            
            entity.HasIndex(e => e.Ticker).IsUnique();
        });

        // Configuração da entidade Macroeconomia
        modelBuilder.Entity<Macroeconomia>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Selic).HasPrecision(8, 4);
            entity.Property(e => e.Ipca).HasPrecision(8, 4);
            entity.Property(e => e.Cambio).HasPrecision(10, 4);
            entity.Property(e => e.Observacao).HasMaxLength(500);
            
            entity.HasIndex(e => e.DataRef).IsUnique();
        });

        // Configuração da entidade Carteira
        modelBuilder.Entity<Carteira>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            
            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Carteiras)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuração da entidade ItemCarteira
        modelBuilder.Entity<ItemCarteira>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PesoPercentual).HasPrecision(5, 2);
            
            entity.HasOne(e => e.Carteira)
                .WithMany(c => c.Itens)
                .HasForeignKey(e => e.CarteiraId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Ativo)
                .WithMany(a => a.ItensCarteira)
                .HasForeignKey(e => e.AtivoId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasIndex(e => new { e.CarteiraId, e.AtivoId }).IsUnique();
        });

        // Configuração da entidade Recomendacao
        modelBuilder.Entity<Recomendacao>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ExplicacaoResumida).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ExplicacaoDetalhada).HasColumnType("TEXT");
            
            entity.HasOne(e => e.Carteira)
                .WithOne(c => c.Recomendacao)
                .HasForeignKey<Recomendacao>(e => e.CarteiraId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
