using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 「基础数据」同步任务的公共工具：日期分片、数值解析与幂等 upsert。
/// 所有任务共用同一策略——只插入/更新，从不删除本地存量数据。
/// </summary>
internal static class TushareSyncHelpers
{
    public const string KeySeparator = "\u001f";

    /// <summary>按自然年切分 [fromYear, toYear]，返回 yyyyMMdd 起止区间。</summary>
    public static IEnumerable<(string StartDate, string EndDate)> YearRanges(int fromYear, int toYear)
    {
        for (var year = fromYear; year <= toYear; year++)
            yield return ($"{year}0101", $"{year}1231");
    }

    /// <summary>最近 days 个自然日（含今天），从早到晚，格式 yyyyMMdd。</summary>
    public static IReadOnlyList<string> RecentDates(int days)
    {
        var today = DateTime.UtcNow.Date;
        var list = new List<string>(days);
        for (var i = days - 1; i >= 0; i--)
            list.Add(today.AddDays(-i).ToString("yyyyMMdd"));
        return list;
    }

    /// <summary>把 ts_code 列表切批并用逗号连接，作为接口的 ts_code 参数（支持多个代码）。</summary>
    public static IEnumerable<string> CodeBatches(IEnumerable<string> codes, int batchSize)
    {
        var buffer = new List<string>(batchSize);
        foreach (var code in codes)
        {
            if (string.IsNullOrWhiteSpace(code)) continue;
            buffer.Add(code);
            if (buffer.Count < batchSize) continue;

            yield return string.Join(",", buffer);
            buffer.Clear();
        }

        if (buffer.Count > 0) yield return string.Join(",", buffer);
    }

    public static double? ParseDouble(string? raw)
        => double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ? value : null;

    public static int? ParseInt(string? raw)
        => int.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ? value : null;

    /// <summary>拼接复合主键，空值按空串处理，避免 null 参与比较。</summary>
    public static string Key(params string?[] parts)
        => string.Join(KeySeparator, parts.Select(p => p ?? string.Empty));

    /// <summary>
    /// 幂等写入：按 <paramref name="keyOf"/> 去重后，与 <paramref name="existingQuery"/> 命中的本地行比对；
    /// 已存在则用 <paramref name="apply"/> 覆盖字段，不存在则新增。返回 (新增, 更新) 行数。
    /// </summary>
    public static async Task<(int Inserted, int Updated)> UpsertAsync<TRow, TEntity>(
        AppDbContext db,
        IQueryable<TEntity> existingQuery,
        IReadOnlyList<TRow> rows,
        Func<TRow, string> keyOf,
        Func<TEntity, string> entityKeyOf,
        Func<TRow, TEntity> create,
        Action<TEntity, TRow> apply,
        CancellationToken ct) where TEntity : class
    {
        var deduped = new Dictionary<string, TRow>(StringComparer.Ordinal);
        foreach (var row in rows) deduped[keyOf(row)] = row;

        var existing = new Dictionary<string, TEntity>(StringComparer.Ordinal);
        foreach (var entity in await existingQuery.ToListAsync(ct))
            existing[entityKeyOf(entity)] = entity;

        var set = db.Set<TEntity>();
        var inserted = 0;
        var updated = 0;
        foreach (var row in deduped.Values)
        {
            var key = keyOf(row);
            if (existing.TryGetValue(key, out var current))
            {
                apply(current, row);
                updated++;
            }
            else
            {
                set.Add(create(row));
                inserted++;
            }
        }

        await db.SaveChangesAsync(ct);
        return (inserted, updated);
    }
}
