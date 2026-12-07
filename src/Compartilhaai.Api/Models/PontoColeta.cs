using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Compartilhaai.Api.Models;

[Table("TB_COMPARTILHAAI_PONTO_COLETA")]
public class PontoColeta
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Endereco { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required]
    [MaxLength(2)]
    public string Estado { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Cep { get; set; } = string.Empty;

    [MaxLength(100)]
    public string HorarioFuncionamento { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public ICollection<Descarte> Descartes { get; set; } = new List<Descarte>();
}