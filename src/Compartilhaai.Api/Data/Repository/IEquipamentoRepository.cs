using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Data.Repository;

public interface IEquipamentoRepository
{
    Task<IEnumerable<EquipamentoModel>> GetAllAsync(int page, int size);
    Task<EquipamentoModel?> GetByIdAsync(long id);
    Task AddAsync(EquipamentoModel equipamento);
    Task UpdateAsync(EquipamentoModel equipamento);
    Task DeleteAsync(EquipamentoModel equipamento);
}