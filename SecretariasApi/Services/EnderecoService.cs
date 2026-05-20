using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class EnderecoService
{
    private readonly AppDbContext _db;
    public EnderecoService(AppDbContext db) => _db = db;

    public async Task<List<Endereco>> GetAll()
        => await _db.Enderecos.OrderBy(e => e.Cidade).ThenBy(e => e.Logradouro).ToListAsync();

    public async Task<Endereco?> GetById(uint id)
        => await _db.Enderecos.FindAsync(id);

    public async Task<Endereco> Create(EnderecoDto dto)
    {
        var entity = new Endereco
        {
            Logradouro = dto.Logradouro,
            Numero = dto.Numero,
            Bairro = dto.Bairro,
            Cidade = dto.Cidade,
            Estado = dto.Estado,
            Cep = dto.Cep
        };
        _db.Enderecos.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Update(uint id, EnderecoDto dto)
    {
        var entity = await _db.Enderecos.FindAsync(id);
        if (entity == null) return false;
        entity.Logradouro = dto.Logradouro;
        entity.Numero = dto.Numero;
        entity.Bairro = dto.Bairro;
        entity.Cidade = dto.Cidade;
        entity.Estado = dto.Estado;
        entity.Cep = dto.Cep;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(uint id)
    {
        var entity = await _db.Enderecos.FindAsync(id);
        if (entity == null) return false;
        _db.Enderecos.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
