using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using QuantFold.Api.Services.Sync;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// 锁定 SqliteTableStatsService.GetColumnCountsAsync 的 schema_version 缓存语义：
/// 首次全量读取、任意子集命中同一份快照、DDL 后自动失效重算、空输入返回空。
/// </summary>
public class ColumnCountCacheTests
{
    private static string ConnectionString(string dbPath) => $"Data Source={dbPath};Pooling=False";

    private static SqliteTableStatsService CreateService(string dbPath, IMemoryCache cache)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = ConnectionString(dbPath)
            })
            .Build();
        return new SqliteTableStatsService(config, NullLogger<SqliteTableStatsService>.Instance, cache);
    }

    private static async Task ExecuteAsync(string dbPath, string sql)
    {
        await using var connection = new SqliteConnection(ConnectionString(dbPath));
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    private static string NewDbPath() => Path.Combine(Path.GetTempPath(), $"colcache-{Guid.NewGuid():N}.db");

    [Fact]
    public async Task FirstCall_ReturnsActualColumnCounts()
    {
        var dbPath = NewDbPath();
        try
        {
            await ExecuteAsync(dbPath, """
                CREATE TABLE Alpha (Id INTEGER PRIMARY KEY, Name TEXT, Score REAL);
                CREATE TABLE Beta (Id INTEGER PRIMARY KEY);
                """);
            using var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 });
            var service = CreateService(dbPath, cache);

            var counts = await service.GetColumnCountsAsync(new[] { "Alpha", "Beta", "Missing" });

            Assert.Equal(3, counts["Alpha"]);
            Assert.Equal(1, counts["Beta"]);
            Assert.False(counts.ContainsKey("Missing"));
        }
        finally
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task SubsetQuery_HitsSameCachedSnapshot()
    {
        var dbPath = NewDbPath();
        try
        {
            await ExecuteAsync(dbPath, """
                CREATE TABLE Alpha (Id INTEGER PRIMARY KEY, Name TEXT, Score REAL);
                CREATE TABLE Beta (Id INTEGER PRIMARY KEY);
                """);
            using var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 });
            var service = CreateService(dbPath, cache);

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
        finally
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task SchemaChange_InvalidatesCacheAndRecomputes()
    {
        var dbPath = NewDbPath();
        try
        {
            await ExecuteAsync(dbPath, "CREATE TABLE Alpha (Id INTEGER PRIMARY KEY, Name TEXT);");
            using var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 });
            var service = CreateService(dbPath, cache);

            var before = await service.GetColumnCountsAsync(new[] { "Alpha" });
            Assert.Equal(2, before["Alpha"]);

            // DDL 改变 schema_version，缓存键随之变化，必须重新读取而不是返回旧值。
            await ExecuteAsync(dbPath, "ALTER TABLE Alpha ADD COLUMN Extra INTEGER;");
            var after = await service.GetColumnCountsAsync(new[] { "Alpha" });

            Assert.Equal(3, after["Alpha"]);
        }
        finally
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task EmptyInput_ReturnsEmpty()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 });
        var service = CreateService(NewDbPath(), cache);

        var counts = await service.GetColumnCountsAsync(Array.Empty<string>());

        Assert.Empty(counts);
    }
}
