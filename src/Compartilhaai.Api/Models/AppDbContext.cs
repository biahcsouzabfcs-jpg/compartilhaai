using Compartilhaai.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Compartilhaai.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
    public DbSet<PontoColeta> PontosColeta => Set<PontoColeta>();
    public DbSet<Descarte> Descartes => Set<Descarte>();
    public DbSet<Inspecao> Inspecoes => Set<Inspecao>();
    public DbSet<Notificacao> Notificacoes => Set<Notificacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // No Oracle, booleanos são mapeados como NUMBER(1) para evitar problemas de compatibilidade
        modelBuilder.Entity<PontoColeta>()
            .Property(p => p.Ativo)
            .HasConversion<int>();

        modelBuilder.Entity<Notificacao>()
            .Property(n => n.Lida)
            .HasConversion<int>();
    }
}