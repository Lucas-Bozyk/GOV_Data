using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class PessoaService
{
    private readonly AppDbContext _db;
    public PessoaService(AppDbContext db) => _db = db;

    public async Task<List<Pessoa>> GetAll()
        => await _db.Pessoas
            .Include(p => p.Endereco)
            .OrderBy(p => p.Nome)
            .ToListAsync();

    public async Task<Pessoa?> GetById(uint id)
        => await _db.Pessoas
            .Include(p => p.Endereco)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pessoa?> GetByCpf(string cpf)
        => await _db.Pessoas
            .Include(p => p.Endereco)
            .FirstOrDefaultAsync(p => p.Cpf == cpf);

    public async Task<Pessoa> Create(PessoaDto dto)
    {
        var entity = new Pessoa
        {
            Nome = dto.Nome,
            Cpf = dto.Cpf,
            DataNascimento = dto.DataNascimento,
            Sexo = dto.Sexo,
            Telefone = dto.Telefone,
            Email = dto.Email,
            EnderecoId = dto.EnderecoId,
            TipoPessoa = dto.TipoPessoa
        };
        _db.Pessoas.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Update(uint id, PessoaDto dto)
    {
        var entity = await _db.Pessoas.FindAsync(id);
        if (entity == null) return false;
        entity.Nome = dto.Nome;
        entity.Cpf = dto.Cpf;
        entity.DataNascimento = dto.DataNascimento;
        entity.Sexo = dto.Sexo;
        entity.Telefone = dto.Telefone;
        entity.Email = dto.Email;
        entity.EnderecoId = dto.EnderecoId;
        entity.TipoPessoa = dto.TipoPessoa;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(uint id)
    {
        var entity = await _db.Pessoas.FindAsync(id);
        if (entity == null) return false;
        _db.Pessoas.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
