// src/Compartilhaai.Api/Services/IInspecaoService.cs
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public interface IInspecaoService
{
    Task<IEnumerable<InspecaoModel>> ListarInspecoesAsync(int page, int size);
    Task<InspecaoModel?> ObterInspecaoPorIdAsync(long id);
    Task RegistrarInspecaoAsync(InspecaoModel inspecao, string? emailNotificacao = null);
    Task DeletarInspecaoAsync(long id);
}