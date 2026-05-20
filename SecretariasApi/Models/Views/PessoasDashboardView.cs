using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Views;

[Keyless]
public class PessoasDashboardView
{
    [Column("total_pessoas")]
    public int TotalPessoas { get; set; }

    [Column("total_colaboradores")]
    public int TotalColaboradores { get; set; }

    [Column("total_cidadaos")]
    public int TotalCidadaos { get; set; }
}
