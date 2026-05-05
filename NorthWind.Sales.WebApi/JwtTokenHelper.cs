using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace NorthWind.Sales.WebApi;

public static class JwtTokenHelper
{
    public static string GenerateToken(
        IConfiguration configuration,
        string userId,
        string userName)
    {
        var jwtSection = configuration.GetSection(JwtOptions.SectionKey);

        string securityKey = jwtSection[nameof(JwtOptions.SecurityKey)];
        string issuer = jwtSection[nameof(JwtOptions.ValidIssuer)];
        string audience = jwtSection[nameof(JwtOptions.ValidAudience)];
        int expireInMinutes = int.Parse(jwtSection[nameof(JwtOptions.ExpireInMinutes)] ?? "1440");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, userName)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireInMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}