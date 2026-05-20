using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecretariasApi.Models.Entities;

[Table("logs_acesso")]
public class LogAcesso
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("usuario")]
    public string Usuario { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("acao")]
    public string Acao { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("tabela")]
    public string? Tabela { get; set; }

    [Column("data")]
    public DateTime Data { get; set; } = DateTime.Now;
}
