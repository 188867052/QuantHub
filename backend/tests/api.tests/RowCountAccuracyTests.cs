using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using QuantFold.Api.Services.Sync;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// Locks the row-count accuracy rule: sqlite_stat1 is an ANALYZE snapshot that goes stale
/// on frequently written tables (e.g. ApiLogs). Volatile log tables are corrected with an exact
/// COUNT(*), while all other tables keep the stat1 estimate to avoid full-table scans.
/// </summary>
public class RowCountAccuracyTests
{
    private static string ConnectionString(string dbPath) => $"Data Source={dbPath};Pooling=False";

    private static SqliteTableStatsService CreateService(string dbPath)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = ConnectionString(dbPath)
            })
            .Build();
        return new SqliteTableStatsService(
            config, NullLogger<SqliteTableStatsService>.Instance,
            new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 }));
    }

    private static async Task ExecuteAsync(string dbPath, string sql)
    {
        await using var connection = new SqliteConnection(ConnectionString(dbPath));
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    private static string NewDbPath() => Path.Combine(Path.GetTempPath(), $"rowcount-{Guid.NewGuid():N}.db");

    [Fact]
    public async Task StaleStat1_OnSmallTable_ReturnsExactCount()
    {
        var dbPath = NewDbPath();
        try
        {
            await ExecuteAsync(dbPath, """
                CREATE TABLE ApiLogs (Id INTEGER PRIMARY KEY, Message TEXT);
                INSERT INTO ApiLogs (Message) VALUES ('a'), ('b'), ('c');
                ANALYZE;
                UPDATE sqlite_stat1 SET stat = '652' WHERE tbl = 'ApiLogs';
                """);
            var service = CreateService(dbPath);

            var counts = await service.GetRowCountsAsync(new[] { "ApiLogs" });

            Assert.Equal(3, counts["ApiLogs"]);
        }
        finally
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task LargeTable_KeepsStat1Estimate()
    {
        var dbPath = NewDbPath();
        try
        {
            await ExecuteAsync(dbPath, """
                CREATE TABLE Big (Id INTEGER PRIMARY KEY, Value TEXT);
                INSERT INTO Big (Value) VALUES ('a'), ('b');
                ANALYZE;
                UPDATE sqlite_stat1 SET stat = '150000' WHERE tbl = 'Big';
                """);
            var service = CreateService(dbPath);

            var counts = await service.GetRowCountsAsync(new[] { "Big" });

            Assert.Equal(150_000, counts["Big"]);
        }
        finally
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task MixedTables_SmallExactLargeStat1()
    {
        var dbPath = NewDbPath();
        try
        {
            await ExecuteAsync(dbPath, """
                CREATE TABLE ApiLogs (Id INTEGER PRIMARY KEY);
                INSERT INTO ApiLogs VALUES (1), (2), (3);
                CREATE TABLE Large (Id INTEGER PRIMARY KEY);
                INSERT INTO Large VALUES (1);
                ANALYZE;
                UPDATE sqlite_stat1 SET stat = '999' WHERE tbl = 'ApiLogs';
                UPDATE sqlite_stat1 SET stat = '250000' WHERE tbl = 'Large';
                """);
            var service = CreateService(dbPath);

            var counts = await service.GetRowCountsAsync(new[] { "ApiLogs", "Large" });

            Assert.Equal(3, counts["ApiLogs"]);
            Assert.Equal(250_000, counts["Large"]);
        }
        finally
        {
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }
}
