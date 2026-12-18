namespace QuantFold.Api.Models;

/// <summary>A Baidu Netdisk share link managed from the admin console.</summary>
public sealed class BaiduPanLink
{
    public int Id { get; set; }
    public required string Title { get; set; }
    /// <summary>关联商品（Offers.Id）；一个商品可对应多条链接。</summary>
    public string? OfferId { get; set; }
    public required string Category { get; set; }
    public required string ShareUrl { get; set; }
    public string? ExtractCode { get; set; }
    public string? Description { get; set; }
    public string? FileSize { get; set; }
    /// <summary>链接内数据的起始年份（必填）与月份（可空，留空表示该年年初）。</summary>
    public int? CoverageStartYear { get; set; }
    public int? CoverageStartMonth { get; set; }
    /// <summary>链接内数据的结束年份（必填）与月份（可空，留空表示该年年末）。</summary>
    public int? CoverageEndYear { get; set; }
    public int? CoverageEndMonth { get; set; }
    public bool IsEnabled { get; set; }
    public int SortOrder { get; set; }
    public DateTimeOffset? ExpireAtUtc { get; set; }
    public string? Remark { get; set; }
    /// <summary>Maximum number of visits allowed; 0 means unlimited.</summary>
    public int VisitLimit { get; set; }
    public int VisitCount { get; set; }
    public DateTimeOffset? LastVisitedAtUtc { get; set; }
    /// <summary>Whether the most recent manual check found the share link invalid (unopenable).</summary>
    public bool IsInvalid { get; set; }
    /// <summary>valid / invalid / unknown; null means never checked.</summary>
    public string? CheckStatus { get; set; }
    public string? CheckMessage { get; set; }
    public int? CheckHttpStatus { get; set; }
    public DateTimeOffset? LastCheckedAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public string? CreatedByEmail { get; set; }
}
