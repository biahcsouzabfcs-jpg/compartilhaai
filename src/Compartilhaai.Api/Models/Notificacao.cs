using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Compartilhaai.Api.Models;

[Table("TB_COMPARTILHAAI_NOTIFICACAO")]
public class Notificacao
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string DestinatarioEmail { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Mensagem { get; set; } = string.Empty;

    public bool Lida { get; set; } = false;

    public DateTime DataEnvio { get; set; } = DateTime.UtcNow;
}