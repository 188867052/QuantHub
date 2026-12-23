using System.ComponentModel.DataAnnotations;

namespace QuantHub.Api.Models;

/// <summary>
/// 管理后台对某个商品（套餐 / 单项数据）的运行时覆盖配置。
/// 未配置的行以 OfferCatalog 静态定义为基底；配置了则覆盖价格、原价与上下架状态。
/// </summary>
public sealed class OfferConfig
{
    [Key]
    public required string OfferId { get; set; }
    public decimal? Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; }
}
