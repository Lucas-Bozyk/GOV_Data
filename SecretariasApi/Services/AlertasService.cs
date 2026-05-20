using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;

namespace SecretariasApi.Services;

public class AlertasService
{
    private readonly AppDbContext _db;
    public AlertasService(AppDbContext db) => _db = db;

    /// <summary>Secretarias cujo valor executado excedeu o valor aprovado.</summary>
    public async Task<object> GetGastosExcedidos()
    {
        var orcamentos = await _db.Orcamentos
            .Include(o => o.Secretaria)
            .Where(o => o.ValorExecutado > o.ValorAprovado)
            .ToListAsync();

        return orcamentos.Select(o => new
        {
            SecretariaId = o.SecretariaId,
            Secretaria = o.Secretaria.Nome,
            Ano = o.Ano,
            ValorAprovado = o.ValorAprovado,
            ValorExecutado = o.ValorExecutado,
            Excedente = o.ValorExecutado - o.ValorAprovado
        }).ToList();
    }

    /// <summary>Anomalias de gastos detectadas.</summary>
    public async Task<List<AnomaliaGasto>> GetAnomalias()
        => await _db.AnomaliasGastos
            .Include(a => a.Secretaria)
            .OrderByDescending(a => a.Data)
            .ToListAsync();

    /// <summary>Secretarias com 85%+ do orçamento já utilizado.</summary>
    public async Task<object> GetOrcamentoLimite()
    {
        var orcamentos = await _db.Orcamentos
            .Include(o => o.Secretaria)
            .Where(o => o.ValorAprovado > 0)
            .ToListAsync();

        return orcamentos
            .Where(o => o.ValorExecutado <= o.ValorAprovado &&
                        (o.ValorExecutado / o.ValorAprovado) >= 0.85m)
            .Select(o => new
            {
                SecretariaId = o.SecretariaId,
                Secretaria = o.Secretaria.Nome,
                Ano = o.Ano,
                ValorAprovado = o.ValorAprovado,
                ValorExecutado = o.ValorExecutado,
                PercentualUsado = Math.Round((o.ValorExecutado / o.ValorAprovado) * 100, 1)
            })
            .OrderByDescending(x => x.PercentualUsado)
            .ToList();
    }
}
