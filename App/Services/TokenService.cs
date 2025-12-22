using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using App.Data;
using App.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace App.Services;

public interface ITokenService
{
    Task<string> CreateJwtToken(User user);
}

public class TokenService(JwtOptions options, UserManager<User> userManager) : ITokenService
{
    public async Task<string> CreateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email!)
        };

        var roles = await userManager.GetRolesAsync(user);

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = options.Issuer,

            Audience = options.Audience,

            Subject = new ClaimsIdentity
            (
                claims
            ),

            Expires = DateTime.UtcNow.AddMinutes(options.LifeTime),

            SigningCredentials = new SigningCredentials
            (
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
                SecurityAlgorithms.HmacSha256
            ),
        };
        SecurityToken securityToken = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(securityToken);
    }
}