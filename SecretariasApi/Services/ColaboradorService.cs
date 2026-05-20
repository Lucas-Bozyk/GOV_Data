using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class ColaboradorService
{
    private readonly AppDbContext _db;
    public ColaboradorService(AppDbContext db) => _db = db;

    public async Task<List<Colaborador>> GetAll()
        => await _db.Colaboradores
            .Include(c => c.Pessoa)
            .Include(c => c.Secretaria)
            .OrderBy(c => c.Pessoa.Nome)
            .ToListAsync();

    public async Task<List<Colaborador>> GetAtivos()
        => await _db.Colaboradores
            .Include(c => c.Pessoa)
            .Include(c => c.Secretaria)
            .Where(c => c.Ativo)
            .OrderBy(c => c.Pessoa.Nome)
            .ToListAsync();

    public async Task<Colaborador?> GetById(uint id)
        => await _db.Colaboradores
            .Include(c => c.Pessoa).ThenInclude(p => p!.Endereco)
            .Include(c => c.Secretaria)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<List<Colaborador>> GetBySecretaria(uint secretariaId)
        => await _db.Colaboradores
            .Include(c => c.Pessoa)
            .Where(c => c.SecretariaId == secretariaId)
            .OrderBy(c => c.Pessoa.Nome)
            .ToListAsync();

    public async Task<Colaborador> Create(ColaboradorDto dto)
    {
        var entity = new Colaborador
        {
            PessoaId = dto.PessoaId,
            SecretariaId = dto.SecretariaId,
            Cargo = dto.Cargo,
            TipoVinculo = dto.TipoVinculo,
            DataAdmissao = dto.DataAdmissao,
            Salario = dto.Salario,
            Ativo = dto.Ativo
        };
        _db.Colaboradores.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Update(uint id, ColaboradorDto dto)
    {
        var entity = await _db.Colaboradores.FindAsync(id);
        if (entity == null) return false;
        entity.PessoaId = dto.PessoaId;
        entity.SecretariaId = dto.SecretariaId;
        entity.Cargo = dto.Cargo;
        entity.TipoVinculo = dto.TipoVinculo;
        entity.DataAdmissao = dto.DataAdmissao;
        entity.Salario = dto.Salario;
        entity.Ativo = dto.Ativo;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(uint id)
    {
        var entity = await _db.Colaboradores.FindAsync(id);
        if (entity == null) return false;
        _db.Colaboradores.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
