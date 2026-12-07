// src/Compartilhaai.Api/Services/DescarteService.cs
using Compartilhaai.Api.Data.Repository;
using Compartilhaai.Api.Exceptions;
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public class DescarteService(
    IDescarteRepository descarteRepository,
    IEquipamentoRepository equipamentoRepository,
    IPontoColetaRepository pontoColetaRepository) : IDescarteService
{
    public Task<IEnumerable<DescarteModel>> ListarDescartesAsync(int page, int size)
        => descarteRepository.GetAllAsync(page, size);

    public Task<DescarteModel?> ObterDescartePorIdAsync(long id)
        => descarteRepository.GetByIdAsync(id);

    public async Task RegistrarDescarteAsync(DescarteModel descarte)
    {
        var equipamento = await equipamentoRepository.GetByIdAsync(descarte.EquipamentoId)
            ?? throw new ResourceNotFoundException($"Equipamento {descarte.EquipamentoId} não encontrado.");

        var pontoColeta = await pontoColetaRepository.GetByIdAsync(descarte.PontoColetaId)
            ?? throw new ResourceNotFoundException($"Ponto de coleta {descarte.PontoColetaId} não encontrado.");

        if (!pontoColeta.Ativo)
            throw new BusinessException($"O ponto de coleta '{pontoColeta.Nome}' está inativo e não aceita novos descartes.");

        descarte.DataDescarte = DateTime.UtcNow;
        descarte.Status = "Registrado";
        await descarteRepository.AddAsync(descarte);

        // Regra ESG: atualiza o status do equipamento para triagem técnica
        equipamento.Status = "EmInspecao";
        await equipamentoRepository.UpdateAsync(equipamento);
    }

    public async Task AtualizarDescarteAsync(DescarteModel descarte)
    {
        var existente = await descarteRepository.GetByIdAsync(descarte.DescarteId)
            ?? throw new ResourceNotFoundException($"Descarte {descarte.DescarteId} não encontrado.");

        descarte.DataDescarte = existente.DataDescarte;
        await descarteRepository.UpdateAsync(descarte);
    }

    public async Task DeletarDescarteAsync(long id)
    {
        var descarte = await descarteRepository.GetByIdAsync(id)
            ?? throw new ResourceNotFoundException($"Descarte {id} não encontrado.");

        await descarteRepository.DeleteAsync(descarte);
    }
}