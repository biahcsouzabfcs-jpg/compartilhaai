// src/Compartilhaai.Api/Services/INotificacaoService.cs
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public interface INotificacaoService
{
    Task<IEnumerable<NotificacaoModel>> ListarNotificacoesAsync(int page, int size);
    Task<NotificacaoModel?> ObterNotificacaoPorIdAsync(long id);
    Task EnviarNotificacaoAsync(NotificacaoModel notificacao);
    Task MarcarComoLidaAsync(long id);
    Task DeletarNotificacaoAsync(long id);
}