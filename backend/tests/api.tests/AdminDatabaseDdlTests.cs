using Microsoft.Data.Sqlite;
using QuantFold.Api.Controllers;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// Locks the DDL read used by AdminDatabaseController.GetDdl:
/// CREATE TABLE plus user indexes are returned, while sqlite_autoindex_* (sql IS NULL)
/// and other tables' indexes are excluded.
/// </summary>
public class AdminDatabaseDdlTests
{
    [Fact]
    public async Task ReadDdl_ReturnsCreateTableAndUserIndexes()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await ExecAsync(connection, "CREATE TABLE [Sample] ([Id] INTEGER PRIMARY KEY, [Name] TEXT NOT NULL)");
        await ExecAsync(connection, "CREATE INDEX [IX_Sample_Name] ON [Sample] ([Name])");

        var ddl = await AdminDatabaseController.ReadDdlAsync(connection, "Sample", default);

        Assert.NotNull(ddl);
        Assert.Contains("CREATE TABLE", ddl!.Value.CreateSql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("[Sample]", ddl.Value.CreateSql);
        Assert.Single(ddl.Value.Indexes);
        Assert.Contains("IX_Sample_Name", ddl.Value.Indexes[0], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ReadDdl_ExcludesAutoIndexesAndOtherTables()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        // UNIQUE 约束会自动创建 sqlite_autoindex_*，其 sql 为 NULL，应被过滤。
        await ExecAsync(connection, "CREATE TABLE [T] ([Id] INTEGER PRIMARY KEY, [Code] TEXT UNIQUE)");
        await ExecAsync(connection, "CREATE TABLE [Other] ([Id] INTEGER)");
        await ExecAsync(connection, "CREATE INDEX [IX_Other_Id] ON [Other] ([Id])");

        var ddl = await AdminDatabaseController.ReadDdlAsync(connection, "T", default);

        Assert.NotNull(ddl);
        Assert.Empty(ddl!.Value.Indexes);
        Assert.DoesNotContain("Other", ddl.Value.CreateSql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ReadDdl_OnMissingTable_ReturnsNull()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var ddl = await AdminDatabaseController.ReadDdlAsync(connection, "Missing", default);

        Assert.Null(ddl);
    }

    private static async Task ExecAsync(SqliteConnection connection, string sql)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }
}
