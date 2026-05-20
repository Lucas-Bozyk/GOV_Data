using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("instituicoes")]
public class Instituicao
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(200)]
    [Column("razao_social")]
    public string? RazaoSocial { get; set; }

    [Required]
    [MaxLength(18)]
    [Column("cnpj")]
    public string Cnpj { get; set; } = string.Empty;

    [Column("tipo_id")]
    public uint? TipoId { get; set; }

    [MaxLength(20)]
    [Column("telefone")]
    public string? Telefone { get; set; }

    [MaxLength(150)]
    [Column("email")]
    public string? Email { get; set; }

    [Column("endereco_id")]
    public uint? EnderecoId { get; set; }

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    [Column("data_cadastro")]
    public DateOnly? DataCadastro { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(TipoId))]
    public TipoInstituicao? Tipo { get; set; }

    [ForeignKey(nameof(EnderecoId))]
    public Endereco? Endereco { get; set; }

    public ICollection<InstituicaoSecretaria> InstituicoesSecretarias { get; set; } = [];
    public ICollection<Despesa> Despesas { get; set; } = [];
    public ICollection<Contrato> Contratos { get; set; } = [];
}
