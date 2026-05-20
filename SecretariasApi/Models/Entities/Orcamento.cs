using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("orcamentos")]
public class Orcamento
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [Required]
    [Column("ano")]
    public short Ano { get; set; }

    [Column("valor_aprovado", TypeName = "decimal(16,2)")]
    public decimal ValorAprovado { get; set; }

    [Column("valor_executado", TypeName = "decimal(16,2)")]
    public decimal ValorExecutado { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(SecretariaId))]
    public Secretaria Secretaria { get; set; } = null!;
}
