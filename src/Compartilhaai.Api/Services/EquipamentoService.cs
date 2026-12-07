// src/Compartilhaai.Api/Services/EquipamentoService.cs
using Compartilhaai.Api.Data.Repository;
using Compartilhaai.Api.Exceptions;
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public class EquipamentoService(IEquipamentoRepository repository) : IEquipamentoService
{
    public Task<IEnumerable<EquipamentoModel>> ListarEquipamentosAsync(int page, int size)
        => repository.GetAllAsync(page, size);

    public Task<EquipamentoModel?> ObterEquipamentoPorIdAsync(long id)
        => repository.GetByIdAsync(id);

    public async Task CriarEquipamentoAsync(EquipamentoModel equipamento)
    {
        equipamento.DataCadastro = DateTime.UtcNow;
        equipamento.Status = "AguardandoDescarte";
        await repository.AddAsync(equipamento);
    }

    public async Task AtualizarEquipamentoAsync(EquipamentoModel equipamento)
    {
        var existente = await repository.GetByIdAsync(equipamento.EquipamentoId)
            ?? throw new ResourceNotFoundException($"Equipamento {equipamento.EquipamentoId} não encontrado.");

        equipamento.DataCadastro = existente.DataCadastro;
        await repository.UpdateAsync(equipamento);
    }

    public async Task DeletarEquipamentoAsync(long id)
    {
        var equipamento = await repository.GetByIdAsync(id)
            ?? throw new ResourceNotFoundException($"Equipamento {id} não encontrado.");

        await repository.DeleteAsync(equipamento);
    }
}