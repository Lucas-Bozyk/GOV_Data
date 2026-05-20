using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("secretarias")]
public class Secretaria
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [MaxLength(150)]
    [Column("responsavel")]
    public string? Responsavel { get; set; }

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    // ── Navegação ─────────────────────────────────────────────────────────────

    public ICollection<Colaborador> Colaboradores { get; set; } = [];
    public ICollection<InstituicaoSecretaria> InstituicoesSecretarias { get; set; } = [];
    public ICollection<Despesa> Despesas { get; set; } = [];
    public ICollection<Receita> Receitas { get; set; } = [];
    public ICollection<Orcamento> Orcamentos { get; set; } = [];
    public ICollection<Contrato> Contratos { get; set; } = [];
    public ICollection<GastoMensal> GastosMensais { get; set; } = [];
    public ICollection<AnomaliaGasto> AnomaliasGastos { get; set; } = [];
}
