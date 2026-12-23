using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Infrastructure.Services;

public class JwtTokenService : IJwtService
{
    private readonly SymmetricSecurityKey key;

    public JwtTokenService(SymmetricSecurityKey key)
    {
        this.key = key; 
    }

    public string GenerateToken(int korisnikId, string uloga)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, korisnikId.ToString()),
            new Claim(ClaimTypes.Role, uloga)
        };

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: "MusicLibrary",
            audience: "Katalog",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
