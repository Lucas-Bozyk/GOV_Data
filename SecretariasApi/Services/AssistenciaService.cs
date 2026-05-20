using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class AssistenciaService
{
    private readonly AppDbContext _db;
    public AssistenciaService(AppDbContext db) => _db = db;

    public async Task<List<Beneficio>> GetAll()
        => await _db.Beneficios
            .Include(b => b.Cidadao).ThenInclude(c => c.Pessoa)
            .OrderByDescending(b => b.DataInicio)
            .ToListAsync();

    public async Task<List<Beneficio>> GetAtivos()
        => await _db.Beneficios
            .Include(b => b.Cidadao).ThenInclude(c => c.Pessoa)
            .Where(b => b.DataFim == null || b.DataFim >= DateOnly.FromDateTime(DateTime.Today))
            .OrderByDescending(b => b.DataInicio)
            .ToListAsync();

    public async Task<List<Beneficio>> GetByCidadao(uint cidadaoId)
        => await _db.Beneficios
            .Where(b => b.CidadaoId == cidadaoId)
            .OrderByDescending(b => b.DataInicio)
            .ToListAsync();

    public async Task<object> GetByTipo()
        => await _db.Beneficios
            .GroupBy(b => b.Tipo)
            .Select(g => new
            {
                Tipo = g.Key,
                Total = g.Count(),
                ValorTotal = g.Sum(b => b.Valor ?? 0)
            })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

    public async Task<Beneficio> Create(BeneficioDto dto)
    {
        var entity = new Beneficio
        {
            CidadaoId = dto.CidadaoId,
            Tipo = dto.Tipo,
            Valor = dto.Valor,
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim
        };
        _db.Beneficios.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }
}
