namespace Compartilhaai.Api.Models;

public class NotificacaoModel
{
    public long NotificacaoId { get; set; }
    public string DestinatarioEmail { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public bool Lida { get; set; } = false;
    public DateTime DataEnvio { get; set; } = DateTime.UtcNow;
}