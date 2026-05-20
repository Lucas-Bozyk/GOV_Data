using Microsoft.EntityFrameworkCore;

namespace SecretariasApi.Services;

public class DashboardService
{
    private readonly AppDbContext _db;
    public DashboardService(AppDbContext db) => _db = db;

    public async Task<object> GetResumoGeral()
        => await _db.DashboardResumoGeral.FirstAsync();

    public async Task<object> GetFinanceiro()
    {
        var porSecretaria = await _db.FinanceiroPorSecretaria
            .OrderByDescending(x => x.TotalDespesas)
            .ToListAsync();

        return new
        {
            TotalDespesas = porSecretaria.Sum(x => x.TotalDespesas),
            TotalReceitas = porSecretaria.Sum(x => x.TotalReceitas),
            Saldo = porSecretaria.Sum(x => x.Saldo),
            PorSecretaria = porSecretaria
        };
    }

    public async Task<object> GetPessoas()
    {
        var resumo = await _db.PessoasDashboard.FirstAsync();

        var colaboradoresPorSecretaria = await _db.ColaboradoresPorSecretaria
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        var cidadaosPorSituacao = await _db.CidadaosPorSituacao
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        return new
        {
            resumo.TotalPessoas,
            resumo.TotalColaboradores,
            resumo.TotalCidadaos,
            ColaboradoresPorSecretaria = colaboradoresPorSecretaria,
            CidadaosPorSituacao = cidadaosPorSituacao
        };
    }

    public async Task<object> GetInstituicoes()
    {
        var resumo = await _db.InstituicoesDashboard.FirstAsync();

        var porTipo = await _db.InstituicoesPorTipo
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        return new
        {
            resumo.TotalInstituicoes,
            resumo.Ativas,
            PorTipo = porTipo
        };
    }

    public async Task<object> GetAlertas()
    {
        var alertas = await _db.AlertasOrcamento
            .Where(a => a.TipoAlerta != "normal")
            .ToListAsync();

        var anomalias = await _db.AnomaliasGastos
            .Include(a => a.Secretaria)
            .OrderByDescending(a => a.Data)
            .Take(10)
            .ToListAsync();

        return new
        {
            OrcamentosExcedidos = alertas.Where(a => a.TipoAlerta == "excedido").ToList(),
            ProximosDoLimite = alertas.Where(a => a.TipoAlerta == "proximo_limite").ToList(),
            UltimasAnomalias = anomalias
        };
    }

    public async Task<object> GetResumoSecretaria(uint secretariaId)
    {
        var secretaria = await _db.Secretarias
            .FirstOrDefaultAsync(s => s.Id == secretariaId);

        if (secretaria == null)
            return new { SecretariaId = secretariaId, Encontrada = false };

        var colaboradores = await _db.Colaboradores
            .Where(c => c.SecretariaId == secretariaId)
            .CountAsync();

        var colaboradoresAtivos = await _db.Colaboradores
            .Where(c => c.SecretariaId == secretariaId && c.Ativo)
            .CountAsync();

        var instituicoes = await _db.InstituicoesSecretarias
            .Where(x => x.SecretariaId == secretariaId && x.Ativo)
            .Select(x => x.InstituicaoId)
            .Distinct()
            .CountAsync();

        var contratos = await _db.Contratos
            .Where(c => c.SecretariaId == secretariaId)
            .CountAsync();

        var despesas = await _db.Despesas
            .Where(d => d.SecretariaId == secretariaId)
            .SumAsync(d => d.Valor);

        var receitas = await _db.Receitas
            .Where(r => r.SecretariaId == secretariaId)
            .SumAsync(r => r.Valor);

        var anomalias = await _db.AnomaliasGastos
            .Where(a => a.SecretariaId == secretariaId)
            .CountAsync();

        return new
        {
            SecretariaId = secretaria.Id,
            Secretaria = secretaria.Nome,
            secretaria.Codigo,
            secretaria.Responsavel,
            secretaria.Ativo,
            TotalColaboradores = colaboradores,
            ColaboradoresAtivos = colaboradoresAtivos,
            InstituicoesVinculadas = instituicoes,
            TotalContratos = contratos,
            TotalDespesas = despesas,
            TotalReceitas = receitas,
            Saldo = receitas - despesas,
            TotalAnomalias = anomalias,
            Encontrada = true
        };
    }

