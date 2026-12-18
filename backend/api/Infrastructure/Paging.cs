using Microsoft.EntityFrameworkCore;

namespace QuantFold.Api.Infrastructure;

/// <summary>列表接口统一的分页参数校正与执行，避免每个控制器各写一遍 Clamp / Skip / Take。</summary>
public static class Paging
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    /// <summary>把外部传入的分页参数收敛到合法区间。</summary>
    public static (int Page, int PageSize) Normalize(int page, int pageSize, int maxPageSize = MaxPageSize)
        => (Math.Max(1, page), Math.Clamp(pageSize, 1, maxPageSize));

    public static int TotalPages(int total, int pageSize)
        => Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));

    /// <summary>按总数把页码夹到最后一页，避免越界返回空列表。</summary>
    public static int ClampPage(int page, int total, int pageSize)
        => Math.Min(page, TotalPages(total, pageSize));

    /// <summary>统计总数并取出当前页数据；页码越界时自动回退到最后一页。</summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var total = await query.CountAsync(cancellationToken);
        page = ClampPage(page, total, pageSize);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResult<T>(items, total, page, pageSize);
    }
}

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
