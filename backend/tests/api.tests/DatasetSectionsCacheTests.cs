using QuantFold.Api.Controllers;
using QuantFold.Api.Models;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// 锁定数据监控详情页 sections 缓存键的失效语义：
/// 相同数据快照命中同一键；DDL、同步时间、行数、最新日期任一变化即失效；
/// 不同数据集相互隔离；无任务时键稳定。只有键正确变化，缓存才能既不陈旧也不串数据。
/// </summary>
public class DatasetSectionsCacheTests
{
    private static SyncJob Job(DateTime? synced, long? rows, string? latest) => new()
    {
        JobKey = "tushare.stk_managers",
        DataSyncedAtUtc = synced,
        RowCount = rows,
        LatestDate = latest
    };

    [Fact]
    public void SameSnapshot_ProducesSameKey()
    {
        var synced = new DateTime(2026, 12, 21, 1, 2, 3, DateTimeKind.Utc);
        var key1 = AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_managers", Job(synced, 570_000, "2026-12-20"));
        var key2 = AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_managers", Job(synced, 570_000, "2026-12-20"));

        Assert.Equal(key1, key2);
    }

    [Fact]
    public void SchemaVersionChange_InvalidatesKey()
    {
        var job = Job(new DateTime(2026, 12, 21, 1, 2, 3, DateTimeKind.Utc), 570_000, "2026-12-20");

        var before = AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_managers", job);
        var after = AdminDataMonitorController.BuildSectionsCacheKey(908, "stk_managers", job);

        Assert.NotEqual(before, after);
    }

    [Fact]
    public void DataSnapshotChanges_InvalidateKey()
    {
        var synced = new DateTime(2026, 12, 21, 1, 2, 3, DateTimeKind.Utc);
        var baseline = AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_managers", Job(synced, 570_000, "2026-12-20"));

        Assert.NotEqual(baseline, AdminDataMonitorController.BuildSectionsCacheKey(
            907, "stk_managers", Job(synced.AddSeconds(1), 570_000, "2026-12-20"))); // 同步时间变化
        Assert.NotEqual(baseline, AdminDataMonitorController.BuildSectionsCacheKey(
            907, "stk_managers", Job(synced, 570_001, "2026-12-20")));                // 行数变化
        Assert.NotEqual(baseline, AdminDataMonitorController.BuildSectionsCacheKey(
            907, "stk_managers", Job(synced, 570_000, "2026-12-21")));                // 最新日期变化
    }

    [Fact]
    public void NullJob_UsesStableSentinel()
    {
        var key1 = AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_managers", null);
        var key2 = AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_managers", null);

        Assert.Equal(key1, key2);
        Assert.NotEqual(key1, AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_managers", Job(null, null, null)));
    }

    [Fact]
    public void DifferentDatasets_AreIsolated()
    {
        var job = Job(new DateTime(2026, 12, 21, 1, 2, 3, DateTimeKind.Utc), 570_000, "2026-12-20");

        var managers = AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_managers", job);
        var rewards = AdminDataMonitorController.BuildSectionsCacheKey(907, "stk_rewards", job);

        Assert.NotEqual(managers, rewards);
    }
}
