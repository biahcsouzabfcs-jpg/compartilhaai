using Compartilhaai.Api.Data.Contexts;
using Compartilhaai.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Compartilhaai.Api.Data.Repository;

public class PontoColetaRepository(DatabaseContext context) : IPontoColetaRepository
{
    public async Task<IEnumerable<PontoColetaModel>> GetAllAsync(int page, int size)
    {
        return await context.PontosColeta
            .AsNoTracking()
            .OrderBy(p => p.PontoColetaId)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<PontoColetaModel?> GetByIdAsync(long id)
    {
        return await context.PontosColeta
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PontoColetaId == id);
    }

    public async Task AddAsync(PontoColetaModel pontoColeta)
    {
        await context.PontosColeta.AddAsync(pontoColeta);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PontoColetaModel pontoColeta)
    {
        context.PontosColeta.Update(pontoColeta);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(PontoColetaModel pontoColeta)
    {
        context.PontosColeta.Remove(pontoColeta);
        await context.SaveChangesAsync();
    }
}