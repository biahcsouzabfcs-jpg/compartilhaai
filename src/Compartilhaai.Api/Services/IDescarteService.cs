// src/Compartilhaai.Api/Services/IDescarteService.cs
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public interface IDescarteService
{
    Task<IEnumerable<DescarteModel>> ListarDescartesAsync(int page, int size);
    Task<DescarteModel?> ObterDescartePorIdAsync(long id);
    Task RegistrarDescarteAsync(DescarteModel descarte);
    Task AtualizarDescarteAsync(DescarteModel descarte);
    Task DeletarDescarteAsync(long id);
}