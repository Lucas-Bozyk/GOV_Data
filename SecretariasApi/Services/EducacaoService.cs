using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class EducacaoService
{
    private readonly AppDbContext _db;
    public EducacaoService(AppDbContext db) => _db = db;

    public async Task<List<Matricula>> GetAll()
        => await _db.Matriculas
            .Include(m => m.Cidadao).ThenInclude(c => c.Pessoa)
            .OrderByDescending(m => m.Ano)
            .ToListAsync();

    public async Task<List<Matricula>> GetByCidadao(uint cidadaoId)
        => await _db.Matriculas
            .Where(m => m.CidadaoId == cidadaoId)
            .OrderByDescending(m => m.Ano)
            .ToListAsync();

    public async Task<object> GetByEscola()
        => await _db.Matriculas
            .GroupBy(m => m.Escola ?? "Sem escola")
            .Select(g => new
            {
                Escola = g.Key,
                TotalMatriculas = g.Count()
            })
            .OrderByDescending(x => x.TotalMatriculas)
            .ToListAsync();

    public async Task<object> GetByAno()
        => await _db.Matriculas
            .GroupBy(m => m.Ano ?? 0)
            .Select(g => new
            {
                Ano = g.Key,
                TotalMatriculas = g.Count()
            })
            .OrderByDescending(x => x.Ano)
            .ToListAsync();

    public async Task<Matricula> Create(MatriculaDto dto)
    {
        var entity = new Matricula
        {
            CidadaoId = dto.CidadaoId,
            Escola = dto.Escola,
            Serie = dto.Serie,
            Ano = dto.Ano
        };
        _db.Matriculas.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }
}
