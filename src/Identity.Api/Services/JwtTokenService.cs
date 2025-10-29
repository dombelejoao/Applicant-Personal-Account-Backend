
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Infrastructure.Auth;

namespace Identity.Api.Services;

public sealed class JwtTokenService(IOptions<JwtOptions> options)
{
    public (string access, DateTimeOffset exp) CreateAccessToken(Guid userId, string role, string email)
    {
        var opt = options.Value;
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opt.Key)), SecurityAlgorithms.HmacSha256);
        var now = DateTimeOffset.UtcNow;
        var token = new JwtSecurityToken(
            issuer: opt.Issuer,
            audience: opt.Audience,
            claims: new [] {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Email, email)
            },
            notBefore: now.UtcDateTime,
            expires: now.AddMinutes(opt.AccessMinutes).UtcDateTime,
            signingCredentials: creds);
        var t = new JwtSecurityTokenHandler().WriteToken(token);
        return (t, now.AddMinutes(opt.AccessMinutes));
    }
}

