using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// token 自测：用与真实数据接口相同的规则校验 token（格式→哈希匹配→启用→未过期→配额），
/// 但只读、不记录调用日志、不累积 CallCount，因此测试不会消耗配额。
/// </summary>
public sealed class TokenTestService(AppDbContext db, IConfiguration configuration)
{
    private const int DefaultClientDailyLimit = 5000;

    /// <param name="plain">待测试的明文 token</param>
    /// <param name="ownerEmail">非空时只承认属于该邮箱的 token（客户自测用，避免测到他人 token）</param>
    public async Task<TokenTestResult> TestAsync(string? plain, string? ownerEmail, CancellationToken ct)
    {
        if (!ClientTokenService.IsClientToken(plain))
            return new TokenTestResult(false, "格式不正确：token 应为 qf_ 开头的 67 位字符串。", null);

        var hash = ClientTokenService.Hash(plain!);
        var token = await db.ClientTokens.AsNoTracking()
            .FirstOrDefaultAsync(item => item.TokenHash == hash, ct);
        if (token is null)
            return new TokenTestResult(false, "token 不存在或已被撤销。", null);

        if (ownerEmail is not null
            && !string.Equals(token.Email, ownerEmail, StringComparison.OrdinalIgnoreCase))
            return new TokenTestResult(false, "该 token 不属于当前登录邮箱。", null);

        var now = DateTimeOffset.UtcNow;
        if (!token.IsEnabled)
            return new TokenTestResult(false, "token 已被停用。", token.Email, token.TokenPrefix, token.ExpiresAtUtc);
        if (token.ExpiresAtUtc <= now)
            return new TokenTestResult(false, "token 已过期。", token.Email, token.TokenPrefix, token.ExpiresAtUtc);

        var limit = configuration.GetValue("DataApi:ClientDailyLimit", DefaultClientDailyLimit);
        var todayStartMs = BeijingTime.TodayStartMs;
        long todayCalls = 0;
        if (limit > 0)
        {
            todayCalls = await db.DataApiCallLogs.AsNoTracking().CountAsync(
                item => item.UserEmail == token.Email
                    && item.CalledAtUnixMs >= todayStartMs
                    && item.StatusCode != StatusCodes.Status429TooManyRequests,
                ct);
        }
        var remaining = limit > 0 ? Math.Max(0, limit - todayCalls) : -1; // -1 表示不限
        var allowed = limit <= 0 || todayCalls < limit;
        var message = allowed
            ? (limit > 0 ? $"token 有效，今日剩余 {remaining} 次调用额度。" : "token 有效，调用额度不限。")
            : $"token 有效但今日调用额度已用完（{limit} 次），请明天再试。";

        return new TokenTestResult(allowed, message, token.Email, token.TokenPrefix,
            token.ExpiresAtUtc, true, limit, todayCalls, remaining);
    }
}

public sealed record TokenTestResult(
    bool Valid,
    string Message,
    string? Email,
    string? TokenPrefix = null,
    DateTimeOffset? ExpiresAtUtc = null,
    bool? Matched = null,
    int DailyLimit = 0,
    long TodayCalls = 0,
    long RemainingToday = 0);
