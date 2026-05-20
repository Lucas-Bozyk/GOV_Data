using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("cidadaos")]
public class Cidadao
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Column("pessoa_id")]
    public uint PessoaId { get; set; }

    [MaxLength(20)]
    [Column("nis")]
    public string? Nis { get; set; }

    [MaxLength(20)]
    [Column("sus_numero")]
    public string? SusNumero { get; set; }

    [MaxLength(50)]
    [Column("situacao")]
    public string? Situacao { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(PessoaId))]
    public Pessoa Pessoa { get; set; } = null!;

    public ICollection<AtendimentoSaude> AtendimentosSaude { get; set; } = [];
    public ICollection<Matricula> Matriculas { get; set; } = [];
    public ICollection<Beneficio> Beneficios { get; set; } = [];
}
