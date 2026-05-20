using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.Views;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    { }

    // ── Core ──────────────────────────────────────────────────────────────────

    public DbSet<Secretaria> Secretarias { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<LogAcesso> LogsAcesso { get; set; }

    // ── Pessoas ───────────────────────────────────────────────────────────────

    public DbSet<Endereco> Enderecos { get; set; }
    public DbSet<Pessoa> Pessoas { get; set; }
    public DbSet<Colaborador> Colaboradores { get; set; }
    public DbSet<Cidadao> Cidadaos { get; set; }

    // ── Instituições ──────────────────────────────────────────────────────────

    public DbSet<TipoInstituicao> TiposInstituicao { get; set; }
    public DbSet<Instituicao> Instituicoes { get; set; }
    public DbSet<InstituicaoSecretaria> InstituicoesSecretarias { get; set; }

    // ── Financeiro ────────────────────────────────────────────────────────────

    public DbSet<Despesa> Despesas { get; set; }
    public DbSet<Receita> Receitas { get; set; }
    public DbSet<Orcamento> Orcamentos { get; set; }
    public DbSet<Contrato> Contratos { get; set; }

    // ── Setores ───────────────────────────────────────────────────────────────

    public DbSet<AtendimentoSaude> AtendimentosSaude { get; set; }
    public DbSet<Matricula> Matriculas { get; set; }
    public DbSet<Beneficio> Beneficios { get; set; }

    // ── Analytics ─────────────────────────────────────────────────────────────

    public DbSet<GastoMensal> GastosMensais { get; set; }
    public DbSet<AnomaliaGasto> AnomaliasGastos { get; set; }

    // Dashboard views
    public DbSet<DashboardResumoGeralView> DashboardResumoGeral => Set<DashboardResumoGeralView>();
    public DbSet<FinanceiroPorSecretariaView> FinanceiroPorSecretaria => Set<FinanceiroPorSecretariaView>();
    public DbSet<PessoasDashboardView> PessoasDashboard => Set<PessoasDashboardView>();
    public DbSet<ColaboradorPorSecretariaView> ColaboradoresPorSecretaria => Set<ColaboradorPorSecretariaView>();
    public DbSet<CidadaoPorSituacaoView> CidadaosPorSituacao => Set<CidadaoPorSituacaoView>();
    public DbSet<InstituicoesDashboardView> InstituicoesDashboard => Set<InstituicoesDashboardView>();
    public DbSet<InstituicaoPorTipoView> InstituicoesPorTipo => Set<InstituicaoPorTipoView>();
    public DbSet<AlertaOrcamentoView> AlertasOrcamento => Set<AlertaOrcamentoView>();

    // ============================
    // 🔧 CONFIGURAÇÃO (Fluent API)
    // ============================

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Secretaria ──────────────────────────────────────────────────────
        modelBuilder.Entity<Secretaria>(e =>
        {
            e.HasIndex(s => s.Codigo).IsUnique();
        });

        // ── Pessoa ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Pessoa>(e =>
        {
            e.HasIndex(p => p.Cpf).IsUnique();

            e.Property(p => p.TipoPessoa)
             .HasConversion<string>();

            e.HasOne(p => p.Endereco)
             .WithMany(en => en.Pessoas)
             .HasForeignKey(p => p.EnderecoId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ── Colaborador ─────────────────────────────────────────────────────
        modelBuilder.Entity<Colaborador>(e =>
        {
            e.HasIndex(c => new { c.SecretariaId, c.Ativo })
             .HasDatabaseName("ix_colaboradores_secretaria_ativo");

            e.HasOne(c => c.Pessoa)
             .WithOne(p => p.Colaborador)
             .HasForeignKey<Colaborador>(c => c.PessoaId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(c => c.Secretaria)
             .WithMany(s => s.Colaboradores)
             .HasForeignKey(c => c.SecretariaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Cidadão ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Cidadao>(e =>
        {
            e.HasIndex(c => c.Nis).IsUnique();
            e.HasIndex(c => c.SusNumero).IsUnique();
            e.HasIndex(c => c.Situacao)
             .HasDatabaseName("ix_cidadaos_situacao");

            e.HasOne(c => c.Pessoa)
             .WithOne(p => p.Cidadao)
             .HasForeignKey<Cidadao>(c => c.PessoaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Instituição ─────────────────────────────────────────────────────
        modelBuilder.Entity<Instituicao>(e =>
        {
            e.HasIndex(i => i.Cnpj).IsUnique();

            e.HasOne(i => i.Tipo)
             .WithMany(t => t.Instituicoes)
             .HasForeignKey(i => i.TipoId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(i => i.Endereco)
             .WithMany(en => en.Instituicoes)
             .HasForeignKey(i => i.EnderecoId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ── InstituicaoSecretaria (junção) ──────────────────────────────────
        modelBuilder.Entity<InstituicaoSecretaria>(e =>
        {
            e.HasIndex(x => new { x.InstituicaoId, x.SecretariaId })
             .IsUnique()
             .HasDatabaseName("uq_inst_sec");

            e.HasIndex(x => new { x.SecretariaId, x.Ativo })
             .HasDatabaseName("ix_inst_sec_secretaria_ativo");

            e.HasOne(x => x.Instituicao)
             .WithMany(i => i.InstituicoesSecretarias)
             .HasForeignKey(x => x.InstituicaoId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Secretaria)
             .WithMany(s => s.InstituicoesSecretarias)
             .HasForeignKey(x => x.SecretariaId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Despesa ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Despesa>(e =>
        {
            e.HasIndex(d => new { d.SecretariaId, d.Data })
             .HasDatabaseName("ix_despesas_secretaria_data");

            e.HasIndex(d => d.CategoriaId)
             .HasDatabaseName("ix_despesas_categoria");

            e.HasIndex(d => d.InstituicaoId)
             .HasDatabaseName("ix_despesas_instituicao");

            e.HasOne(d => d.Secretaria)
             .WithMany(s => s.Despesas)
             .HasForeignKey(d => d.SecretariaId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(d => d.Categoria)
             .WithMany(c => c.Despesas)
             .HasForeignKey(d => d.CategoriaId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(d => d.Instituicao)
             .WithMany(i => i.Despesas)
             .HasForeignKey(d => d.InstituicaoId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ── Receita ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Receita>(e =>
        {
            e.HasIndex(r => new { r.SecretariaId, r.Data })
             .HasDatabaseName("ix_receitas_secretaria_data");

            e.HasOne(r => r.Secretaria)
             .WithMany(s => s.Receitas)
             .HasForeignKey(r => r.SecretariaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Orçamento ───────────────────────────────────────────────────────
        modelBuilder.Entity<Orcamento>(e =>
        {
            e.HasIndex(o => new { o.SecretariaId, o.Ano })
             .IsUnique()
             .HasDatabaseName("uq_orc_sec_ano");

            e.HasOne(o => o.Secretaria)
             .WithMany(s => s.Orcamentos)
             .HasForeignKey(o => o.SecretariaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Contrato ────────────────────────────────────────────────────────
        modelBuilder.Entity<Contrato>(e =>
        {
            e.HasIndex(c => new { c.SecretariaId, c.DataInicio })
             .HasDatabaseName("ix_contratos_secretaria_data_inicio");

            e.HasIndex(c => c.InstituicaoId)
             .HasDatabaseName("ix_contratos_instituicao");

            e.HasOne(c => c.Secretaria)
             .WithMany(s => s.Contratos)
             .HasForeignKey(c => c.SecretariaId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(c => c.Instituicao)
             .WithMany(i => i.Contratos)
             .HasForeignKey(c => c.InstituicaoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── AtendimentoSaude ────────────────────────────────────────────────
        modelBuilder.Entity<AtendimentoSaude>(e =>
        {
            e.HasIndex(a => new { a.CidadaoId, a.Data })
             .HasDatabaseName("ix_atendimentos_cidadao_data");

            e.HasOne(a => a.Cidadao)
             .WithMany(c => c.AtendimentosSaude)
             .HasForeignKey(a => a.CidadaoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Matrícula ───────────────────────────────────────────────────────
        modelBuilder.Entity<Matricula>(e =>
        {
            e.HasIndex(m => new { m.CidadaoId, m.Ano })
             .HasDatabaseName("ix_matriculas_cidadao_ano");

            e.HasOne(m => m.Cidadao)
             .WithMany(c => c.Matriculas)
             .HasForeignKey(m => m.CidadaoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Benefício ───────────────────────────────────────────────────────
        modelBuilder.Entity<Beneficio>(e =>
        {
            e.HasIndex(b => new { b.CidadaoId, b.DataInicio })
             .HasDatabaseName("ix_beneficios_cidadao_data_inicio");

            e.HasIndex(b => b.DataFim)
             .HasDatabaseName("ix_beneficios_data_fim");

            e.HasOne(b => b.Cidadao)
             .WithMany(c => c.Beneficios)
             .HasForeignKey(b => b.CidadaoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── GastoMensal (chave composta) ────────────────────────────────────
        modelBuilder.Entity<GastoMensal>(e =>
        {
            e.HasKey(g => new { g.SecretariaId, g.Ano, g.Mes });

            e.HasIndex(g => new { g.Ano, g.Mes })
             .HasDatabaseName("ix_gastos_mensais_ano_mes");

            e.HasOne(g => g.Secretaria)
             .WithMany(s => s.GastosMensais)
             .HasForeignKey(g => g.SecretariaId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── AnomaliaGasto ───────────────────────────────────────────────────
        modelBuilder.Entity<AnomaliaGasto>(e =>
        {
            e.HasIndex(a => new { a.SecretariaId, a.Data })
             .HasDatabaseName("ix_anomalias_secretaria_data");

            e.HasOne(a => a.Secretaria)
             .WithMany(s => s.AnomaliasGastos)
             .HasForeignKey(a => a.SecretariaId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DashboardResumoGeralView>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_dashboard_resumo_geral");
        });

        modelBuilder.Entity<FinanceiroPorSecretariaView>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_financeiro_por_secretaria");
        });

        modelBuilder.Entity<PessoasDashboardView>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_dashboard_pessoas");
        });

        modelBuilder.Entity<ColaboradorPorSecretariaView>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_colaboradores_por_secretaria");
        });

        modelBuilder.Entity<CidadaoPorSituacaoView>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_cidadaos_por_situacao");
        });

        modelBuilder.Entity<InstituicoesDashboardView>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_dashboard_instituicoes");
        });

        modelBuilder.Entity<InstituicaoPorTipoView>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_instituicoes_por_tipo");
        });

        modelBuilder.Entity<AlertaOrcamentoView>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_alertas_orcamento");
        });
    }
}
