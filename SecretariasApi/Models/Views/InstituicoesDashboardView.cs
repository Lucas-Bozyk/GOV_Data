using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Views;

[Keyless]
public class InstituicoesDashboardView
{
    [Column("total_instituicoes")]
    public int TotalInstituicoes { get; set; }

    [Column("ativas")]
    public int Ativas { get; set; }
}
