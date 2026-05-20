namespace SecretariasApi.Models.DTOs;

// ── Secretaria ──────────────────────────────────────────────────────────────

public record SecretariaDto(string Nome, string Codigo, string? Responsavel, bool Ativo = true);

// ── Categoria ───────────────────────────────────────────────────────────────

public record CategoriaDto(string Nome, string? Tipo);

// ── Endereco ────────────────────────────────────────────────────────────────

public record EnderecoDto(string Logradouro, string? Numero, string? Bairro, string Cidade, string Estado, string? Cep);

// ── Pessoa ──────────────────────────────────────────────────────────────────

public record PessoaDto(string Nome, string Cpf, DateOnly? DataNascimento, string? Sexo, string? Telefone, string? Email, uint? EnderecoId, string TipoPessoa);

// ── Colaborador ─────────────────────────────────────────────────────────────

public record ColaboradorDto(uint PessoaId, uint SecretariaId, string? Cargo, string? TipoVinculo, DateOnly? DataAdmissao, decimal? Salario, bool Ativo = true);

// ── Cidadão ─────────────────────────────────────────────────────────────────

public record CidadaoDto(uint PessoaId, string? Nis, string? SusNumero, string? Situacao);

// ── TipoInstituição ─────────────────────────────────────────────────────────

public record TipoInstituicaoDto(string Nome, string? Descricao);

// ── Instituição ─────────────────────────────────────────────────────────────

public record InstituicaoDto(string Nome, string? RazaoSocial, string Cnpj, uint? TipoId, string? Telefone, string? Email, uint? EnderecoId, bool Ativo = true, DateOnly? DataCadastro = null);

// ── InstituicaoSecretaria ───────────────────────────────────────────────────

public record InstituicaoSecretariaDto(uint InstituicaoId, uint SecretariaId, string? TipoRelacao, bool Ativo = true);

// ── Despesa ─────────────────────────────────────────────────────────────────

public record DespesaDto(uint SecretariaId, DateOnly Data, decimal Valor, uint? CategoriaId, uint? InstituicaoId, string? Descricao, string? EmpenhoNumero);

// ── Receita ─────────────────────────────────────────────────────────────────

public record ReceitaDto(uint SecretariaId, DateOnly Data, decimal Valor, string? Fonte, string? Descricao);

// ── Orçamento ───────────────────────────────────────────────────────────────

public record OrcamentoDto(uint SecretariaId, short Ano, decimal ValorAprovado, decimal ValorExecutado = 0);

// ── Contrato ────────────────────────────────────────────────────────────────

public record ContratoDto(uint SecretariaId, uint InstituicaoId, decimal ValorTotal, DateOnly DataInicio, DateOnly? DataFim, string? Objeto);

// ── AtendimentoSaude ────────────────────────────────────────────────────────

public record AtendimentoSaudeDto(uint CidadaoId, string? Unidade, DateOnly Data, string? TipoAtendimento, string? Profissional);

// ── Matrícula ───────────────────────────────────────────────────────────────

public record MatriculaDto(uint CidadaoId, string? Escola, string? Serie, short? Ano);

// ── Benefício ───────────────────────────────────────────────────────────────

public record BeneficioDto(uint CidadaoId, string Tipo, decimal? Valor, DateOnly DataInicio, DateOnly? DataFim);

// ── GastoMensal ─────────────────────────────────────────────────────────────

public record GastoMensalDto(uint SecretariaId, short Ano, byte Mes, decimal TotalGasto);

// ── AnomaliaGasto ───────────────────────────────────────────────────────────

public record AnomaliaGastoDto(uint SecretariaId, DateOnly Data, decimal Valor, string? Motivo);
