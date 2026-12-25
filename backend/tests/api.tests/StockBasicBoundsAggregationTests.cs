using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Models;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// Locks the single-round-trip bounds aggregation used by AdminDataMonitorController.GetStockBasic:
/// four Max/Min queries collapse into one GroupBy(_ =&gt; 1) projection with identical results.
/// </summary>
public class StockBasicBoundsAggregationTests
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

    [Fact]
    public async Task GroupedBounds_MatchSeparateMaxMinQueries()
    {
        var database = SqlServerTestDb.CreateDatabase();
        try
        {
            await using var db = await CreateDbAsync(database);

            var t0 = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            db.StockBasics.AddRange(
                new StockBasic { TsCode = "000001.SZ", SyncedAtUtc = t0.AddDays(1), ListDate = "19910403" },
                new StockBasic { TsCode = "000002.SZ", SyncedAtUtc = t0.AddDays(3), ListDate = "19910129" },
                new StockBasic { TsCode = "600000.SH", SyncedAtUtc = t0.AddDays(2), ListDate = null });
            await db.SaveChangesAsync();

            var grouped = await db.StockBasics.AsNoTracking()
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Last = g.Max(x => (DateTime?)x.SyncedAtUtc),
                    First = g.Min(x => (DateTime?)x.SyncedAtUtc),
                    Latest = g.Max(x => x.ListDate),
                    Earliest = g.Min(x => x.ListDate)
                })
                .FirstOrDefaultAsync();

            Assert.NotNull(grouped);
            Assert.Equal(await db.StockBasics.MaxAsync(x => (DateTime?)x.SyncedAtUtc), grouped!.Last);
            Assert.Equal(await db.StockBasics.MinAsync(x => (DateTime?)x.SyncedAtUtc), grouped.First);
            Assert.Equal(await db.StockBasics.MaxAsync(x => x.ListDate), grouped.Latest);
            Assert.Equal(await db.StockBasics.MinAsync(x => x.ListDate), grouped.Earliest);
            Assert.Equal("19910403", grouped.Latest);
            Assert.Equal("19910129", grouped.Earliest);
        }
        finally
        {
            SqlServerTestDb.DropDatabase(database);
        }
    }

    [Fact]
    public async Task GroupedBounds_OnEmptyTable_ReturnsNull()
    {
        var database = SqlServerTestDb.CreateDatabase();
        try
        {
            await using var db = await CreateDbAsync(database);

            var grouped = await db.StockBasics.AsNoTracking()
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Last = g.Max(x => (DateTime?)x.SyncedAtUtc),
                    First = g.Min(x => (DateTime?)x.SyncedAtUtc)
                })
                .FirstOrDefaultAsync();

            Assert.Null(grouped);
        }
        finally
        {
            SqlServerTestDb.DropDatabase(database);
        }
    }
}
