using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class CidadaoService
{
    private readonly AppDbContext _db;
    public CidadaoService(AppDbContext db) => _db = db;

    public async Task<List<Cidadao>> GetAll()
        => await _db.Cidadaos
            .Include(c => c.Pessoa)
            .OrderBy(c => c.Pessoa.Nome)
            .ToListAsync();

    public async Task<Cidadao?> GetById(uint id)
        => await _db.Cidadaos
            .Include(c => c.Pessoa).ThenInclude(p => p!.Endereco)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Cidadao> Create(CidadaoDto dto)
    {
        var entity = new Cidadao
        {
            PessoaId = dto.PessoaId,
            Nis = dto.Nis,
            SusNumero = dto.SusNumero,
            Situacao = dto.Situacao
        };
        _db.Cidadaos.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Update(uint id, CidadaoDto dto)
    {
        var entity = await _db.Cidadaos.FindAsync(id);
        if (entity == null) return false;
        entity.PessoaId = dto.PessoaId;
        entity.Nis = dto.Nis;
        entity.SusNumero = dto.SusNumero;
        entity.Situacao = dto.Situacao;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(uint id)
    {
        var entity = await _db.Cidadaos.FindAsync(id);
        if (entity == null) return false;
        _db.Cidadaos.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
