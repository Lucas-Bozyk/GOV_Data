using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;

namespace SecretariasApi.Services;

public class AnalyticsService
{
    private readonly AppDbContext _db;
    public AnalyticsService(AppDbContext db) => _db = db;

    // ── Gastos Mensais ──────────────────────────────────────────────────────

    public async Task<List<GastoMensal>> GetGastosMensais()
        => await _db.GastosMensais
            .Include(g => g.Secretaria)
            .OrderByDescending(g => g.Ano)
            .ThenByDescending(g => g.Mes)
            .ToListAsync();

    public async Task<object> GetGastosPorSecretaria()
        => await _db.Despesas
            .GroupBy(d => new { d.SecretariaId, d.Secretaria.Nome })
            .Select(g => new
            {
                SecretariaId = g.Key.SecretariaId,
                Secretaria = g.Key.Nome,
                TotalGasto = g.Sum(x => x.Valor),
                Quantidade = g.Count()
            })
            .OrderByDescending(x => x.TotalGasto)
            .ToListAsync();

    public async Task<object> GetGastosPorSecretaria(uint secretariaId)
    {
        var resultado = await _db.Despesas
            .Where(d => d.SecretariaId == secretariaId)
            .GroupBy(d => new { d.SecretariaId, d.Secretaria.Nome })
            .Select(g => new
            {
                SecretariaId = g.Key.SecretariaId,
                Secretaria = g.Key.Nome,
                TotalGasto = g.Sum(x => x.Valor),
                Quantidade = g.Count()
            })
            .ToListAsync();

        return resultado;
    }

    // ── Maiores e Menores ────────────────────────────────────────────────────

    public async Task<object> GetMaioresGastos(int top = 5)
        => await _db.GastosMensais
            .Include(g => g.Secretaria)
            .GroupBy(g => new { g.SecretariaId, g.Secretaria.Nome })
            .Select(g => new
            {
                SecretariaId = g.Key.SecretariaId,
                Secretaria = g.Key.Nome,
                TotalGasto = g.Sum(x => x.TotalGasto)
            })
            .OrderByDescending(x => x.TotalGasto)
            .Take(top)
            .ToListAsync();

    public async Task<object> GetMenoresGastos(int top = 5)
        => await _db.GastosMensais
            .Include(g => g.Secretaria)
            .GroupBy(g => new { g.SecretariaId, g.Secretaria.Nome })
            .Select(g => new
            {
                SecretariaId = g.Key.SecretariaId,
                Secretaria = g.Key.Nome,
                TotalGasto = g.Sum(x => x.TotalGasto)
            })
            .OrderBy(x => x.TotalGasto)
            .Take(top)
            .ToListAsync();

    // ── Ranking ─────────────────────────────────────────────────────────────

    public async Task<object> GetRankingSecretarias(short? ano = null)
    {
        var query = _db.GastosMensais
            .Include(g => g.Secretaria)
            .AsQueryable();

        if (ano.HasValue)
            query = query.Where(g => g.Ano == ano.Value);

        return await query
            .GroupBy(g => new { g.SecretariaId, g.Secretaria.Nome })
            .Select(g => new
            {
                SecretariaId = g.Key.SecretariaId,
                Secretaria = g.Key.Nome,
                TotalGasto = g.Sum(x => x.TotalGasto)
            })
            .OrderByDescending(x => x.TotalGasto)
            .ToListAsync();
    }

    // ── Anomalias ───────────────────────────────────────────────────────────

    public async Task<List<AnomaliaGasto>> GetAnomalias()
        => await _db.AnomaliasGastos
            .Include(a => a.Secretaria)
            .OrderByDescending(a => a.Data)
            .ToListAsync();

    public async Task<List<AnomaliaGasto>> GetAnomaliasPorSecretaria(uint secretariaId)
        => await _db.AnomaliasGastos
            .Where(a => a.SecretariaId == secretariaId)
            .OrderByDescending(a => a.Data)
            .ToListAsync();

    // ── Tendências ──────────────────────────────────────────────────────────

    public async Task<object> GetTendencias()
        => await _db.GastosMensais
            .Include(g => g.Secretaria)
            .GroupBy(g => new { g.Ano, g.Mes })
            .Select(g => new
            {
                Ano = g.Key.Ano,
                Mes = g.Key.Mes,
                TotalGasto = g.Sum(x => x.TotalGasto),
                QtdSecretarias = g.Select(x => x.SecretariaId).Distinct().Count()
            })
            .OrderBy(x => x.Ano)
            .ThenBy(x => x.Mes)
            .ToListAsync();

    // ── Comparativo de Períodos ─────────────────────────────────────────────

    public async Task<object> GetComparativoPeriodos(short? ano1 = null, short? ano2 = null)
    {
        var anoAtual = ano2 ?? (short)DateTime.Today.Year;
        var anoAnterior = ano1 ?? (short)(anoAtual - 1);

        var gastosAnoAnterior = await _db.GastosMensais
            .Where(g => g.Ano == anoAnterior)
            .GroupBy(g => g.SecretariaId)
            .Select(g => new { SecretariaId = g.Key, Total = g.Sum(x => x.TotalGasto) })
            .ToListAsync();

        var gastosAnoAtual = await _db.GastosMensais
            .Where(g => g.Ano == anoAtual)
            .GroupBy(g => g.SecretariaId)
            .Select(g => new { SecretariaId = g.Key, Total = g.Sum(x => x.TotalGasto) })
            .ToListAsync();

        var secretarias = await _db.Secretarias.ToDictionaryAsync(s => s.Id, s => s.Nome);

        var comparativo = secretarias.Select(s =>
        {
            var anterior = gastosAnoAnterior.FirstOrDefault(g => g.SecretariaId == s.Key)?.Total ?? 0;
            var atual = gastosAnoAtual.FirstOrDefault(g => g.SecretariaId == s.Key)?.Total ?? 0;
            var variacao = anterior > 0 ? Math.Round(((atual - anterior) / anterior) * 100, 1) : 0;

            return new
            {
                SecretariaId = s.Key,
                Secretaria = s.Value,
                GastoAnterior = anterior,
                GastoAtual = atual,
                Variacao = variacao,
                AnoAnterior = anoAnterior,
                AnoAtual = anoAtual
            };
        })
        .OrderByDescending(x => Math.Abs(x.Variacao))
        .ToList();

        return comparativo;
    }
}
