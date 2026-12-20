using System.ComponentModel.DataAnnotations;

namespace QuantFold.Api.Models;

/// <summary>
/// 理杏仁「公司接口」通用落表：所有接口把原始 JSON 行以 (ApiKey, RowKey) 幂等写入。
/// 在线测试时由 DataApiController 用 json_extract 按接口声明字段展开。
/// </summary>
public sealed class LixingerCompanyApiRow
{
    [Key]
    [MaxLength(64)]
    public string ApiKey { get; set; } = string.Empty;

    [Key]
    [MaxLength(128)]
    public string RowKey { get; set; } = string.Empty;

    [MaxLength(24)]
    public string? StockCode { get; set; }

    [MaxLength(32)]
    public string? DataDate { get; set; }

    public string PayloadJson { get; set; } = "{}";

    public DateTime SyncedAtUtc { get; set; }
}
