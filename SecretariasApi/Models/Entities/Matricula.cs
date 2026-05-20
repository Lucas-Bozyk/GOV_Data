using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("matriculas")]
public class Matricula
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("cidadao_id")]
    public uint CidadaoId { get; set; }

    [MaxLength(150)]
    [Column("escola")]
    public string? Escola { get; set; }

    [MaxLength(50)]
    [Column("serie")]
    public string? Serie { get; set; }

    [Column("ano")]
    public short? Ano { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(CidadaoId))]
    public Cidadao Cidadao { get; set; } = null!;
}
