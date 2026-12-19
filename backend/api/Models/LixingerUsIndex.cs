namespace QuantFold.Api.Models;

/// <summary>
/// 理杏仁「美股指数 API」(us/index) — 指数基础信息。
/// 每个指数以 stockCode 为主键，同步时幂等 upsert。
/// </summary>
public sealed class LixingerUsIndex
{
    public string StockCode { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? AreaCode { get; set; }
    public string? Market { get; set; }
    public string? Currency { get; set; }
    public string? FsTableType { get; set; }
    public string? Source { get; set; }
    public string? LaunchDate { get; set; }
    public string? CalculationMethod { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}
