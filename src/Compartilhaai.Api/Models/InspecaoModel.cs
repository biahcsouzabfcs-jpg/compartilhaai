namespace Compartilhaai.Api.Models;

public class InspecaoModel
{
    public long InspecaoId { get; set; }
    public string ResponsavelTecnico { get; set; } = string.Empty;
    public string Resultado { get; set; } = string.Empty; // AprovadoReuso, EncaminhadoReciclagem, DescarteEspecial
    public string? LaudoTecnico { get; set; }
    public DateTime DataInspecao { get; set; } = DateTime.UtcNow;

    // Relacionamento com Equipamento
    public long EquipamentoId { get; set; }
    public EquipamentoModel? Equipamento { get; set; }
}