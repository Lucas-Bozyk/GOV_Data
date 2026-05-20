using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("beneficios")]
public class Beneficio
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("cidadao_id")]
    public uint CidadaoId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [Column("valor", TypeName = "decimal(12,2)")]
    public decimal? Valor { get; set; }

    [Required]
    [Column("data_inicio")]
    public DateOnly DataInicio { get; set; }

    [Column("data_fim")]
    public DateOnly? DataFim { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(CidadaoId))]
    public Cidadao Cidadao { get; set; } = null!;
}
