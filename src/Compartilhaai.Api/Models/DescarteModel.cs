namespace Compartilhaai.Api.Models;

public class DescarteModel
{
    public long DescarteId { get; set; }
    public DateTime DataDescarte { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Registrado"; // Registrado, Coletado, Triado, Concluido
    public string? Observacao { get; set; }
    public double PesoEstimadoKg { get; set; } // Indicador ESG de resíduo eletrônico tratado

    // Relacionamento com Equipamento
    public long EquipamentoId { get; set; }
    public EquipamentoModel? Equipamento { get; set; }

    // Relacionamento com PontoColeta
    public long PontoColetaId { get; set; }
    public PontoColetaModel? PontoColeta { get; set; }
}