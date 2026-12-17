using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace QuantFold.Api.Models;

public sealed class TokenService(IConfiguration configuration)
{
    /// <summary>Claim holding a fingerprint of the password hash; changes when the password changes.</summary>
    public const string PasswordStampClaim = "pwd_stamp";

    /// <summary>Short, stable fingerprint of a password hash used to invalidate tokens after a password change.</summary>
    public static string PasswordStamp(string passwordHash)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(passwordHash)))[..32].ToLowerInvariant();

    public string Create(SiteUser user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(PasswordStampClaim, PasswordStamp(user.PasswordHash))
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
