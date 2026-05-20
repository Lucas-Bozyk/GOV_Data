using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Views;

[Keyless]
public class ColaboradorPorSecretariaView
{
    [Column("secretaria_id")]
    public uint SecretariaId { get; set; }

    [Column("secretaria")]
    public string Secretaria { get; set; } = string.Empty;

    [Column("total")]
    public int Total { get; set; }

    [Column("ativos")]
    public int Ativos { get; set; }

    [Column("inativos")]
    public int Inativos { get; set; }
}
