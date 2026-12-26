using Microsoft.EntityFrameworkCore;

namespace QuantHub.Api.Infrastructure;

/// <summary>
/// 数据库查询分页辅助：分页参数归一化/夹取统一委托 <c>SharedKit.Web.Paging</c>，
/// 这里只补充 EF Core 的 IQueryable 扩展（先 Count 再 Skip/Take）。
/// </summary>
public static class PagingExtensions
{
    /// <summary>统计总数并取出当前页数据；页码越界时自动回退到最后一页。</summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default,
        int maxPageSize = SharedKit.Web.Paging.MaxPageSize)
    {
        (page, pageSize) = SharedKit.Web.Paging.Normalize(page, pageSize, maxPageSize);
        var total = await query.CountAsync(cancellationToken);
        page = SharedKit.Web.Paging.ClampPage(page, total, pageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResult<T>(items, total, page, pageSize);
    }
}
