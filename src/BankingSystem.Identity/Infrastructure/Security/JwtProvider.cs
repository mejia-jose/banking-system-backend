using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using BankingSystem.Identity.Application.Interfaces;
using BankingSystem.Identity.Domain.Entities;

namespace BankingSystem.Identity.Infrastructure.Security;

/** Clase que implementa la interfaz IJwtProvider para generar tokens JWT **/ 
public class JwtProvider : IJwtProvider
{
    private readonly IConfiguration _configuration;

    public JwtProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /** Permite generar un token JWT para el usuario proporcionado **/ 
    public string Generate(IdentityUser user)
    {
        string secretKey = _configuration["JwtOptions:SecretKey"] ?? throw new InvalidOperationException("JwtOptions:SecretKey is missing.");
        string issuer = _configuration["JwtOptions:Issuer"] ?? throw new InvalidOperationException("JwtOptions:Issuer is missing.");
        string audience = _configuration["JwtOptions:Audience"] ?? throw new InvalidOperationException("JwtOptions:Audience is missing.");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("FullName", user.FullName),
            new Claim("SessionId", user.CurrentSessionId?.ToString() ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
