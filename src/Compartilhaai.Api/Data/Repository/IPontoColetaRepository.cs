using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Data.Repository;

public interface IPontoColetaRepository
{
    Task<IEnumerable<PontoColetaModel>> GetAllAsync(int page, int size);
    Task<PontoColetaModel?> GetByIdAsync(long id);
    Task AddAsync(PontoColetaModel pontoColeta);
    Task UpdateAsync(PontoColetaModel pontoColeta);
    Task DeleteAsync(PontoColetaModel pontoColeta);
}