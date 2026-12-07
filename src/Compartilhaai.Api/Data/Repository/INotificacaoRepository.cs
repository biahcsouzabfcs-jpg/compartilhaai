using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Data.Repository;

public interface INotificacaoRepository
{
    Task<IEnumerable<NotificacaoModel>> GetAllAsync(int page, int size);
    Task<NotificacaoModel?> GetByIdAsync(long id);
    Task AddAsync(NotificacaoModel notificacao);
    Task UpdateAsync(NotificacaoModel notificacao);
    Task DeleteAsync(NotificacaoModel notificacao);
}