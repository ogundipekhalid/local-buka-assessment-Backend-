using System.Security.Claims;
using System.Text;
using LocalBuka.Application.Contracts.Services;
using LocalBuka.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LocalBuka.Infrastructure.Services;

public class TokenService(IConfiguration config) : ITokenService
{
    public string Create(User user) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = "LocalBuka",
        Audience = "LocalBuka",
        Subject = new ClaimsIdentity([new Claim("sub", user.Id.ToString())]),
        Expires = DateTime.UtcNow.AddHours(12),
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
            SecurityAlgorithms.HmacSha256)
    });
}
