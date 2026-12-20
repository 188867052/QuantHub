namespace QuantFold.Api.Services.Sync;

/// <summary>
/// Tushare API connection settings. Bound from the "Tushare" configuration section;
/// override on the server with environment variables Tushare__BaseUrl / Tushare__Token
/// (kept in /etc/qdcdata/qdcdata.env, outside the repo).
/// </summary>
public sealed class TushareOptions
{
    public const string SectionName = "Tushare";

    public string BaseUrl { get; set; } = "http://api.tushare.pro";
    public string Token { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 60;
    public int PageLimit { get; set; } = 6000;
}

/// <summary>
/// 生效的 Tushare 连接参数（由系统变量表解析得出，appsettings 仅作回退）。
/// RequestsPerSecond 为调用限流上限，默认 2 次/秒。
/// </summary>
public sealed record TushareConnection(
    string BaseUrl, string Token, int TimeoutSeconds, int PageLimit,
    int RequestsPerSecond = ApiRateLimiter.DefaultRequestsPerSecond);
