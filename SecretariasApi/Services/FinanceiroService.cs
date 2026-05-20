using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class FinanceiroService
{
    private readonly AppDbContext _db;
    public FinanceiroService(AppDbContext db) => _db = db;

    // ── DESPESAS ─────────────────────────────────────────────────────────────

    public async Task<List<Despesa>> GetDespesas()
        => await _db.Despesas
            .Include(d => d.Secretaria)
            .Include(d => d.Categoria)
            .Include(d => d.Instituicao)
            .OrderByDescending(d => d.Data)
            .ToListAsync();

    public async Task<Despesa?> GetDespesaById(uint id)
        => await _db.Despesas
            .Include(d => d.Secretaria)
            .Include(d => d.Categoria)
            .Include(d => d.Instituicao)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<List<Despesa>> GetDespesasPorSecretaria(uint secretariaId)
        => await _db.Despesas
            .Include(d => d.Categoria)
            .Where(d => d.SecretariaId == secretariaId)
            .OrderByDescending(d => d.Data)
            .ToListAsync();

    public async Task<List<Despesa>> GetDespesasPorPeriodo(DateOnly inicio, DateOnly fim)
        => await _db.Despesas
            .Include(d => d.Secretaria)
            .Include(d => d.Categoria)
            .Where(d => d.Data >= inicio && d.Data <= fim)
            .OrderByDescending(d => d.Data)
            .ToListAsync();

    public async Task<Despesa> CreateDespesa(DespesaDto dto)
    {
        var entity = new Despesa
        {
            SecretariaId = dto.SecretariaId,
            Data = dto.Data,
            Valor = dto.Valor,
            CategoriaId = dto.CategoriaId,
            InstituicaoId = dto.InstituicaoId,
            Descricao = dto.Descricao,
            EmpenhoNumero = dto.EmpenhoNumero
        };
        _db.Despesas.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    // ── RECEITAS ─────────────────────────────────────────────────────────────

    public async Task<List<Receita>> GetReceitas()
        => await _db.Receitas
            .Include(r => r.Secretaria)
            .OrderByDescending(r => r.Data)
            .ToListAsync();

    public async Task<List<Receita>> GetReceitasPorSecretaria(uint secretariaId)
        => await _db.Receitas
            .Where(r => r.SecretariaId == secretariaId)
            .OrderByDescending(r => r.Data)
            .ToListAsync();

    public async Task<Receita> CreateReceita(ReceitaDto dto)
    {
        var entity = new Receita
        {
            SecretariaId = dto.SecretariaId,
            Data = dto.Data,
            Valor = dto.Valor,
            Fonte = dto.Fonte,
            Descricao = dto.Descricao
        };
        _db.Receitas.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    // ── ORÇAMENTOS ───────────────────────────────────────────────────────────

    public async Task<List<Orcamento>> GetOrcamentos()
        => await _db.Orcamentos
            .Include(o => o.Secretaria)
            .OrderByDescending(o => o.Ano)
            .ToListAsync();

    public async Task<List<Orcamento>> GetOrcamentosPorAno(short ano)
        => await _db.Orcamentos
            .Include(o => o.Secretaria)
            .Where(o => o.Ano == ano)
            .ToListAsync();

    public async Task<Orcamento> CreateOrcamento(OrcamentoDto dto)
    {
        var entity = new Orcamento
        {
            SecretariaId = dto.SecretariaId,
            Ano = dto.Ano,
            ValorAprovado = dto.ValorAprovado,
            ValorExecutado = dto.ValorExecutado
        };
        _db.Orcamentos.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    // ── CONTRATOS ────────────────────────────────────────────────────────────

    public async Task<List<Contrato>> GetContratos()
        => await _db.Contratos
            .Include(c => c.Secretaria)
            .Include(c => c.Instituicao)
            .OrderByDescending(c => c.DataInicio)
            .ToListAsync();

    public async Task<Contrato?> GetContratoById(uint id)
        => await _db.Contratos
            .Include(c => c.Secretaria)
            .Include(c => c.Instituicao)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<List<Contrato>> GetContratosPorSecretaria(uint secretariaId)
        => await _db.Contratos
            .Include(c => c.Instituicao)
            .Where(c => c.SecretariaId == secretariaId)
            .OrderByDescending(c => c.DataInicio)
            .ToListAsync();

    public async Task<Contrato> CreateContrato(ContratoDto dto)
    {
        var entity = new Contrato
        {
            SecretariaId = dto.SecretariaId,
            InstituicaoId = dto.InstituicaoId,
            ValorTotal = dto.ValorTotal,
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim,
            Objeto = dto.Objeto
        };
        _db.Contratos.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }
}
