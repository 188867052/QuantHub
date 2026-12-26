using System.Security.Claims;
using SharedKit.Security;

namespace QuantHub.Api.Models;

/// <summary>
/// 薄适配层：JWT 签发与校验参数由共享组件 <see cref="JwtTokenService"/> 提供，
/// 这里只保留 quant-hub 的业务 claims（密码戳 pwd_stamp、SSO 会话 sso_sid）。
/// </summary>
public sealed class TokenService
{
    /// <summary>Claim holding a fingerprint of the password hash; changes when the password changes.</summary>
    public const string PasswordStampClaim = JwtTokenService.PasswordStampClaim;

    /// <summary>SSO session hash; SSO-issued tokens are revoked together on global logout.</summary>
    public const string SsoSessionClaim = "sso_sid";

    private readonly JwtTokenService _jwt;

    public TokenService(IConfiguration configuration)
    {
        _jwt = new JwtTokenService(CreateOptions(configuration));
    }

    /// <summary>从配置读取 Jwt:Key / Jwt:Issuer / Jwt:Audience，统一有效期 8 小时、时钟偏差 30 秒。</summary>
    public static JwtOptions CreateOptions(IConfiguration configuration) => new()
    {
        Key = configuration["Jwt:Key"]!,
        Issuer = configuration["Jwt:Issuer"] ?? string.Empty,
        Audience = configuration["Jwt:Audience"] ?? string.Empty,
        ExpiresHours = 8,
        ClockSkew = TimeSpan.FromSeconds(30)
    };

    /// <summary>Short, stable fingerprint of a password hash used to invalidate tokens after a password change.</summary>
    public static string PasswordStamp(string passwordHash) => JwtTokenService.PasswordStamp(passwordHash);

    public string Create(SiteUser user, string? ssoSessionHash = null)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(PasswordStampClaim, PasswordStamp(user.PasswordHash))
        };
        if (!string.IsNullOrWhiteSpace(ssoSessionHash))
            claims.Add(new Claim(SsoSessionClaim, ssoSessionHash));
        return _jwt.CreateToken(claims, DateTime.UtcNow.AddHours(8));
    }
}
