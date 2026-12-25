using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using QuantHub.Api.Services.Sync;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// 锁定 TableStatsService.GetColumnCountsAsync 的 schema 版本缓存语义：
/// 首次全量读取、任意子集命中同一份快照、DDL 后自动失效重算、空输入返回空。
/// </summary>
public class ColumnCountCacheTests
{
    private static TableStatsService CreateService(TestDatabase database, IMemoryCache cache)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = database.ConnectionString
            })
            .Build();
        return new TableStatsService(config, NullLogger<TableStatsService>.Instance, cache);
    }

    private static async Task ExecuteAsync(TestDatabase database, string sql)
    {
        await using var connection = database.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    private const string AlphaBeta = """
        CREATE TABLE [dbo].[Alpha] ([Id] int PRIMARY KEY, [Name] nvarchar(100), [Score] float);
        CREATE TABLE [dbo].[Beta] ([Id] int PRIMARY KEY);
        """;

    [Fact]
    public async Task FirstCall_ReturnsActualColumnCounts()
    {
        using var database = SqlServerTestDb.Create();
        await ExecuteAsync(database, AlphaBeta);
        using var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 });
        var service = CreateService(database, cache);

        var counts = await service.GetColumnCountsAsync(new[] { "Alpha", "Beta", "Missing" });

        Assert.Equal(3, counts["Alpha"]);
        Assert.Equal(1, counts["Beta"]);
        Assert.False(counts.ContainsKey("Missing"));
    }

    [Fact]
    public async Task SubsetQuery_HitsSameCachedSnapshot()
    {
        using var database = SqlServerTestDb.Create();
        await ExecuteAsync(database, AlphaBeta);
        using var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 });
        var service = CreateService(database, cache);

        var all = await service.GetColumnCountsAsync(new[] { "Alpha", "Beta" });
        var entriesAfterFirstCall = cache.Count;
        Assert.Equal(3, all["Alpha"]);
        Assert.Equal(1, all["Beta"]);

        var subset = await service.GetColumnCountsAsync(new[] { "Alpha" });

        Assert.Single(subset);
        Assert.Equal(3, subset["Alpha"]);
        // 缓存键按 schema 版本固定，第二次请求没有新增缓存条目 => 命中同一份快照。
        Assert.Equal(entriesAfterFirstCall, cache.Count);
    }

    [Fact]
    public async Task SchemaChange_InvalidatesCacheAndRecomputes()
    {
        using var database = SqlServerTestDb.Create();
        await ExecuteAsync(database, "CREATE TABLE [dbo].[Alpha] ([Id] int PRIMARY KEY, [Name] nvarchar(100));");
        using var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 });
        var service = CreateService(database, cache);

        var before = await service.GetColumnCountsAsync(new[] { "Alpha" });
        Assert.Equal(2, before["Alpha"]);

        // DDL 改变 schema 版本，缓存键随之变化，必须重新读取而不是返回旧值。
        await ExecuteAsync(database, "ALTER TABLE [dbo].[Alpha] ADD [Extra] int NULL;");
        var after = await service.GetColumnCountsAsync(new[] { "Alpha" });

        Assert.Equal(3, after["Alpha"]);
    }

    [Fact]
    public async Task EmptyInput_ReturnsEmpty()
    {
        using var database = SqlServerTestDb.Create();
        using var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 });
        var service = CreateService(database, cache);

        var counts = await service.GetColumnCountsAsync(Array.Empty<string>());

        Assert.Empty(counts);
    }
}
