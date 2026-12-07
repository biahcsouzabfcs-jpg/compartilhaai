using Compartilhaai.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Compartilhaai.Api.Data.Contexts;

public class DatabaseContext : DbContext
{
    public virtual DbSet<EquipamentoModel> Equipamentos { get; set; }
    public virtual DbSet<PontoColetaModel> PontosColeta { get; set; }
    public virtual DbSet<DescarteModel> Descartes { get; set; }
    public virtual DbSet<InspecaoModel> Inspecoes { get; set; }
    public virtual DbSet<NotificacaoModel> Notificacoes { get; set; }

    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
    }

    protected DatabaseContext()
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Equipamento
        modelBuilder.Entity<EquipamentoModel>(entity =>
        {
            entity.ToTable("TB_COMPARTILHAAI_EQUIPAMENTOS");
            entity.HasKey(e => e.EquipamentoId);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Categoria).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NumeroSerie).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.NumeroSerie).IsUnique();
            entity.Property(e => e.EstadoConservacao).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DataCadastro).HasColumnType("DATE");
        });

        // Ponto de Coleta
        modelBuilder.Entity<PontoColetaModel>(entity =>
        {
            entity.ToTable("TB_COMPARTILHAAI_PONTOS_COLETA");
            entity.HasKey(p => p.PontoColetaId);
            entity.Property(p => p.Nome).IsRequired().HasMaxLength(150);
            entity.Property(p => p.Endereco).IsRequired().HasMaxLength(250);
            entity.Property(p => p.Cidade).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Estado).IsRequired().HasMaxLength(2);
            entity.Property(p => p.Cep).IsRequired().HasMaxLength(20);
            entity.Property(p => p.HorarioFuncionamento).HasMaxLength(100);
            entity.Property(p => p.Ativo).HasConversion<int>(); // Oracle NUMBER(1)
        });

        // Descarte (Relacionamento N:1 com Equipamento e PontoColeta)
        modelBuilder.Entity<DescarteModel>(entity =>
        {
            entity.ToTable("TB_COMPARTILHAAI_DESCARTES");
            entity.HasKey(d => d.DescarteId);
            entity.Property(d => d.DataDescarte).HasColumnType("DATE");
            entity.Property(d => d.Status).IsRequired().HasMaxLength(50);
            entity.Property(d => d.Observacao).HasMaxLength(500);
            entity.Property(d => d.PesoEstimadoKg).HasColumnType("NUMBER(10,2)");

            entity.HasOne(d => d.Equipamento)
                .WithMany(e => e.Descartes)
                .HasForeignKey(d => d.EquipamentoId)
                .IsRequired();

            entity.HasOne(d => d.PontoColeta)
                .WithMany(p => p.Descartes)
                .HasForeignKey(d => d.PontoColetaId)
                .IsRequired();
        });

        // Inspeção (Relacionamento N:1 com Equipamento)
        modelBuilder.Entity<InspecaoModel>(entity =>
        {
            entity.ToTable("TB_COMPARTILHAAI_INSPECOES");
            entity.HasKey(i => i.InspecaoId);
            entity.Property(i => i.ResponsavelTecnico).IsRequired().HasMaxLength(150);
            entity.Property(i => i.Resultado).IsRequired().HasMaxLength(50);
            entity.Property(i => i.LaudoTecnico).HasMaxLength(500);
            entity.Property(i => i.DataInspecao).HasColumnType("DATE");

            entity.HasOne(i => i.Equipamento)
                .WithMany(e => e.Inspecoes)
                .HasForeignKey(i => i.EquipamentoId)
                .IsRequired();
        });

        // Notificação
        modelBuilder.Entity<NotificacaoModel>(entity =>
        {
            entity.ToTable("TB_COMPARTILHAAI_NOTIFICACOES");
            entity.HasKey(n => n.NotificacaoId);
            entity.Property(n => n.DestinatarioEmail).IsRequired().HasMaxLength(150);
            entity.Property(n => n.Titulo).IsRequired().HasMaxLength(150);
            entity.Property(n => n.Mensagem).IsRequired().HasMaxLength(500);
            entity.Property(n => n.Lida).HasConversion<int>(); // Oracle NUMBER(1)
            entity.Property(n => n.DataEnvio).HasColumnType("DATE");
        });
    }
}