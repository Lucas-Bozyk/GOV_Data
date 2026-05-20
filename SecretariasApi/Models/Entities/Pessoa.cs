using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("pessoas")]
public class Pessoa
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(14)]
    [Column("cpf")]
    public string Cpf { get; set; } = string.Empty;

    [Column("data_nascimento")]
    public DateOnly? DataNascimento { get; set; }

    [MaxLength(1)]
    [Column("sexo")]
    public string? Sexo { get; set; }

    [MaxLength(20)]
    [Column("telefone")]
    public string? Telefone { get; set; }

    [MaxLength(150)]
    [Column("email")]
    public string? Email { get; set; }

    [Column("endereco_id")]
    public uint? EnderecoId { get; set; }

    [Required]
    [Column("tipo_pessoa")]
    public string TipoPessoa { get; set; } = "cidadao";

    // ── Navegação ─────────────────────────────────────────────────────────────

    [ForeignKey(nameof(EnderecoId))]
    public Endereco? Endereco { get; set; }

    public Colaborador? Colaborador { get; set; }
    public Cidadao? Cidadao { get; set; }
}
