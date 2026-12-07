namespace Compartilhaai.Api.Models;

public class EquipamentoModel
{
    public long EquipamentoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty; // Ex: Notebook, Smartphone, Monitor
    public string NumeroSerie { get; set; } = string.Empty;
    public string EstadoConservacao { get; set; } = string.Empty; // Novo, Bom, Danificado
    public string Status { get; set; } = "AguardandoDescarte"; // AguardandoDescarte, EmInspecao, AptoReuso, Reciclado
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public List<DescarteModel> Descartes { get; set; } = new();
    public List<InspecaoModel> Inspecoes { get; set; } = new();
}