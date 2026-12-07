using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Compartilhaai.Api.Models;

[Table("TB_COMPARTILHAAI_DESCARTE")]
public class Descarte
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    public long EquipamentoId { get; set; }

    [ForeignKey(nameof(EquipamentoId))]
    public Equipamento Equipamento { get; set; } = null!;

    [Required]
    public long PontoColetaId { get; set; }

    [ForeignKey(nameof(PontoColetaId))]
    public PontoColeta PontoColeta { get; set; } = null!;

    public DateTime DataDescarte { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Registrado"; // Registrado, Coletado, Triado, Concluido

    [MaxLength(500)]
    public string? Observacao { get; set; }

    // Indicador ESG: peso estimado em kg de resíduo eletrônico evitado/tratado
    public double PesoEstimadoKg { get; set; }
}