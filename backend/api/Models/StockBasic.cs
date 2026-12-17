namespace QuantFold.Api.Models;

/// <summary>
/// Tushare stock_basic (doc_id=25) — basic information for every A-share instrument.
/// </summary>
public sealed class StockBasic
{
    public string TsCode { get; set; } = string.Empty;
    public string? Symbol { get; set; }
    public string? Name { get; set; }
    public string? Area { get; set; }
    public string? Industry { get; set; }
    public string? Fullname { get; set; }
    public string? Enname { get; set; }
    public string? Cnspell { get; set; }
    public string? Market { get; set; }
    public string? Exchange { get; set; }
    public string? CurrType { get; set; }
    public string? ListStatus { get; set; }
    public string? ListDate { get; set; }
    public string? DelistDate { get; set; }
    public string? IsHs { get; set; }
    public string? ActName { get; set; }
    public string? ActEntType { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}
