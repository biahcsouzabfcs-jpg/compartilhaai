// src/Compartilhaai.Api/Services/IEquipamentoService.cs
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public interface IEquipamentoService
{
    Task<IEnumerable<EquipamentoModel>> ListarEquipamentosAsync(int page, int size);
    Task<EquipamentoModel?> ObterEquipamentoPorIdAsync(long id);
    Task CriarEquipamentoAsync(EquipamentoModel equipamento);
    Task AtualizarEquipamentoAsync(EquipamentoModel equipamento);
    Task DeletarEquipamentoAsync(long id);
}