using Microsoft.Extensions.Caching.Memory;

namespace QuantFold.Api.Security;

/// <summary>
/// 登录失败退避（账号维度）：同一邮箱连续失败达到阈值后按指数退避锁定，成功登录立即清零。
/// 与按 IP 的 RateLimiter 策略互补：IP 维度挡批量爆破，账号维度挡针对单账号的 PBKDF2 重计算。
/// 状态放内存缓存（带条目上限），重启后失效，不落库。
/// </summary>
public sealed class LoginThrottle(IMemoryCache cache)
{
    private const int FailuresBeforeLock = 5;
    private static readonly TimeSpan FailureWindow = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan BaseLockout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan MaxLockout = TimeSpan.FromMinutes(15);

    /// <summary>是否允许本次登录尝试；不允许时给出建议的 Retry-After。</summary>
    public bool TryAcquire(string email, out TimeSpan retryAfter)
    {
        retryAfter = TimeSpan.Zero;
        if (!TryGetState(email, out var state))
            return true;

        lock (state)
        {
            var now = DateTimeOffset.UtcNow;
            if (now - state.LastFailureAtUtc > FailureWindow || state.LockedUntilUtc <= now)
                return true;

            retryAfter = state.LockedUntilUtc - now;
            return false;
        }
    }

    public void RegisterFailure(string email)
    {
        if (!TryGetState(email, out var state))
        {
            state = new AttemptState();
            cache.Set(StateKey(email), state, new MemoryCacheEntryOptions
            {
                SlidingExpiration = FailureWindow,
                Size = 1
            });
        }

        lock (state)
        {
            var now = DateTimeOffset.UtcNow;
            if (now - state.LastFailureAtUtc > FailureWindow)
                state.Failures = 0;

            state.Failures++;
            state.LastFailureAtUtc = now;

            if (state.Failures >= FailuresBeforeLock)
            {
                // 30s、1m、2m … 最多 15 分钟。
                var step = Math.Min(state.Failures - FailuresBeforeLock, 5);
                var lockoutTicks = Math.Min(BaseLockout.Ticks * (1L << step), MaxLockout.Ticks);
                state.LockedUntilUtc = now.AddTicks(lockoutTicks);
            }
        }
    }

    public void RegisterSuccess(string email) => cache.Remove(StateKey(email));

    private bool TryGetState(string email, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out AttemptState? state)
    {
        if (cache.TryGetValue(StateKey(email), out AttemptState? found) && found is not null)
        {
            state = found;
            return true;
        }

        state = null;
        return false;
    }

    private static string StateKey(string email) => "login-throttle:" + email;

    private sealed class AttemptState
    {
        public int Failures;
        public DateTimeOffset LastFailureAtUtc;
        public DateTimeOffset LockedUntilUtc;
    }
}
