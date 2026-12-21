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

    [Fact]
    public async Task ReadDdl_NormalizesDoubleQuotedIdentifiersToBrackets()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        // EF Core 建表用双引号，读取时应统一为方括号，与 Tables 脚本风格一致。
        await ExecAsync(connection,
            "CREATE TABLE \"Users\" (\"Id\" INTEGER PRIMARY KEY, \"Email\" TEXT NOT NULL)");
        await ExecAsync(connection, "CREATE INDEX \"IX_Users_Email\" ON \"Users\" (\"Email\")");

        var ddl = await AdminDatabaseController.ReadDdlAsync(connection, "Users", default);

        Assert.NotNull(ddl);
        Assert.Contains("[Users]", ddl!.Value.CreateSql);
        Assert.Contains("[Email]", ddl.Value.CreateSql);
        Assert.DoesNotContain('"', ddl.Value.CreateSql);
        Assert.Contains("[IX_Users_Email]", ddl.Value.Indexes[0]);
        Assert.DoesNotContain('"', ddl.Value.Indexes[0]);
    }

    [Theory]
    [InlineData("CREATE TABLE \"T\" (\"Name\" TEXT DEFAULT 'a\"b')", "CREATE TABLE [T] ([Name] TEXT DEFAULT 'a\"b')")]
    [InlineData("CREATE TABLE [T] ([Id] INTEGER)", "CREATE TABLE [T] ([Id] INTEGER)")]
    [InlineData("CREATE TABLE \"T\" (\"A\" TEXT, \"B\" TEXT)", "CREATE TABLE [T] ([A] TEXT, [B] TEXT)")]
    public void NormalizeIdentifierQuotes_OnlyConvertsIdentifiers(string input, string expected)
    {
        Assert.Equal(expected, AdminDatabaseController.NormalizeIdentifierQuotes(input));
    }

    private static async Task ExecAsync(SqliteConnection connection, string sql)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }
}
