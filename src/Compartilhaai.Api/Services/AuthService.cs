// src/Compartilhaai.Api/Services/AuthService.cs
using Compartilhaai.Api.Models;

namespace Compartilhaai.Api.Services;

public class AuthService : IAuthService
{
    private readonly List<UserModel> _users =
    [
        new UserModel { UserId = 1, Username = "operador01", Password = "password123", Role = "operador" },
        new UserModel { UserId = 2, Username = "analista01", Password = "password123", Role = "analista" },
        new UserModel { UserId = 3, Username = "gerente01", Password = "password123", Role = "gerente" }
    ];

    public UserModel? Authenticate(string username, string password)
    {
        return _users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }
}