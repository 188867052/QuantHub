using Microsoft.Data.Sqlite;
using QuantFold.Api.Data;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>全新库执行全部迁移后，基表结构必须是当前完整快照，且 once 脚本不会重复加列。</summary>
public class MigrationRunnerTests
{
    [Fact]
    public async Task ApplyAsync_FreshDatabase_MatchesCurrentSchemaAndIsIdempotent()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"quant-migrate-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        try
        {
            var connectionString = $"Data Source={Path.Combine(directory, "fresh.db")}";
            var migrations = Path.Combine(AppContext.BaseDirectory, "Migrations");
            Assert.True(Directory.Exists(migrations), $"迁移脚本未复制到测试输出目录：{migrations}");

            await using var connection = new SqliteConnection(connectionString);
            await MigrationRunner.ApplyAsync(connection, migrations);
            // 再次执行：Tables 幂等，once 由 checksum 跳过，不应抛异常。
            await MigrationRunner.ApplyAsync(connection, migrations);

            var expected = new Dictionary<string, string[]>
            {
                ["SyncJobs"] =
                [
                    "Id", "JobKey", "DisplayName", "ApiName", "IsEnabled", "DailyRunAt",
                    "NextRunAtUtc", "LastStatus", "LastStartedAtUtc", "LastFinishedAtUtc",
                    "LastRowsAffected", "LastErrorMessage", "CreatedAtUtc", "UpdatedAtUtc",
                    "RowCount", "ColumnCount", "LatestDate", "DataSyncedAtUtc", "EarliestDate"
                ],
                ["ApiLogs"] =
                [
                    "Id", "RequestedAtUtc", "Method", "Path", "QueryString", "RouteTemplate",
                    "StatusCode", "DurationMs", "Succeeded", "UserId", "UserEmail", "ClientIp",
                    "UserAgent", "RequestBody", "ErrorMessage", "RequestedAtUnixMs"
                ],
                ["BaiduPanLinks"] =
                [
                    "Id", "Title", "Category", "ShareUrl", "ExtractCode", "Description",
                    "FileSize", "IsEnabled", "SortOrder", "ExpireAtUtc", "Remark", "CopyCount",
                    "LastCopiedAtUtc", "CreatedAtUtc", "UpdatedAtUtc", "CreatedByEmail",
                    "VisitLimit", "VisitCount", "LastVisitedAtUtc", "IsInvalid", "CheckStatus",
                    "CheckMessage", "CheckHttpStatus", "LastCheckedAtUtc", "OfferId",
                    "CoverageStartYear", "CoverageStartMonth", "CoverageEndYear", "CoverageEndMonth"
                ],
                ["TrialRequests"] =
                [
                    "Id", "Email", "Company", "Purpose", "Status", "ReviewedAtUtc",
                    "ReviewNote", "TokenId", "CreatedAtUtc"
                ],
                ["ClientTokens"] =
                [
                    "Id", "Email", "TokenHash", "TokenPrefix", "TokenCipher", "TrialRequestId", "IssuedAtUtc",
                    "ExpiresAtUtc", "IsEnabled", "CallCount", "LastCalledAtUtc", "RevokedAtUtc"
                ]
            };

            await connection.OpenAsync();
            foreach (var (table, columns) in expected)
            {
                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT [name] FROM pragma_table_info(@Table) ORDER BY [cid];";
                command.Parameters.AddWithValue("@Table", table);
                var actual = new List<string>();
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync()) actual.Add(reader.GetString(0));
                Assert.Equal(columns, actual);
            }
        }
        finally
        {
            // Microsoft.Data.Sqlite 默认启用连接池，Dispose 后文件句柄可能仍被池持有。
            SqliteConnection.ClearAllPools();
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task ApplyAsync_InjectedReleaseRef_IsUsedAsBatchId()
    {
        const string releaseRef = "9f2c1a77b3d4e5f60718293a4b5c6d7e8f901234";
        var batchIds = await ApplyAndReadBatchIdsAsync(releaseRef);
        Assert.Equal(new[] { releaseRef }, batchIds);
    }

    [Fact]
    public async Task ApplyAsync_WithoutReleaseRef_FallsBackToRandomBatchId()
    {
        // 本地直接启动（没有部署注入的 git ref）时，批次号带 nogit- 前缀，前端不会拼出无效的 GitHub 链接。
        var first = await ApplyAndReadBatchIdsAsync(null);
        var second = await ApplyAndReadBatchIdsAsync("");
        Assert.Single(first);
        Assert.StartsWith("nogit-", first[0]);
        Assert.NotEqual(first[0], second[0]);
    }

    private static async Task<List<string>> ApplyAndReadBatchIdsAsync(string? releaseRef)
    {
        var directory = Path.Combine(Path.GetTempPath(), $"quant-batch-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        try
        {
            var connectionString = $"Data Source={Path.Combine(directory, "batch.db")}";
            var migrations = Path.Combine(AppContext.BaseDirectory, "Migrations");

            await using (var connection = new SqliteConnection(connectionString))
            {
                await MigrationRunner.ApplyAsync(connection, migrations, releaseRef);
                await connection.OpenAsync();
                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT DISTINCT [BatchId] FROM [__MigrationLogs];";
                var batchIds = new List<string>();
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync()) batchIds.Add(reader.GetString(0));
                return batchIds;
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }
}
