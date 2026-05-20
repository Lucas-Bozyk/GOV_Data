using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("receitas")]
public class Receita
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

    [MaxLength(150)]
    [Column("fonte")]
    public string? Fonte { get; set; }

    [Column("descricao", TypeName = "TEXT")]
    public string? Descricao { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(SecretariaId))]
    public Secretaria Secretaria { get; set; } = null!;
}
