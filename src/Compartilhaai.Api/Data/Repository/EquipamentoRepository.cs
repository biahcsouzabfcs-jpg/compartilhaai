using Compartilhaai.Api.Data.Contexts;
using Compartilhaai.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Compartilhaai.Api.Data.Repository;

public class EquipamentoRepository(DatabaseContext context) : IEquipamentoRepository
{
    public async Task<IEnumerable<EquipamentoModel>> GetAllAsync(int page, int size)
    {
        return await context.Equipamentos
            .AsNoTracking()
            .OrderBy(e => e.EquipamentoId)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<EquipamentoModel?> GetByIdAsync(long id)
    {
        return await context.Equipamentos
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EquipamentoId == id);
    }

    public async Task AddAsync(EquipamentoModel equipamento)
    {
        await context.Equipamentos.AddAsync(equipamento);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(EquipamentoModel equipamento)
    {
        context.Equipamentos.Update(equipamento);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(EquipamentoModel equipamento)
    {
        context.Equipamentos.Remove(equipamento);
        await context.SaveChangesAsync();
    }
}