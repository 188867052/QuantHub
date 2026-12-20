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
}
