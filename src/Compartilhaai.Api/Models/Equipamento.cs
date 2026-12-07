using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Compartilhaai.Api.Models;

[Table("TB_COMPARTILHAAI_EQUIPAMENTO")]
public class Equipamento
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Categoria { get; set; } = string.Empty; // Ex: Notebook, Smartphone, Monitor

    [MaxLength(100)]
    public string NumeroSerie { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string EstadoConservacao { get; set; } = string.Empty; // Novo, Bom, Danificado

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "AguardandoDescarte"; // AguardandoDescarte, EmInspecao, AptoReuso, Reciclado

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public ICollection<Descarte> Descartes { get; set; } = new List<Descarte>();
    public ICollection<Inspecao> Inspecoes { get; set; } = new List<Inspecao>();
}