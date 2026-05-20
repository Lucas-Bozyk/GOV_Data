using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("atendimentos_saude")]
public class AtendimentoSaude
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("cidadao_id")]
    public uint CidadaoId { get; set; }

    [MaxLength(150)]
    [Column("unidade")]
    public string? Unidade { get; set; }

    [Required]
    [Column("data")]
    public DateOnly Data { get; set; }

    [MaxLength(100)]
    [Column("tipo_atendimento")]
    public string? TipoAtendimento { get; set; }

    [MaxLength(150)]
    [Column("profissional")]
    public string? Profissional { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(CidadaoId))]
    public Cidadao Cidadao { get; set; } = null!;
}
