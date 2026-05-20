using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("instituicoes_secretarias")]
public class InstituicaoSecretaria
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("instituicao_id")]
    public uint InstituicaoId { get; set; }

    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [MaxLength(80)]
    [Column("tipo_relacao")]
    public string? TipoRelacao { get; set; }

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(InstituicaoId))]
    public Instituicao Instituicao { get; set; } = null!;

    [ForeignKey(nameof(SecretariaId))]
    public Secretaria Secretaria { get; set; } = null!;
}
