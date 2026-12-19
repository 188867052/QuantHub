namespace QuantFold.Api.Models;

/// <summary>
/// 理杏仁「美股指数」(us/index/tracking-fund) — 跟踪某指数的基金列表。
/// 按 (指数代码, 基金代码) 复合主键幂等 upsert。
/// </summary>
public sealed class LixingerUsIndexTrackingFund
{
    /// <summary>所属指数代码，如 .INX。</summary>
    public string IndexCode { get; set; } = string.Empty;
    /// <summary>基金代码，如 006075。</summary>
    public string StockCode { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? ShortName { get; set; }
    public string? AreaCode { get; set; }
    public string? Market { get; set; }
    public string? Exchange { get; set; }
    public string? ExchangeType { get; set; }
    public double? AssetScale { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}
