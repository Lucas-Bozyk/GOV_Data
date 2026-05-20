using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("gastos_mensais")]
public class GastoMensal
{
    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [Column("ano")]
    public short Ano { get; set; }

    [Column("mes")]
    public byte Mes { get; set; }

    [Column("total_gasto", TypeName = "decimal(16,2)")]
    public decimal TotalGasto { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(SecretariaId))]
    public Secretaria Secretaria { get; set; } = null!;
}
