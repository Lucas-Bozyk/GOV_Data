using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("contratos")]
public class Contrato
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [Column("instituicao_id")]
    public uint InstituicaoId { get; set; }

    [Required]
    [Column("valor_total", TypeName = "decimal(16,2)")]
    public decimal ValorTotal { get; set; }

    [Required]
    [Column("data_inicio")]
    public DateOnly DataInicio { get; set; }

    [Column("data_fim")]
    public DateOnly? DataFim { get; set; }

    [Column("objeto", TypeName = "TEXT")]
    public string? Objeto { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(SecretariaId))]
    public Secretaria Secretaria { get; set; } = null!;

    [ForeignKey(nameof(InstituicaoId))]
    public Instituicao Instituicao { get; set; } = null!;
}
