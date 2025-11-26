using LojaPedidosApp.Domain.Dtos.Auth;
using LojaPedidosApp.Domain.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LojaPedidosApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IUsuarioRepository _users;
    private readonly IConfiguration _cfg;

    public AuthController(IUsuarioRepository users, IConfiguration cfg)
    {
        _users = users;
        _cfg = cfg;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Senha))
            return BadRequest(new { message = "E-mail e senha são obrigatórios." });

        var u = await _users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
        if (u is null || !PasswordHasher.Verify(dto.Senha, u.SenhaHash))
            return Unauthorized(new { message = "Credenciais inválidas." });

        var jwt = _cfg.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, u.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, u.Email),
            new Claim(ClaimTypes.Name, u.Nome),
            new Claim(ClaimTypes.Role, "User")
        };

        var expires = DateTime.UtcNow.AddMinutes(int.Parse(jwt["ExpiresMinutes"]!));

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return Ok(new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expires,
            Nome = u.Nome,
            Email = u.Email
        });
    }
}
