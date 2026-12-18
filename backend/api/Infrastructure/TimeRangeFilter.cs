using System.Globalization;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// 列表接口通用的 from/to 时间范围过滤。
/// from/to 以 UTC 解析；"to" 传纯日期（yyyy-MM-dd）时表示包含该日全天，
/// 因此上界取次日 00:00 并用严格小于，避免遗漏当日最后一毫秒的记录。
/// </summary>
public static class TimeRangeFilter
{
    private const DateTimeStyles ParseStyles = DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal;

    /// <summary>
    /// 把 unix 毫秒时间戳的边界应用到查询上。返回应用过滤后的查询。
    /// </summary>
    /// <param name="query">待过滤查询。</param>
    /// <param name="from">起始时间字符串，可为纯日期或完整时间戳。</param>
    /// <param name="to">结束时间字符串，可为纯日期或完整时间戳。</param>
    /// <param name="timestampSelector">从实体取出 unix 毫秒时间戳的表达式。</param>
    public static IQueryable<T> Apply<T>(
        IQueryable<T> query,
        string? from,
        string? to,
        System.Linq.Expressions.Expression<Func<T, long>> timestampSelector)
    {
        if (DateTimeOffset.TryParse(from, CultureInfo.InvariantCulture, ParseStyles, out var fromUtc))
        {
            var fromMs = fromUtc.ToUnixTimeMilliseconds();
            query = query.Where(BuildComparison(timestampSelector, fromMs, greaterOrEqual: true));
        }

        var toFilter = (to ?? string.Empty).Trim();
        if (DateTimeOffset.TryParse(toFilter, CultureInfo.InvariantCulture, ParseStyles, out var toUtc))
        {
            var endOfDay = toFilter.Length == 10;
            var toMs = (endOfDay ? toUtc.AddDays(1) : toUtc).ToUnixTimeMilliseconds();
            query = query.Where(BuildComparison(timestampSelector, toMs, greaterOrEqual: false, exclusive: endOfDay));
        }

        return query;
    }

    private static System.Linq.Expressions.Expression<Func<T, bool>> BuildComparison<T>(
        System.Linq.Expressions.Expression<Func<T, long>> selector,
        long value,
        bool greaterOrEqual,
        bool exclusive = false)
    {
        var parameter = selector.Parameters[0];
        var comparison = greaterOrEqual
            ? System.Linq.Expressions.Expression.GreaterThanOrEqual(selector.Body, System.Linq.Expressions.Expression.Constant(value))
            : exclusive
                ? System.Linq.Expressions.Expression.LessThan(selector.Body, System.Linq.Expressions.Expression.Constant(value))
                : System.Linq.Expressions.Expression.LessThanOrEqual(selector.Body, System.Linq.Expressions.Expression.Constant(value));
        return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(comparison, parameter);
    }
}
