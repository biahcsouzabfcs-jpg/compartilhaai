// src/Compartilhaai.Api/Services/NotificacaoService.cs
using Compartilhaai.Api.Data.Repository;
using Compartilhaai.Api.Exceptions;
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public class NotificacaoService(INotificacaoRepository repository) : INotificacaoService
{
    public Task<IEnumerable<NotificacaoModel>> ListarNotificacoesAsync(int page, int size)
        => repository.GetAllAsync(page, size);

    public Task<NotificacaoModel?> ObterNotificacaoPorIdAsync(long id)
        => repository.GetByIdAsync(id);

    public async Task EnviarNotificacaoAsync(NotificacaoModel notificacao)
    {
        notificacao.DataEnvio = DateTime.UtcNow;
        notificacao.Lida = false;
        await repository.AddAsync(notificacao);
    }

    public async Task MarcarComoLidaAsync(long id)
    {
        var notificacao = await repository.GetByIdAsync(id)
            ?? throw new ResourceNotFoundException($"Notificação {id} não encontrada.");

        notificacao.Lida = true;
        await repository.UpdateAsync(notificacao);
    }

    public async Task DeletarNotificacaoAsync(long id)
    {
        var notificacao = await repository.GetByIdAsync(id)
            ?? throw new ResourceNotFoundException($"Notificação {id} não encontrada.");

        await repository.DeleteAsync(notificacao);
    }
}