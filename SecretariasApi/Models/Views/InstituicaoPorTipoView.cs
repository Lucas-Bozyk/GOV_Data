using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Views;

[Keyless]
public class InstituicaoPorTipoView
{
    [Column("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [Column("total")]
    public int Total { get; set; }

    [Column("ativas")]
    public int Ativas { get; set; }
}
