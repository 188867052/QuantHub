using System.Security.Cryptography;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// 客户 API token 的生成与校验。token 形如 qf_&lt;64 位十六进制&gt;，
/// 数据库只存 SHA-256 哈希，明文仅在审批通过时返回一次。
/// </summary>
public static class ClientTokenService
{
    public const string Prefix = "qf_";

    /// <summary>生成明文 token（qf_ + 32 字节随机数）与其哈希。</summary>
    public static (string Plain, string Hash, string DisplayPrefix) Generate()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        var body = Convert.ToHexString(bytes).ToLowerInvariant();
        var plain = Prefix + body;
        return (plain, Hash(plain), Prefix + body[..8]);
    }

    /// <summary>token 的 SHA-256 哈希（小写十六进制）。</summary>
    public static string Hash(string token)
        => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token))).ToLowerInvariant();

    /// <summary>判断一个字符串是否是本平台的客户 token（区别于登录 JWT）。</summary>
    public static bool IsClientToken(string? value)
        => value is not null
            && value.StartsWith(Prefix, StringComparison.Ordinal)
            && value.Length == Prefix.Length + 64;

    /// <summary>从 Authorization 头或 api_key 查询参数里提取客户 token。</summary>
    public static string? Extract(Microsoft.AspNetCore.Http.HttpContext http)
    {
        // 优先 api_key 查询参数（文档示例常用），其次 X-API-Key 头，最后 Bearer。
        var queryKey = http.Request.Query["api_key"].ToString();
        if (IsClientToken(queryKey)) return queryKey;

        var headerKey = http.Request.Headers["X-API-Key"].ToString();
        if (IsClientToken(headerKey)) return headerKey;

        var authorization = http.Request.Headers.Authorization.ToString();
        if (authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var bearer = authorization["Bearer ".Length..].Trim();
            if (IsClientToken(bearer)) return bearer;
        }
        return null;
    }
}
