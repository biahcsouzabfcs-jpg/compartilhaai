using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Data.Repository;

public interface IInspecaoRepository
{
    Task<IEnumerable<InspecaoModel>> GetAllAsync(int page, int size);
    Task<InspecaoModel?> GetByIdAsync(long id);
    Task AddAsync(InspecaoModel inspecao);
    Task UpdateAsync(InspecaoModel inspecao);
    Task DeleteAsync(InspecaoModel inspecao);
}