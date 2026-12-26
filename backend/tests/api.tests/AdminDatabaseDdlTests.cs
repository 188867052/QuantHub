using Microsoft.Data.SqlClient;
using QuantHub.Api.Controllers;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// Locks the DDL read used by AdminDatabaseController.GetDdl:
/// CREATE TABLE plus user indexes are returned, while constraint-backed auto indexes
/// and other tables' indexes are excluded.
/// </summary>
public class AdminDatabaseDdlTests
{
    [Fact]
    public async Task ReadDdl_ReturnsCreateTableAndUserIndexes()
    {
        using var database = SqlServerTestDb.Create();
        await using var connection = database.OpenConnection();
        await ExecuteAsync(connection, "CREATE TABLE [dbo].[Sample] ([Id] int PRIMARY KEY, [Name] nvarchar(100) NOT NULL);");
        await ExecuteAsync(connection, "CREATE INDEX [IX_Sample_Name] ON [dbo].[Sample] ([Name]);");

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
        using var database = SqlServerTestDb.Create();
        await using var connection = database.OpenConnection();
        // UNIQUE 约束会自动创建系统索引（is_unique_constraint=1），应被过滤。
        await ExecuteAsync(connection, "CREATE TABLE [dbo].[T] ([Id] int PRIMARY KEY, [Code] nvarchar(50) UNIQUE);");
        await ExecuteAsync(connection, "CREATE TABLE [dbo].[Other] ([Id] int);");
        await ExecuteAsync(connection, "CREATE INDEX [IX_Other_Id] ON [dbo].[Other] ([Id]);");

        var ddl = await AdminDatabaseController.ReadDdlAsync(connection, "T", default);

        Assert.NotNull(ddl);
        Assert.Empty(ddl!.Value.Indexes);
        Assert.DoesNotContain("Other", ddl.Value.CreateSql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ReadDdl_OnMissingTable_ReturnsNull()
    {
        using var database = SqlServerTestDb.Create();
        await using var connection = database.OpenConnection();

        var ddl = await AdminDatabaseController.ReadDdlAsync(connection, "Missing", default);

        Assert.Null(ddl);
    }


    [Fact]
    public async Task LoadColumns_ReadsNullableAndPrimaryKeyFlags()
    {
        using var database = SqlServerTestDb.Create();
        await using var connection = database.OpenConnection();
        await ExecuteAsync(connection, "CREATE TABLE [dbo].[Sample] ([Id] int NOT NULL PRIMARY KEY, [Note] nvarchar(50) NULL, [Flag] bit NOT NULL);");

        var columns = await AdminDatabaseController.LoadColumnsAsync(connection, "Sample", default);

        Assert.Equal(3, columns.Count);
        Assert.Equal(["Id", "Note", "Flag"], columns.Select(c => c.Name).ToArray());
        Assert.Equal(["int", "nvarchar(50)", "bit"], columns.Select(c => c.Type).ToArray());
        Assert.True(columns[0].IsPrimaryKey);
        Assert.False(columns[1].IsPrimaryKey);
        Assert.False(columns[2].IsPrimaryKey);
    }

    private static async Task ExecuteAsync(SqlConnection connection, string sql)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }
}
