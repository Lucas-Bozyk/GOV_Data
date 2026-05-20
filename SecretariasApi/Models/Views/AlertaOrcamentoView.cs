using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Views;

[Keyless]
public class AlertaOrcamentoView
{
    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [Column("secretaria")]
    public string Secretaria { get; set; } = string.Empty;

    [Column("ano")]
    public short Ano { get; set; }

    [Column("valor_aprovado", TypeName = "decimal(18,2)")]
    public decimal ValorAprovado { get; set; }

    [Column("valor_executado", TypeName = "decimal(18,2)")]
    public decimal ValorExecutado { get; set; }

    [Column("excedente", TypeName = "decimal(18,2)")]
    public decimal Excedente { get; set; }

    [Column("percentual_usado", TypeName = "decimal(8,2)")]
    public decimal PercentualUsado { get; set; }

    [Column("tipo_alerta")]
    public string TipoAlerta { get; set; } = string.Empty;
}
