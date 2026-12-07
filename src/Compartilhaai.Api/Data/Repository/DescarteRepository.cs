using Compartilhaai.Api.Data.Contexts;
using Compartilhaai.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Compartilhaai.Api.Data.Repository;

public class DescarteRepository(DatabaseContext context) : IDescarteRepository
{
    public async Task<IEnumerable<DescarteModel>> GetAllAsync(int page, int size)
    {
        return await context.Descartes
            .Include(d => d.Equipamento)
            .Include(d => d.PontoColeta)
            .AsNoTracking()
            .OrderByDescending(d => d.DataDescarte)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<DescarteModel?> GetByIdAsync(long id)
    {
        return await context.Descartes
            .Include(d => d.Equipamento)
            .Include(d => d.PontoColeta)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.DescarteId == id);
    }

    public async Task AddAsync(DescarteModel descarte)
    {
        await context.Descartes.AddAsync(descarte);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(DescarteModel descarte)
    {
        context.Descartes.Update(descarte);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(DescarteModel descarte)
    {
        context.Descartes.Remove(descarte);
        await context.SaveChangesAsync();
    }
}