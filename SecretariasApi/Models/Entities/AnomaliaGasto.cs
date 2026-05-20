using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("anomalias_gastos")]
public class AnomaliaGasto
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [Required]
    [Column("data")]
    public DateOnly Data { get; set; }

    [Required]
    [Column("valor", TypeName = "decimal(14,2)")]
    public decimal Valor { get; set; }

    [Column("motivo", TypeName = "TEXT")]
    public string? Motivo { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(SecretariaId))]
    public Secretaria Secretaria { get; set; } = null!;
}
