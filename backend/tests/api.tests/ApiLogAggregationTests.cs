using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// Locks the single-round-trip aggregation used by AdminLogsController.GetLogs:
/// SQLite must translate the grouped conditional counts/average, and the numbers
/// must match the previous four separate queries (including the empty-table case).
/// </summary>
public class ApiLogAggregationTests
{
    private static async Task<AppDbContext> CreateDbAsync(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();
        return db;
    }

    private static async Task<(long Total, long Failed, double Average, long Today)> AggregateAsync(
        AppDbContext db, long todayStartMs)
    {
        var query = db.ApiLogs.AsNoTracking().AsQueryable();
        var stats = await query
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.LongCount(),
                Failed = g.LongCount(x => !x.Succeeded),
                Average = g.Average(x => (double?)x.DurationMs),
                Today = g.LongCount(x => x.RequestedAtUnixMs >= todayStartMs)
            })
            .FirstOrDefaultAsync();
        return (stats?.Total ?? 0, stats?.Failed ?? 0, stats?.Average ?? 0, stats?.Today ?? 0);
    }

    [Fact]
    public async Task GroupedAggregation_EmptyTable_ReturnsZeros()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = await CreateDbAsync(connection);

        var result = await AggregateAsync(db, todayStartMs: 0);

        Assert.Equal((0L, 0L, 0d, 0L), result);
    }

    [Fact]
    public async Task GroupedAggregation_MatchesSeparateQueries()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = await CreateDbAsync(connection);

        const long todayStartMs = 1_000_000;
        db.ApiLogs.AddRange(
            new ApiLog { RequestedAtUtc = DateTimeOffset.UtcNow, RequestedAtUnixMs = todayStartMs + 100, Method = "GET", Path = "/a", DurationMs = 100, Succeeded = true },
            new ApiLog { RequestedAtUtc = DateTimeOffset.UtcNow, RequestedAtUnixMs = todayStartMs + 200, Method = "GET", Path = "/b", DurationMs = 300, Succeeded = false },
            new ApiLog { RequestedAtUtc = DateTimeOffset.UtcNow, RequestedAtUnixMs = todayStartMs - 1, Method = "GET", Path = "/c", DurationMs = 500, Succeeded = true });
        await db.SaveChangesAsync();

        var grouped = await AggregateAsync(db, todayStartMs);

        var query = db.ApiLogs.AsNoTracking();
        var expected = (
            Total: await query.LongCountAsync(),
            Failed: await query.LongCountAsync(x => !x.Succeeded),
            Average: await query.Select(x => (double?)x.DurationMs).AverageAsync() ?? 0,
            Today: await query.LongCountAsync(x => x.RequestedAtUnixMs >= todayStartMs));

        Assert.Equal(expected.Total, grouped.Total);
        Assert.Equal(expected.Failed, grouped.Failed);
        Assert.Equal(expected.Average, grouped.Average, precision: 5);
        Assert.Equal(expected.Today, grouped.Today);
    }
}
