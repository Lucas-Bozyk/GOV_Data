using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class SaudeService
{
    private readonly AppDbContext _db;
    public SaudeService(AppDbContext db) => _db = db;

    public async Task<List<AtendimentoSaude>> GetAll()
        => await _db.AtendimentosSaude
            .Include(a => a.Cidadao).ThenInclude(c => c.Pessoa)
            .OrderByDescending(a => a.Data)
            .ToListAsync();

    public async Task<List<AtendimentoSaude>> GetByCidadao(uint cidadaoId)
        => await _db.AtendimentosSaude
            .Where(a => a.CidadaoId == cidadaoId)
            .OrderByDescending(a => a.Data)
            .ToListAsync();

    public async Task<List<AtendimentoSaude>> GetByPeriodo(DateOnly inicio, DateOnly fim)
        => await _db.AtendimentosSaude
            .Include(a => a.Cidadao).ThenInclude(c => c.Pessoa)
            .Where(a => a.Data >= inicio && a.Data <= fim)
            .OrderByDescending(a => a.Data)
            .ToListAsync();

    public async Task<object> GetByUnidade()
        => await _db.AtendimentosSaude
            .GroupBy(a => a.Unidade ?? "Sem unidade")
            .Select(g => new
            {
                Unidade = g.Key,
                TotalAtendimentos = g.Count()
            })
            .OrderByDescending(x => x.TotalAtendimentos)
            .ToListAsync();

    public async Task<AtendimentoSaude> Create(AtendimentoSaudeDto dto)
    {
        var entity = new AtendimentoSaude
        {
            CidadaoId = dto.CidadaoId,
            Unidade = dto.Unidade,
            Data = dto.Data,
            TipoAtendimento = dto.TipoAtendimento,
            Profissional = dto.Profissional
        };
        _db.AtendimentosSaude.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }
}
