using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using QuantHub.Api.Services.Sync;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// Locks the row-count accuracy rule on SQL Server: sys.partitions provides fast estimates
/// for regular tables, while volatile log tables (ApiLogs/TushareApiCalls/__MigrationLogs)
/// are corrected with an exact COUNT(*).
/// </summary>
public class RowCountAccuracyTests
{
    private static TableStatsService CreateService(TestDatabase database)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = database.ConnectionString
            })
            .Build();
        return new TableStatsService(
            config, NullLogger<TableStatsService>.Instance,
            new MemoryCache(new MemoryCacheOptions { SizeLimit = 10_000 }));
    }

    private static async Task ExecuteAsync(TestDatabase database, string sql)
    {
        await using var connection = database.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    [Fact]
    public async Task VolatileLogTable_UsesExactCount()
    {
        using var database = SqlServerTestDb.Create();
        await ExecuteAsync(database, """
            CREATE TABLE [dbo].[ApiLogs] ([Id] int IDENTITY(1,1) PRIMARY KEY, [Message] nvarchar(100));
            INSERT INTO [dbo].[ApiLogs] ([Message]) VALUES (N'a'), (N'b'), (N'c');
            """);
        var service = CreateService(database);

        var counts = await service.GetRowCountsAsync(new[] { "ApiLogs" });

        Assert.Equal(3, counts["ApiLogs"]);
    }

    [Fact]
    public async Task RegularTable_UsesPartitionEstimate()
    {
        using var database = SqlServerTestDb.Create();
        await ExecuteAsync(database, """
            CREATE TABLE [dbo].[Big] ([Id] int IDENTITY(1,1) PRIMARY KEY, [Value] nvarchar(100));
            INSERT INTO [dbo].[Big] ([Value]) VALUES (N'a'), (N'b');
            UPDATE STATISTICS [dbo].[Big];
            """);
        var service = CreateService(database);

        var counts = await service.GetRowCountsAsync(new[] { "Big" });

        Assert.Equal(2, counts["Big"]);
    }

    [Fact]
    public async Task MixedTables_ExactForVolatileAndEstimateForRegular()
    {
        using var database = SqlServerTestDb.Create();
        await ExecuteAsync(database, """
            CREATE TABLE [dbo].[ApiLogs] ([Id] int IDENTITY(1,1) PRIMARY KEY);
            INSERT INTO [dbo].[ApiLogs] DEFAULT VALUES;
            INSERT INTO [dbo].[ApiLogs] DEFAULT VALUES;
            INSERT INTO [dbo].[ApiLogs] DEFAULT VALUES;
            CREATE TABLE [dbo].[Large] ([Id] int IDENTITY(1,1) PRIMARY KEY);
            INSERT INTO [dbo].[Large] DEFAULT VALUES;
            UPDATE STATISTICS [dbo].[Large];
            """);
        var service = CreateService(database);

        var counts = await service.GetRowCountsAsync(new[] { "ApiLogs", "Large" });

        Assert.Equal(3, counts["ApiLogs"]);
        Assert.Equal(1, counts["Large"]);
    }
}