    public async Task<object> GetFinanceiroSecretaria(
        uint secretariaId,
        short? ano = null,
        byte? mes = null,
        DateOnly? inicio = null,
        DateOnly? fim = null)
    {
        var despesasQuery = AplicarPeriodo(_db.Despesas.Where(d => d.SecretariaId == secretariaId), ano, mes, inicio, fim);
        var receitasQuery = AplicarPeriodo(_db.Receitas.Where(r => r.SecretariaId == secretariaId), ano, mes, inicio, fim);

        var totalDespesas = await despesasQuery.SumAsync(d => d.Valor);
        var totalReceitas = await receitasQuery.SumAsync(r => r.Valor);

        var despesasPorCategoria = await despesasQuery
            .GroupBy(d => d.Categoria != null ? d.Categoria.Nome : "Sem categoria")
            .Select(g => new
            {
                Categoria = g.Key,
                Total = g.Sum(d => d.Valor),
                Quantidade = g.Count()
            })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        var receitasPorFonte = await receitasQuery
            .GroupBy(r => r.Fonte ?? "Sem fonte")
            .Select(g => new
            {
                Fonte = g.Key,
                Total = g.Sum(r => r.Valor),
                Quantidade = g.Count()
            })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        var orcamentos = await _db.Orcamentos
            .Where(o => o.SecretariaId == secretariaId && (!ano.HasValue || o.Ano == ano.Value))
            .OrderByDescending(o => o.Ano)
            .Select(o => new
            {
                o.Ano,
                Aprovado = o.ValorAprovado,
                Executado = o.ValorExecutado,
                Disponivel = o.ValorAprovado - o.ValorExecutado,
                PercentualExecutado = o.ValorAprovado > 0
                    ? Math.Round((o.ValorExecutado / o.ValorAprovado) * 100, 1)
                    : 0
            })
            .ToListAsync();

        return new
        {
            SecretariaId = secretariaId,
            TotalDespesas = totalDespesas,
            TotalReceitas = totalReceitas,
            Saldo = totalReceitas - totalDespesas,
            DespesasPorCategoria = despesasPorCategoria,
            ReceitasPorFonte = receitasPorFonte,
            Orcamentos = orcamentos
        };
    }

    public async Task<object> GetAlertasSecretaria(uint secretariaId)
    {
        var alertas = await _db.AlertasOrcamento
            .Where(a => a.SecretariaId == secretariaId && a.TipoAlerta != "normal")
            .ToListAsync();

        var anomalias = await _db.AnomaliasGastos
            .Include(a => a.Secretaria)
            .Where(a => a.SecretariaId == secretariaId)
            .OrderByDescending(a => a.Data)
            .Take(10)
            .ToListAsync();

        return new
        {
            OrcamentosExcedidos = alertas.Where(a => a.TipoAlerta == "excedido").ToList(),
            ProximosDoLimite = alertas.Where(a => a.TipoAlerta == "proximo_limite").ToList(),
            UltimasAnomalias = anomalias
        };
    }

    public async Task<object> GetContratosSecretaria(uint secretariaId)
        => await _db.Contratos
            .Where(c => c.SecretariaId == secretariaId)
            .OrderByDescending(c => c.DataInicio)
            .Select(c => new
            {
                c.Id,
                c.SecretariaId,
                c.InstituicaoId,
                Instituicao = c.Instituicao.Nome,
                c.ValorTotal,
                c.DataInicio,
                c.DataFim,
                c.Objeto,
                Ativo = c.DataFim == null || c.DataFim >= DateOnly.FromDateTime(DateTime.Today)
            })
            .ToListAsync();

    public async Task<object> GetDespesasSecretaria(
        uint secretariaId,
        short? ano = null,
        byte? mes = null,
        DateOnly? inicio = null,
        DateOnly? fim = null)
        => await AplicarPeriodo(_db.Despesas.Where(d => d.SecretariaId == secretariaId), ano, mes, inicio, fim)
            .Include(d => d.Categoria)
            .Include(d => d.Instituicao)
            .OrderByDescending(d => d.Data)
            .ToListAsync();

    public async Task<object> GetColaboradoresSecretaria(uint secretariaId, bool? ativo = null)
    {
        var query = _db.Colaboradores
            .Include(c => c.Pessoa)
            .Where(c => c.SecretariaId == secretariaId);

        if (ativo.HasValue)
            query = query.Where(c => c.Ativo == ativo.Value);

        return await query
            .OrderBy(c => c.Pessoa.Nome)
            .Select(c => new
            {
                c.Id,
                c.PessoaId,
                Pessoa = c.Pessoa.Nome,
                c.Pessoa.Cpf,
                c.Pessoa.Telefone,
                c.Pessoa.Email,
                c.Cargo,
                c.TipoVinculo,
                c.DataAdmissao,
                c.Salario,
                c.Ativo
            })
            .ToListAsync();
    }

