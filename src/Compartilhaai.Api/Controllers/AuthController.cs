using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Compartilhaai.Api.Models;
using Compartilhaai.Api.Services;
using Compartilhaai.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Compartilhaai.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, IConfiguration configuration) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginViewModel login)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var authenticatedUser = authService.Authenticate(login.Username, login.Password);
        if (authenticatedUser == null)
            return Unauthorized(new { message = "Usuário ou senha inválidos." });

        var token = GenerateJwtToken(authenticatedUser);
        return Ok(new { Token = token, Role = authenticatedUser.Role });
    }

    private string GenerateJwtToken(UserModel user)
    {
        var secretKey = configuration["Jwt:Key"] ?? "f+ujXAKHk00L5jlMXo2XhAWawsOoihNP10iAM251LS057+X7uBMQgwPju6yzyePi";
        var keyBytes = Encoding.ASCII.GetBytes(secretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role ?? "operador"),
                new Claim(ClaimTypes.Hash, Guid.NewGuid().ToString())
            ]),
            Expires = DateTime.UtcNow.AddHours(2),
            Issuer = configuration["Jwt:Issuer"] ?? "Compartilhaai.Api",
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(keyBytes),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(securityToken);
    }
}