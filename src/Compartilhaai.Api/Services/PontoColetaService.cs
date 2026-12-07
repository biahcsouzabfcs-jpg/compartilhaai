// src/Compartilhaai.Api/Services/PontoColetaService.cs
using Compartilhaai.Api.Data.Repository;
using Compartilhaai.Api.Exceptions;
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public class PontoColetaService(IPontoColetaRepository repository) : IPontoColetaService
{
    public Task<IEnumerable<PontoColetaModel>> ListarPontosColetaAsync(int page, int size)
        => repository.GetAllAsync(page, size);

    public Task<PontoColetaModel?> ObterPontoColetaPorIdAsync(long id)
        => repository.GetByIdAsync(id);

    public async Task CriarPontoColetaAsync(PontoColetaModel pontoColeta)
    {
        pontoColeta.Estado = pontoColeta.Estado.ToUpperInvariant();
        await repository.AddAsync(pontoColeta);
    }

    public async Task AtualizarPontoColetaAsync(PontoColetaModel pontoColeta)
    {
        _ = await repository.GetByIdAsync(pontoColeta.PontoColetaId)
            ?? throw new ResourceNotFoundException($"Ponto de coleta {pontoColeta.PontoColetaId} não encontrado.");

        pontoColeta.Estado = pontoColeta.Estado.ToUpperInvariant();
        await repository.UpdateAsync(pontoColeta);
    }

    public async Task DeletarPontoColetaAsync(long id)
    {
        var ponto = await repository.GetByIdAsync(id)
            ?? throw new ResourceNotFoundException($"Ponto de coleta {id} não encontrado.");

        await repository.DeleteAsync(ponto);
    }
}