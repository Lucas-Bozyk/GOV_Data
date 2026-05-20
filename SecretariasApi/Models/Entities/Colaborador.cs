using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("colaboradores")]
public class Colaborador
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("pessoa_id")]
    public uint PessoaId { get; set; }

    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [MaxLength(100)]
    [Column("cargo")]
    public string? Cargo { get; set; }

    [MaxLength(50)]
    [Column("tipo_vinculo")]
    public string? TipoVinculo { get; set; }

    [Column("data_admissao")]
    public DateOnly? DataAdmissao { get; set; }

    [Column("salario", TypeName = "decimal(12,2)")]
    public decimal? Salario { get; set; }

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(PessoaId))]
    public Pessoa Pessoa { get; set; } = null!;

    [ForeignKey(nameof(SecretariaId))]
    public Secretaria Secretaria { get; set; } = null!;
}
