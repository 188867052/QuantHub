using System.ComponentModel.DataAnnotations;

namespace QuantFold.Api.Models;

/// <summary>商品分类（前台筛选分组），由初始化脚本导入，展示顺序按 SortOrder。</summary>
public sealed class OfferCategory
{
    [Key]
    public required string Name { get; set; }
    public int SortOrder { get; set; }
}
