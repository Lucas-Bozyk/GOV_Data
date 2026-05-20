using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class SecretariaService
{
    private readonly AppDbContext _db;
    public SecretariaService(AppDbContext db) => _db = db;

    public async Task<List<Secretaria>> GetAll()
        => await _db.Secretarias.OrderBy(s => s.Nome).ToListAsync();

    public async Task<Secretaria?> GetById(uint id)
        => await _db.Secretarias.FindAsync(id);

    public async Task<Secretaria> Create(SecretariaDto dto)
    {
        var entity = new Secretaria
        {
            Nome = dto.Nome,
            Codigo = dto.Codigo,
            Responsavel = dto.Responsavel,
            Ativo = dto.Ativo
        };
        _db.Secretarias.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Update(uint id, SecretariaDto dto)
    {
        var entity = await _db.Secretarias.FindAsync(id);
        if (entity == null) return false;

        entity.Nome = dto.Nome;
        entity.Codigo = dto.Codigo;
        entity.Responsavel = dto.Responsavel;
        entity.Ativo = dto.Ativo;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(uint id)
    {
        var entity = await _db.Secretarias.FindAsync(id);
        if (entity == null) return false;
        _db.Secretarias.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
