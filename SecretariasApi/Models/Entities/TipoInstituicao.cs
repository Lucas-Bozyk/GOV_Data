using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("tipos_instituicao")]
public class TipoInstituicao
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Column("descricao", TypeName = "TEXT")]
    public string? Descricao { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    public ICollection<Instituicao> Instituicoes { get; set; } = [];
}
