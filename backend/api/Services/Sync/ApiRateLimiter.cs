namespace QuantFold.Api.Services.Sync;

/// <summary>
/// 进程级接口调用限流器。按数据源分桶，用「滑动间隔」保证同一桶内任意两次请求
/// 之间至少间隔 1000/rps 毫秒，等价于每秒最多 rps 次。
/// 单例：所有 Client / Job 共享同一状态，因此多个并发同步任务也受同一上限约束。
/// 每秒次数由调用方传入（来自系统变量，后台改完下次请求即生效），无需重启。
/// </summary>
public sealed class ApiRateLimiter
{
    public const string Tushare = "tushare";
    public const string Lixinger = "lixinger";

    public const int DefaultRequestsPerSecond = 2;
    public const int MinRequestsPerSecond = 1;
    public const int MaxRequestsPerSecond = 100;

    private readonly object _gate = new();
    private readonly Dictionary<string, DateTime> _nextAllowed = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>把外部配置规范到合法范围；非法值回退到默认 2 次/秒。</summary>
    public static int Normalize(int requestsPerSecond)
        => requestsPerSecond < MinRequestsPerSecond
            ? DefaultRequestsPerSecond
            : Math.Min(requestsPerSecond, MaxRequestsPerSecond);

    /// <summary>获取一个请求许可：必要时异步等待，直到满足速率限制。</summary>
    public async Task AcquireAsync(string bucket, int requestsPerSecond, CancellationToken ct = default)
    {
        var intervalMs = 1000.0 / Normalize(requestsPerSecond);
        TimeSpan delay;
        lock (_gate)
        {
            var now = DateTime.UtcNow;
            var next = _nextAllowed.TryGetValue(bucket, out var last) && last > now ? last : now;
            delay = next - now;
            _nextAllowed[bucket] = next.AddMilliseconds(intervalMs);
        }
        if (delay > TimeSpan.Zero)
            await Task.Delay(delay, ct);
    }
}
