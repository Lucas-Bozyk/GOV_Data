using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class CategoriaService
{
    private readonly AppDbContext _db;
    public CategoriaService(AppDbContext db) => _db = db;

    public async Task<List<Categoria>> GetAll()
        => await _db.Categorias.OrderBy(c => c.Nome).ToListAsync();

    public async Task<Categoria?> GetById(uint id)
        => await _db.Categorias.FindAsync(id);

    public async Task<Categoria> Create(CategoriaDto dto)
    {
        var entity = new Categoria { Nome = dto.Nome, Tipo = dto.Tipo };
        _db.Categorias.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Update(uint id, CategoriaDto dto)
    {
        var entity = await _db.Categorias.FindAsync(id);
        if (entity == null) return false;
        entity.Nome = dto.Nome;
        entity.Tipo = dto.Tipo;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(uint id)
    {
        var entity = await _db.Categorias.FindAsync(id);
        if (entity == null) return false;
        _db.Categorias.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
