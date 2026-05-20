using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Views;

[Keyless]
public class FinanceiroPorSecretariaView
{
    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [Column("secretaria")]
    public string Secretaria { get; set; } = string.Empty;

    [Column("total_despesas", TypeName = "decimal(18,2)")]
    public decimal TotalDespesas { get; set; }

    [Column("total_receitas", TypeName = "decimal(18,2)")]
    public decimal TotalReceitas { get; set; }

    [Column("saldo", TypeName = "decimal(18,2)")]
    public decimal Saldo { get; set; }
}
