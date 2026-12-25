using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Models;
using QuantHub.Api.Services.Sync;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// Locks the single-round-trip aggregation used by AdminSyncController.GetStats:
/// runs 的 6 次 count/sum 收敛为一次 GroupBy 聚合，数值必须与逐次查询一致（含空表）；
/// 数据集总行数只统计 14 张基础数据集的物化 RowCount，不含 Tushare 接口独立表。
/// </summary>
public class SyncStatsAggregationTests
{
    private static async Task<AppDbContext> CreateDbAsync(string database)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(SqlServerTestDb.ConnectionString(database))
            .Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();
        return db;
    }

    private static async Task<(long Total, long Success, long Failed, long Running, long Manual, long Rows)>
        AggregateAsync(AppDbContext db)
    {
        var stats = await db.SyncRuns.AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.LongCount(),
                Success = g.LongCount(r => r.Status == SyncRunStatus.Success),
                Failed = g.LongCount(r => r.Status == SyncRunStatus.Failed),
                Running = g.LongCount(r => r.Status == SyncRunStatus.Running),
                Manual = g.LongCount(r => r.TriggeredBy == SyncTriggerKind.Manual),
                Rows = g.Sum(r => (long?)r.RowsAffected) ?? 0L
            })
            .FirstOrDefaultAsync();
        return (stats?.Total ?? 0, stats?.Success ?? 0, stats?.Failed ?? 0,
            stats?.Running ?? 0, stats?.Manual ?? 0, stats?.Rows ?? 0L);
    }

    [Fact]
    public async Task GroupedAggregation_EmptyTable_ReturnsZeros()
    {
        var database = SqlServerTestDb.CreateDatabase();
        try
        {
            await using var db = await CreateDbAsync(database);
            var result = await AggregateAsync(db);
            Assert.Equal((0L, 0L, 0L, 0L, 0L, 0L), result);
        }
        finally
        {
            SqlServerTestDb.DropDatabase(database);
        }
    }

    [Fact]
    public async Task GroupedAggregation_MatchesSeparateQueries()
    {
        var database = SqlServerTestDb.CreateDatabase();
        try
        {
            await using var db = await CreateDbAsync(database);

            db.SyncJobs.AddRange(
                new SyncJob { JobKey = "job-a", DisplayName = "A" },
                new SyncJob { JobKey = "job-b", DisplayName = "B" });
            await db.SaveChangesAsync();
            var jobA = db.SyncJobs.Local.First(j => j.JobKey == "job-a").Id;
            var jobB = db.SyncJobs.Local.First(j => j.JobKey == "job-b").Id;

            db.SyncRuns.AddRange(
                new SyncRun { JobId = jobA, Status = SyncRunStatus.Success, TriggeredBy = SyncTriggerKind.Manual, RowsAffected = 10 },
                new SyncRun { JobId = jobA, Status = SyncRunStatus.Failed, TriggeredBy = SyncTriggerKind.Scheduled, RowsAffected = 0 },
                new SyncRun { JobId = jobB, Status = SyncRunStatus.Success, TriggeredBy = SyncTriggerKind.Scheduled, RowsAffected = 25 },
                new SyncRun { JobId = jobB, Status = SyncRunStatus.Running, TriggeredBy = SyncTriggerKind.Manual, RowsAffected = 5 });
            await db.SaveChangesAsync();

            var grouped = await AggregateAsync(db);

            var q = db.SyncRuns.AsNoTracking();
            var expected = (
                Total: await q.LongCountAsync(),
                Success: await q.LongCountAsync(r => r.Status == SyncRunStatus.Success),
                Failed: await q.LongCountAsync(r => r.Status == SyncRunStatus.Failed),
                Running: await q.LongCountAsync(r => r.Status == SyncRunStatus.Running),
                Manual: await q.LongCountAsync(r => r.TriggeredBy == SyncTriggerKind.Manual),
                Rows: await q.SumAsync(r => (long?)r.RowsAffected) ?? 0L);
            Assert.Equal(expected, grouped);
        }
        finally
        {
            SqlServerTestDb.DropDatabase(database);
        }
    }

    [Fact]
    public void DatasetTotalRows_UsesOnlyBaseDatasets()
    {
        // 与 GetStats 中的口径一致：JobKey 在基础数据集映射内且不以 tushare.api_ 开头。
        var jobs = new[]
        {
            new SyncJob { JobKey = "tushare.stock_basic", RowCount = 100 },
            new SyncJob { JobKey = "tushare.stk_rewards", RowCount = 200 },
            new SyncJob { JobKey = "tushare.api_daily", RowCount = 9999 },
            new SyncJob { JobKey = "lixinger.cn_company", RowCount = 8888 }
        };

        var datasetTotalRows = jobs
            .Where(j => TableStatsService.DatasetTableByJobKey.ContainsKey(j.JobKey)
                && !j.JobKey.StartsWith("tushare.api_", StringComparison.Ordinal))
            .Sum(j => j.RowCount ?? 0);

        Assert.Equal(300, datasetTotalRows);
    }
}
