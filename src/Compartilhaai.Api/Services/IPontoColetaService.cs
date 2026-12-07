// src/Compartilhaai.Api/Services/IPontoColetaService.cs
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public interface IPontoColetaService
{
    Task<IEnumerable<PontoColetaModel>> ListarPontosColetaAsync(int page, int size);
    Task<PontoColetaModel?> ObterPontoColetaPorIdAsync(long id);
    Task CriarPontoColetaAsync(PontoColetaModel pontoColeta);
    Task AtualizarPontoColetaAsync(PontoColetaModel pontoColeta);
    Task DeletarPontoColetaAsync(long id);
}