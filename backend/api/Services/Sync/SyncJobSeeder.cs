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
    public static async Task SeedAsync(AppDbContext db, SyncJobRegistry registry, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var changed = false;

        foreach (var impl in registry.All)
        {
            var row = await db.SyncJobs.FirstOrDefaultAsync(j => j.JobKey == impl.JobKey, ct);
            if (row == null)
            {
                db.SyncJobs.Add(new SyncJob
                {
                    JobKey = impl.JobKey,
                    DisplayName = impl.DisplayName,
                    ApiName = impl.ApiName,
                    IsEnabled = true,
                    DailyRunAt = "02:00",
                    NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc("02:00", now),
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

        if (changed)
            await db.SaveChangesAsync(ct);
    }
}
