using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace QuantFold.Api.Models;

/// <summary>
/// 商品（套餐 / 单项数据）在数据库中的持久化实体。
/// 由后台「商品管理」维护，前台展示与下单计价均以此为准。
/// 列表型字段用 JSON 文本存储，读取时反序列化为 OfferDefinition 供既有逻辑复用。
/// </summary>
public sealed class Offer
{
    [Key]
    public required string Id { get; set; }
    public required string Name { get; set; }
    public OfferKind Kind { get; set; }
    public OfferChannel Channel { get; set; } = OfferChannel.download;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Coverage { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string Billing { get; set; } = string.Empty;
    public string? Tag { get; set; }
    public bool Featured { get; set; }
    public bool Exclusive { get; set; }
    public bool Bundle { get; set; }
    public string? MonthlyNote { get; set; }
    public string? HistoryNote { get; set; }
    public string FeaturesJson { get; set; } = "[]";
    public string DetailJson { get; set; } = "[]";
    public string CreditCategoriesJson { get; set; } = "[]";
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

    public IReadOnlyList<string> Features => ParseList(FeaturesJson);
    public IReadOnlyList<string> Detail => ParseList(DetailJson);
    public IReadOnlyList<string> CreditCategories => ParseList(CreditCategoriesJson);

    public void SetFeatures(IEnumerable<string>? value) => FeaturesJson = ToJson(value);
    public void SetDetail(IEnumerable<string>? value) => DetailJson = ToJson(value);
    public void SetCreditCategories(IEnumerable<string>? value) => CreditCategoriesJson = ToJson(value);

    public OfferDefinition ToDefinition() => new(
        Id, Name, Kind, Channel, Category, Description, Coverage, Price, OriginalPrice,
        Billing, Tag, Featured, Exclusive, Bundle, MonthlyNote, HistoryNote,
        Features, Detail, CreditCategories);

    private static IReadOnlyList<string> ParseList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? (IReadOnlyList<string>)[];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static string ToJson(IEnumerable<string>? value)
        => JsonSerializer.Serialize(value?.ToArray() ?? [], JsonOptions);
}
