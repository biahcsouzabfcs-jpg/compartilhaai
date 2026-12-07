using Compartilhaai.Api.Data.Contexts;
using Compartilhaai.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Compartilhaai.Api.Data.Repository;

public class NotificacaoRepository(DatabaseContext context) : INotificacaoRepository
{
    public async Task<IEnumerable<NotificacaoModel>> GetAllAsync(int page, int size)
    {
        return await context.Notificacoes
            .AsNoTracking()
            .OrderByDescending(n => n.DataEnvio)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<NotificacaoModel?> GetByIdAsync(long id)
    {
        return await context.Notificacoes
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.NotificacaoId == id);
    }

    public async Task AddAsync(NotificacaoModel notificacao)
    {
        await context.Notificacoes.AddAsync(notificacao);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(NotificacaoModel notificacao)
    {
        context.Notificacoes.Update(notificacao);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(NotificacaoModel notificacao)
    {
        context.Notificacoes.Remove(notificacao);
        await context.SaveChangesAsync();
    }
}