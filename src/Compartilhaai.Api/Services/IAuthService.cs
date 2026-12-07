// src/Compartilhaai.Api/Services/IAuthService.cs
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public interface IAuthService
{
    UserModel? Authenticate(string username, string password);
}