using System.ComponentModel.DataAnnotations;

namespace Compartilhaai.Api.ViewModels;

public class NotificacaoViewModel
{
    public long NotificacaoId { get; set; }
    public string DestinatarioEmail { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public bool Lida { get; set; }
    public DateTime DataEnvio { get; set; }
}

public class NotificacaoCreateViewModel
{
    [Required(ErrorMessage = "O e-mail do destinatário é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
    [StringLength(150)]
    public string DestinatarioEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A mensagem é obrigatória.")]
    [StringLength(500)]
    public string Mensagem { get; set; } = string.Empty;
}

public class NotificacaoPaginacaoViewModel
{
    public IEnumerable<NotificacaoViewModel> Notificacoes { get; set; } = new List<NotificacaoViewModel>();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => Notificacoes.Count() == PageSize;
    public string PreviousPageUrl => HasPreviousPage ? $"/api/Notificacao?pagina={CurrentPage - 1}&tamanho={PageSize}" : "";
    public string NextPageUrl => HasNextPage ? $"/api/Notificacao?pagina={CurrentPage + 1}&tamanho={PageSize}" : "";
}