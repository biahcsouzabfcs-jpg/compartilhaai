namespace Compartilhaai.Api.Models;

public class PontoColetaModel
{
    public long PontoColetaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public string HorarioFuncionamento { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;

    public List<DescarteModel> Descartes { get; set; } = new();
}