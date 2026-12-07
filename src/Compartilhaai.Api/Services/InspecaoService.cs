// src/Compartilhaai.Api/Services/InspecaoService.cs
using Compartilhaai.Api.Data.Repository;
using Compartilhaai.Api.Exceptions;
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public class InspecaoService(
    IInspecaoRepository inspecaoRepository,
    IEquipamentoRepository equipamentoRepository,
    INotificacaoRepository notificacaoRepository) : IInspecaoService
{
    public Task<IEnumerable<InspecaoModel>> ListarInspecoesAsync(int page, int size)
        => inspecaoRepository.GetAllAsync(page, size);

    public Task<InspecaoModel?> ObterInspecaoPorIdAsync(long id)
        => inspecaoRepository.GetByIdAsync(id);

    public async Task RegistrarInspecaoAsync(InspecaoModel inspecao, string? emailNotificacao = null)
    {
        var equipamento = await equipamentoRepository.GetByIdAsync(inspecao.EquipamentoId)
            ?? throw new ResourceNotFoundException($"Equipamento {inspecao.EquipamentoId} não encontrado.");

        inspecao.DataInspecao = DateTime.UtcNow;
        await inspecaoRepository.AddAsync(inspecao);

        // Regra ESG: atualiza o ciclo de vida do equipamento com base no laudo técnico
        equipamento.Status = inspecao.Resultado == "AprovadoReuso" ? "AptoReuso" : "Reciclado";
        await equipamentoRepository.UpdateAsync(equipamento);

        // Integração interna: gera notificação automática sobre o destino sustentável do item
        if (!string.IsNullOrWhiteSpace(emailNotificacao))
        {
            await notificacaoRepository.AddAsync(new NotificacaoModel
            {
                DestinatarioEmail = emailNotificacao,
                Titulo = $"Laudo ESG concluído: {equipamento.Nome}",
                Mensagem = $"Seu equipamento (S/N {equipamento.NumeroSerie}) foi inspecionado por {inspecao.ResponsavelTecnico}. Destino: {equipamento.Status}.",
                Lida = false,
                DataEnvio = DateTime.UtcNow
            });
        }
    }

    public async Task DeletarInspecaoAsync(long id)
    {
        var inspecao = await inspecaoRepository.GetByIdAsync(id)
            ?? throw new ResourceNotFoundException($"Inspeção {id} não encontrada.");

        await inspecaoRepository.DeleteAsync(inspecao);
    }
}