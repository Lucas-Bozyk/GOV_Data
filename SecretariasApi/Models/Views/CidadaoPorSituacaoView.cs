using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Views;

[Keyless]
public class CidadaoPorSituacaoView
{
    [Column("situacao")]
    public string Situacao { get; set; } = string.Empty;

    [Column("total")]
    public int Total { get; set; }
}
