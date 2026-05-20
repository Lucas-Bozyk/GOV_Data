using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("despesas")]
public class Despesa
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

    [Column("categoria_id")]
    public uint? CategoriaId { get; set; }

    [Column("instituicao_id")]
    public uint? InstituicaoId { get; set; }

    [Column("descricao", TypeName = "TEXT")]
    public string? Descricao { get; set; }

    [MaxLength(50)]
    [Column("empenho_numero")]
    public string? EmpenhoNumero { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(SecretariaId))]
    public Secretaria Secretaria { get; set; } = null!;

    [ForeignKey(nameof(CategoriaId))]
    public Categoria? Categoria { get; set; }

    [ForeignKey(nameof(InstituicaoId))]
    public Instituicao? Instituicao { get; set; }
}
