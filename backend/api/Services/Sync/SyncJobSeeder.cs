using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// Ensures a <see cref="SyncJob"/> row exists for every registered <see cref="ISyncJob"/>.
/// Idempotent and safe to run on every boot: missing jobs are inserted, existing rows have
/// their display/api name refreshed from code, and a missing NextRunAtUtc is recomputed.
/// </summary>
public static class SyncJobSeeder
{
    // 新任务默认从 02:00 UTC（北京 10:00）开始，按注册顺序每 10 分钟错开一个，
    // 避免所有任务在同一分钟触发、集中占用外部接口与 CPU。
    private const int DefaultStartMinuteUtc = 2 * 60;
    private const int DefaultStepMinutes = 10;

    public static async Task SeedAsync(AppDbContext db, SyncJobRegistry registry, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var changed = false;
        var ordinal = 0;
        var registeredKeys = registry.All.Select(j => j.JobKey).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var impl in registry.All)
        {
            var defaultDailyRunAt = TimeSpan.FromMinutes(DefaultStartMinuteUtc + ordinal * DefaultStepMinutes)
                .ToString(@"hh\:mm");
            ordinal++;

            var row = await db.SyncJobs.FirstOrDefaultAsync(j => j.JobKey == impl.JobKey, ct);
            if (row == null)
            {
                // Tushare 积分接口批量任务默认禁用：只建结构，不自动跑，避免大量消耗积分/额度。
                // 管理员可在后台按需启用单个任务。
                var defaultEnabled = !impl.JobKey.StartsWith("tushare.api_", StringComparison.OrdinalIgnoreCase);
                db.SyncJobs.Add(new SyncJob
                {
                    JobKey = impl.JobKey,
                    DisplayName = impl.DisplayName,
                    ApiName = impl.ApiName,
                    IsEnabled = defaultEnabled,
                    DailyRunAt = defaultDailyRunAt,
                    NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc(defaultDailyRunAt, now),
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now
                });
                changed = true;
            }
            else
            {
                if (row.DisplayName != impl.DisplayName) { row.DisplayName = impl.DisplayName; changed = true; }
                if (row.ApiName != impl.ApiName) { row.ApiName = impl.ApiName; changed = true; }
                if (row.NextRunAtUtc == null)
                {
                    row.NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc(row.DailyRunAt, now);
                    changed = true;
                }
            }
        }

        // 清理已注销的理杏仁公司接口任务（如早期写错路径的 fs/balance 等），
        // 仅限 lixinger.company_ 前缀，避免误删其他来源的任务。
        var stale = await db.SyncJobs
            .Where(j => j.JobKey.StartsWith("lixinger.company_"))
            .ToListAsync(ct);
        foreach (var row in stale)
        {
            if (!registeredKeys.Contains(row.JobKey))
            {
                db.SyncJobs.Remove(row);
                changed = true;
            }
        }

        if (changed)
            await db.SaveChangesAsync(ct);
    }
}
