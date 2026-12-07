using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Compartilhaai.Api.Models;

[Table("TB_COMPARTILHAAI_INSPECAO")]
public class Inspecao
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    public long EquipamentoId { get; set; }

    [ForeignKey(nameof(EquipamentoId))]
    public Equipamento Equipamento { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string ResponsavelTecnico { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Resultado { get; set; } = string.Empty; // AprovadoReuso, EncaminhadoReciclagem, DescarteEspecial

    [MaxLength(500)]
    public string? LaudoTecnico { get; set; }

    public DateTime DataInspecao { get; set; } = DateTime.UtcNow;
}