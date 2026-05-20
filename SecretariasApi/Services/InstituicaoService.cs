using Microsoft.EntityFrameworkCore;
using SecretariasApi.Models.Entities;
using SecretariasApi.Models.DTOs;

namespace SecretariasApi.Services;

public class InstituicaoService
{
    private readonly AppDbContext _db;
    public InstituicaoService(AppDbContext db) => _db = db;

    public async Task<List<Instituicao>> GetAll()
        => await _db.Instituicoes
            .Include(i => i.Tipo)
            .Include(i => i.Endereco)
            .OrderBy(i => i.Nome)
            .ToListAsync();

    public async Task<List<Instituicao>> GetAtivas()
        => await _db.Instituicoes
            .Include(i => i.Tipo)
            .Where(i => i.Ativo)
            .OrderBy(i => i.Nome)
            .ToListAsync();

    public async Task<Instituicao?> GetById(uint id)
        => await _db.Instituicoes
            .Include(i => i.Tipo)
            .Include(i => i.Endereco)
            .Include(i => i.InstituicoesSecretarias).ThenInclude(x => x.Secretaria)
            .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<List<Instituicao>> GetBySecretaria(uint secretariaId)
        => await _db.Instituicoes
            .Include(i => i.Tipo)
            .Where(i => i.InstituicoesSecretarias.Any(x => x.SecretariaId == secretariaId))
            .OrderBy(i => i.Nome)
            .ToListAsync();

    public async Task<Instituicao> Create(InstituicaoDto dto)
    {
        var entity = new Instituicao
        {
            Nome = dto.Nome,
            RazaoSocial = dto.RazaoSocial,
            Cnpj = dto.Cnpj,
            TipoId = dto.TipoId,
            Telefone = dto.Telefone,
            Email = dto.Email,
            EnderecoId = dto.EnderecoId,
            Ativo = dto.Ativo,
            DataCadastro = dto.DataCadastro
        };
        _db.Instituicoes.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Update(uint id, InstituicaoDto dto)
    {
        var entity = await _db.Instituicoes.FindAsync(id);
        if (entity == null) return false;
        entity.Nome = dto.Nome;
        entity.RazaoSocial = dto.RazaoSocial;
        entity.Cnpj = dto.Cnpj;
        entity.TipoId = dto.TipoId;
        entity.Telefone = dto.Telefone;
        entity.Email = dto.Email;
        entity.EnderecoId = dto.EnderecoId;
        entity.Ativo = dto.Ativo;
        entity.DataCadastro = dto.DataCadastro;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(uint id)
    {
        var entity = await _db.Instituicoes.FindAsync(id);
        if (entity == null) return false;
        _db.Instituicoes.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    // ── TiposInstituicao ────────────────────────────────────────────────────

    public async Task<List<TipoInstituicao>> GetAllTipos()
        => await _db.TiposInstituicao.OrderBy(t => t.Nome).ToListAsync();

    public async Task<TipoInstituicao> CreateTipo(TipoInstituicaoDto dto)
    {
        var entity = new TipoInstituicao { Nome = dto.Nome, Descricao = dto.Descricao };
        _db.TiposInstituicao.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    // ── Vínculo Instituição ↔ Secretaria ────────────────────────────────────

    public async Task<List<InstituicaoSecretaria>> GetVinculos(uint instituicaoId)
        => await _db.InstituicoesSecretarias
            .Include(x => x.Secretaria)
            .Where(x => x.InstituicaoId == instituicaoId)
            .ToListAsync();

    public async Task<InstituicaoSecretaria> CreateVinculo(InstituicaoSecretariaDto dto)
    {
        var entity = new InstituicaoSecretaria
        {
            InstituicaoId = dto.InstituicaoId,
            SecretariaId = dto.SecretariaId,
            TipoRelacao = dto.TipoRelacao,
            Ativo = dto.Ativo
        };
        _db.InstituicoesSecretarias.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }
}
