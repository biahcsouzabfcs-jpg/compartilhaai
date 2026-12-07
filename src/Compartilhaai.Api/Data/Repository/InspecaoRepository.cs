using Compartilhaai.Api.Data.Contexts;
using Compartilhaai.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Compartilhaai.Api.Data.Repository;

public class InspecaoRepository(DatabaseContext context) : IInspecaoRepository
{
    public async Task<IEnumerable<InspecaoModel>> GetAllAsync(int page, int size)
    {
        return await context.Inspecoes
            .Include(i => i.Equipamento)
            .AsNoTracking()
            .OrderByDescending(i => i.DataInspecao)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<InspecaoModel?> GetByIdAsync(long id)
    {
        return await context.Inspecoes
            .Include(i => i.Equipamento)
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.InspecaoId == id);
    }

    public async Task AddAsync(InspecaoModel inspecao)
    {
        await context.Inspecoes.AddAsync(inspecao);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(InspecaoModel inspecao)
    {
        context.Inspecoes.Update(inspecao);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(InspecaoModel inspecao)
    {
        context.Inspecoes.Remove(inspecao);
        await context.SaveChangesAsync();
    }
}