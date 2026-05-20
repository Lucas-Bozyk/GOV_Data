using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;

namespace SecretariasApi.Services;

public class AiService
{
    private readonly AppDbContext _db;
    public AiService(AppDbContext db) => _db = db;

    /// <summary>Gastos por secretaria otimizados para IA — inclui metadados extras.</summary>
    public async Task<object> GetGastosPorSecretaria()
    {
        var dados = await _db.Despesas
            .GroupBy(d => new
            {
                d.SecretariaId,
                d.Secretaria.Nome,
                d.Secretaria.Codigo
            })
            .Select(g => new
            {
                SecretariaId = g.Key.SecretariaId,
                Secretaria = g.Key.Nome,
                Codigo = g.Key.Codigo,
                TotalGasto = g.Sum(x => x.Valor)
            })
            .OrderByDescending(x => x.TotalGasto)
            .ToListAsync();

        return dados;
    }

    /// <summary>Comparativo de gastos entre anos — formato IA-friendly.</summary>
    public async Task<object> GetGastosComparativo()
    {
        var dados = await _db.Despesas
            .GroupBy(d => new
            {
                Ano = d.Data.Year,
                d.SecretariaId,
                d.Secretaria.Nome
            })
            .Select(g => new
            {
                Ano = g.Key.Ano,
                SecretariaId = g.Key.SecretariaId,
                Secretaria = g.Key.Nome,
                TotalGasto = g.Sum(x => x.Valor)
            })
            .OrderBy(x => x.Ano)
            .ThenByDescending(x => x.TotalGasto)
            .ToListAsync();

        return dados;
    }

    /// <summary>Anomalias formatadas para IA com contexto.</summary>
    public async Task<object> GetAnomalias()
    {
        var anomalias = await _db.AnomaliasGastos
            .Include(a => a.Secretaria)
            .OrderByDescending(a => a.Data)
            .Select(a => new
            {
                SecretariaId = a.SecretariaId,
                Secretaria = a.Secretaria.Nome,
                Data = a.Data,
                Valor = a.Valor,
                Motivo = a.Motivo
            })
            .ToListAsync();

        return new
        {
            TotalAnomalias = anomalias.Count,
            ValorTotalAnomalias = anomalias.Sum(a => a.Valor),
            Anomalias = anomalias
        };
    }

    /// <summary>Resumo financeiro geral — todas as métricas relevantes para IA.</summary>
    public async Task<object> GetResumoFinanceiro()
    {
        var totalDespesas = await _db.Despesas.SumAsync(d => d.Valor);
        var totalReceitas = await _db.Receitas.SumAsync(r => r.Valor);
        var totalOrcado = await _db.Orcamentos.SumAsync(o => o.ValorAprovado);
        var totalExecutado = await _db.Orcamentos.SumAsync(o => o.ValorExecutado);
        var totalContratos = await _db.Contratos.SumAsync(c => c.ValorTotal);
        var qtdSecretarias = await _db.Secretarias.CountAsync(s => s.Ativo);

        return new
        {
            TotalDespesas = totalDespesas,
            TotalReceitas = totalReceitas,
            Saldo = totalReceitas - totalDespesas,
            TotalOrcadoAprovado = totalOrcado,
            TotalOrcadoExecutado = totalExecutado,
            OrcamentoDisponivel = totalOrcado - totalExecutado,
            TotalContratos = totalContratos,
            QtdSecretariasAtivas = qtdSecretarias,
            PercentualExecucao = totalOrcado > 0
                ? Math.Round((totalExecutado / totalOrcado) * 100, 1)
                : 0
        };
    }

    /// <summary>KPIs calculados — indicadores-chave para IA.</summary>
    public async Task<object> GetIndicadores()
    {
        var secretarias = await _db.Secretarias.CountAsync(s => s.Ativo);
        var totalDespesas = await _db.Despesas.SumAsync(d => d.Valor);
        var totalReceitas = await _db.Receitas.SumAsync(r => r.Valor);
        var totalColaboradores = await _db.Colaboradores.CountAsync(c => c.Ativo);
        var totalCidadaos = await _db.Cidadaos.CountAsync();
        var totalAtendimentosSaude = await _db.AtendimentosSaude.CountAsync();
        var totalMatriculas = await _db.Matriculas.CountAsync();
        var totalBeneficiosAtivos = await _db.Beneficios
            .CountAsync(b => b.DataFim == null || b.DataFim >= DateOnly.FromDateTime(DateTime.Today));
        var anomalias = await _db.AnomaliasGastos.CountAsync();

        return new
        {
            SecretariasAtivas = secretarias,
            ColaboradoresAtivos = totalColaboradores,
            CidadaosRegistrados = totalCidadaos,
            ReceitaTotal = totalReceitas,
            DespesaTotal = totalDespesas,
            Saldo = totalReceitas - totalDespesas,
            DespesaMediaPorSecretaria = secretarias > 0 ? Math.Round(totalDespesas / secretarias, 2) : 0,
            ColaboradoresPorSecretaria = secretarias > 0 ? Math.Round((decimal)totalColaboradores / secretarias, 1) : 0,
            AtendimentosSaude = totalAtendimentosSaude,
            MatriculasEducacao = totalMatriculas,
            BeneficiosAtivos = totalBeneficiosAtivos,
            TotalAnomalias = anomalias
        };
    }
}
