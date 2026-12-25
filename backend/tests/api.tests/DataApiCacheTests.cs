using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using QuantHub.Api.Controllers;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Security;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// QH-48：数据 API（/api/data/{key}/records）读缓存。同一查询在 TTL 内直接返回缓存结果，
/// 不再查库；同步任务成功递增作用域版本号后缓存整体失效并重新查库。
/// </summary>
public class DataApiCacheTests
{
    private static async Task<(DataApiController Controller, RedisAppCache Cache, string Database)> CreateAsync()
    {
        var database = SqlServerTestDb.CreateDatabase();
        await using (var connection = new SqlConnection(SqlServerTestDb.ConnectionString(database)))
        {
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(SqlServerTestDb.ConnectionString(database))
                .Options;
            await using var db = new AppDbContext(options);
            await db.Database.EnsureCreatedAsync();

            await using var create = connection.CreateCommand();
            create.CommandText = """
                CREATE TABLE [dbo].[adj_factor] (
                    [RowKey] nvarchar(450) NOT NULL PRIMARY KEY,
                    [StockCode] nvarchar(100) NULL,
                    [DataDate] nvarchar(50) NULL,
                    [adj_factor] float NULL,
                    [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
                    [SyncedAtUtc] nvarchar(64) NOT NULL
                );
                INSERT INTO [dbo].[adj_factor] ([RowKey], [StockCode], [DataDate], [adj_factor], [SyncedAtUtc])
                VALUES (N'000001.SZ|20260924', N'000001.SZ', N'20260924', 142.0699, N'2026-09-24');
                """;
            await create.ExecuteNonQueryAsync();
        }

        var cache = new RedisAppCache(
            new CacheOptions { Enabled = true, ConnectionString = string.Empty, KeyPrefix = "test:" },
            NullLogger<RedisAppCache>.Instance);
        var http = new DefaultHttpContext();
        ProbeRequest.Mark(http, true); // 跳过配额与调用记录，隔离读缓存行为。

        var dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(SqlServerTestDb.ConnectionString(database))
            .Options;
        var controller = new DataApiController(
            new AppDbContext(dbOptions),
            NullLogger<DataApiController>.Instance,
            new ConfigurationBuilder().Build(),
            cache)
        {
            ControllerContext = new ControllerContext { HttpContext = http }
        };
        return (controller, cache, database);
    }

    private static DataApiResult ResultOf(ActionResult<DataApiResult> action)
    {
        if (action.Result is ObjectResult objectResult)
            return Assert.IsType<DataApiResult>(objectResult.Value);
        return Assert.IsType<DataApiResult>(action.Value);
    }

    private static async Task InsertRowAsync(string database, string rowKey, string dataDate)
    {
        await using var connection = new SqlConnection(SqlServerTestDb.ConnectionString(database));
        await connection.OpenAsync();
        await using var insert = connection.CreateCommand();
        insert.CommandText = """
            INSERT INTO [dbo].[adj_factor] ([RowKey], [StockCode], [DataDate], [adj_factor], [SyncedAtUtc])
            VALUES (@key, N'000001.SZ', @date, 1.5, @date);
            """;
        insert.Parameters.AddWithValue("@key", rowKey);
        insert.Parameters.AddWithValue("@date", dataDate);
        await insert.ExecuteNonQueryAsync();
    }

    [Fact]
    public async Task Records_SameQueryWithinTtl_ServedFromCacheUntilScopeBumped()
    {
        var (controller, cache, database) = await CreateAsync();
        try
        {
            var first = ResultOf(await controller.GetRecords("adj_factor", "20", CancellationToken.None));
            Assert.Equal(1, first.Data.Count);
            Assert.Equal(1, first.Data.Total);

            // 新数据写入后（尚未失效），同一查询在 TTL 内仍命中缓存，不会看到中间态。
            await InsertRowAsync(database, "000001.SZ|20260925", "20260925");
            var cached = ResultOf(await controller.GetRecords("adj_factor", "20", CancellationToken.None));
            Assert.Equal(1, cached.Data.Count);
            Assert.Equal(1, cached.Data.Total);

            // 同步任务成功后递增作用域版本号：下一次请求重新查库并回填缓存。
            await cache.BumpScopesAsync(new[] { CacheScopes.Data });
            var refreshed = ResultOf(await controller.GetRecords("adj_factor", "20", CancellationToken.None));
            Assert.Equal(2, refreshed.Data.Count);
            Assert.Equal(2, refreshed.Data.Total);

            // 不同的 limit 使用不同的缓存键，不会误用上一条缓存。
            var otherLimit = ResultOf(await controller.GetRecords("adj_factor", "10", CancellationToken.None));
            Assert.Equal(2, otherLimit.Data.Count);
            Assert.Equal(20, refreshed.Limit);
            Assert.Equal(10, otherLimit.Limit);
        }
        finally
        {
            cache.Dispose();
            SqlServerTestDb.DropDatabase(database);
        }
    }

    [Fact]
    public async Task Records_WithoutCache_AlwaysReadsDatabase()
    {
        var (controller, cache, database) = await CreateAsync();
        try
        {
            cache.Dispose();
            var noCache = new DataApiController(
                new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlServer(SqlServerTestDb.ConnectionString(database)).Options),
                NullLogger<DataApiController>.Instance,
                new ConfigurationBuilder().Build())
            {
                ControllerContext = controller.ControllerContext
            };

            Assert.Equal(1, ResultOf(await noCache.GetRecords("adj_factor", "20", CancellationToken.None)).Data.Count);
            await InsertRowAsync(database, "000001.SZ|20260925", "20260925");
            Assert.Equal(2, ResultOf(await noCache.GetRecords("adj_factor", "20", CancellationToken.None)).Data.Count);
        }
        finally
        {
            SqlServerTestDb.DropDatabase(database);
        }
    }
}
