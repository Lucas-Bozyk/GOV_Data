using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Views;

[Keyless]
public class DashboardResumoGeralView
{
    [Column("total_secretarias")]
    public int TotalSecretarias { get; set; }

    [Column("total_pessoas")]
    public int TotalPessoas { get; set; }

    [Column("total_colaboradores")]
    public int TotalColaboradores { get; set; }

    [Column("colaboradores_ativos")]
    public int ColaboradoresAtivos { get; set; }

    [Column("total_cidadaos")]
    public int TotalCidadaos { get; set; }

    [Column("total_instituicoes")]
    public int TotalInstituicoes { get; set; }

    [Column("total_contratos")]
    public int TotalContratos { get; set; }
}
