namespace QuantFold.Api.Models;

/// <summary>
/// 理杏仁「股票信息 API」(cn/company) — A 股公司基础信息。
/// 每只股票以 stockCode 为主键，同步时幂等 upsert。
/// </summary>
public sealed class LixingerCompany
{
    public string StockCode { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Market { get; set; }
    public string? Exchange { get; set; }
    public string? AreaCode { get; set; }
    public string? FsTableType { get; set; }
    public string? IpoDate { get; set; }
    public bool MutualMarketFlag { get; set; }
    public bool MarginTradingFlag { get; set; }
    /// <summary>陆股通标的类型数组（如 ["ha"]），以 JSON 字符串存储。</summary>
    public string? MutualMarkets { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}
