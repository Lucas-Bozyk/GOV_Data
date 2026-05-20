using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("enderecos")]
public class Endereco
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("logradouro")]
    public string Logradouro { get; set; } = string.Empty;

    [MaxLength(20)]
    [Column("numero")]
    public string? Numero { get; set; }

    [MaxLength(100)]
    [Column("bairro")]
    public string? Bairro { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("cidade")]
    public string Cidade { get; set; } = string.Empty;

    [Required]
    [MaxLength(2)]
    [Column("estado")]
    public string Estado { get; set; } = string.Empty;

    [MaxLength(9)]
    [Column("cep")]
    public string? Cep { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    public ICollection<Pessoa> Pessoas { get; set; } = [];
    public ICollection<Instituicao> Instituicoes { get; set; } = [];
}