    public async Task<object?> GetColaboradorDetalhe(uint colaboradorId)
        => await _db.Colaboradores
            .Where(c => c.Id == colaboradorId)
            .Select(c => new
            {
                c.Id,
                c.PessoaId,
                c.SecretariaId,
                Secretaria = c.Secretaria.Nome,
                CodigoSecretaria = c.Secretaria.Codigo,
                Pessoa = new
                {
                    c.Pessoa.Id,
                    c.Pessoa.Nome,
                    c.Pessoa.Cpf,
                    c.Pessoa.DataNascimento,
                    c.Pessoa.Sexo,
                    c.Pessoa.Telefone,
                    c.Pessoa.Email,
                    c.Pessoa.TipoPessoa,
                    c.Pessoa.Endereco
                },
                c.Cargo,
                c.TipoVinculo,
                c.DataAdmissao,
                c.Salario,
                c.Ativo
            })
            .FirstOrDefaultAsync();

    public async Task<object?> GetPessoaDetalhe(uint pessoaId)
        => await _db.Pessoas
            .Where(p => p.Id == pessoaId)
            .Select(p => new
            {
                p.Id,
                p.Nome,
                p.Cpf,
                p.DataNascimento,
                p.Sexo,
                p.Telefone,
                p.Email,
                p.TipoPessoa,
                p.Endereco,
                Colaborador = p.Colaborador == null ? null : new
                {
                    p.Colaborador.Id,
                    p.Colaborador.SecretariaId,
                    Secretaria = p.Colaborador.Secretaria.Nome,
                    p.Colaborador.Cargo,
                    p.Colaborador.TipoVinculo,
                    p.Colaborador.DataAdmissao,
                    p.Colaborador.Salario,
                    p.Colaborador.Ativo
                },
                Cidadao = p.Cidadao == null ? null : new
                {
                    p.Cidadao.Id,
                    p.Cidadao.Nis,
                    p.Cidadao.SusNumero,
                    p.Cidadao.Situacao
                }
            })
            .FirstOrDefaultAsync();

    public async Task<object?> GetCidadaoDetalhe(uint cidadaoId)
        => await _db.Cidadaos
            .Where(c => c.Id == cidadaoId)
            .Select(c => new
            {
                c.Id,
                c.PessoaId,
                Pessoa = new
                {
                    c.Pessoa.Id,
                    c.Pessoa.Nome,
                    c.Pessoa.Cpf,
                    c.Pessoa.DataNascimento,
                    c.Pessoa.Sexo,
                    c.Pessoa.Telefone,
                    c.Pessoa.Email,
                    c.Pessoa.Endereco
                },
                c.Nis,
                c.SusNumero,
                c.Situacao,
                AtendimentosSaude = _db.AtendimentosSaude
                    .Where(a => a.CidadaoId == c.Id)
                    .OrderByDescending(a => a.Data)
                    .Select(a => new
                    {
                        a.Id,
                        a.Unidade,
                        a.Data,
                        a.TipoAtendimento,
                        a.Profissional
                    })
                    .ToList(),
                Matriculas = _db.Matriculas
                    .Where(m => m.CidadaoId == c.Id)
                    .OrderByDescending(m => m.Ano)
                    .Select(m => new
                    {
                        m.Id,
                        m.Escola,
                        m.Serie,
                        m.Ano
                    })
                    .ToList(),
                Beneficios = _db.Beneficios
                    .Where(b => b.CidadaoId == c.Id)
                    .OrderByDescending(b => b.DataInicio)
                    .Select(b => new
                    {
                        b.Id,
                        b.Tipo,
                        b.Valor,
                        b.DataInicio,
                        b.DataFim,
                        Ativo = b.DataFim == null || b.DataFim >= DateOnly.FromDateTime(DateTime.Today)
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

    private static IQueryable<T> AplicarPeriodo<T>(
        IQueryable<T> query,
        short? ano,
        byte? mes,
        DateOnly? inicio,
        DateOnly? fim)
        where T : class
    {
        if (inicio.HasValue && fim.HasValue)
            return query.Where(x => EF.Property<DateOnly>(x, "Data") >= inicio.Value &&
                                    EF.Property<DateOnly>(x, "Data") <= fim.Value);

        if (ano.HasValue)
            query = query.Where(x => EF.Property<DateOnly>(x, "Data").Year == ano.Value);

        if (mes.HasValue)
            query = query.Where(x => EF.Property<DateOnly>(x, "Data").Month == mes.Value);

        return query;
    }
}

