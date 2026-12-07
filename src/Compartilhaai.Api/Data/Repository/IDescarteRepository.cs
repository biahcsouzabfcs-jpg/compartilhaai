using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Data.Repository;

public interface IDescarteRepository
{
    Task<IEnumerable<DescarteModel>> GetAllAsync(int page, int size);
    Task<DescarteModel?> GetByIdAsync(long id);
    Task AddAsync(DescarteModel descarte);
    Task UpdateAsync(DescarteModel descarte);
    Task DeleteAsync(DescarteModel descarte);
}