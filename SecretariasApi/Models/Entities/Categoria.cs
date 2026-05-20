using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("categorias")]
public class Categoria
{
    [Key]
    [Column("id")]
    public uint Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(50)]
    [Column("tipo")]
    public string? Tipo { get; set; }

    // ── Navegação ─────────────────────────────────────────────────────────────

    public ICollection<Despesa> Despesas { get; set; } = [];
}
