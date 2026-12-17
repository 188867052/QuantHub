using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services;

/// <summary>
/// 商品目录服务：数据完全来自数据库 Offers 表（由初始化脚本导入、后台商品管理维护）。
/// 提供上架过滤与分类清单，供前台展示与订单计价复用。
/// </summary>
public sealed class OfferPricingService(AppDbContext db)
{
    /// <summary>全部商品（含下架），按展示顺序，供后台商品管理页使用。</summary>
    public async Task<List<Offer>> GetAllOffersAsync(CancellationToken ct = default)
        => await db.Offers.AsNoTracking()
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .ToListAsync(ct);

    /// <summary>仅上架商品（按展示顺序），供前台目录与订单计价使用。</summary>
    public async Task<List<OfferDefinition>> GetActiveOffersAsync(CancellationToken ct = default)
    {
        var offers = await db.Offers.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .ToListAsync(ct);
        return offers.Select(x => x.ToDefinition()).ToList();
    }

    /// <summary>全部商品按 Id 索引（含下架），用于区分「已下架」与「编号无效」。</summary>
    public async Task<IReadOnlyDictionary<string, OfferDefinition>> GetAllByIdAsync(CancellationToken ct = default)
        => (await GetAllOffersAsync(ct)).ToDictionary(x => x.Id, x => x.ToDefinition(), StringComparer.OrdinalIgnoreCase);

    /// <summary>分类清单，按展示顺序。</summary>
    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default)
        => await db.OfferCategories.AsNoTracking()
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Name)
            .Select(x => x.Name)
            .ToListAsync(ct);
}
