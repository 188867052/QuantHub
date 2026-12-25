using System.Data.Common;
using Microsoft.Data.SqlClient;
using QuantHub.Api.Data;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// 声明式 schema 同步：以表脚本为唯一来源，自动补列、增删/重建索引，
/// 并对残留列只告警不自动删除。
/// </summary>
public class SchemaSynchronizerTests
{
    private static TestDatabase OpenDatabase()
    {
        var database = SqlServerTestDb.Create();
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE [dbo].[__MigrationLogs] (
                [Id] bigint IDENTITY(1,1) PRIMARY KEY,
                [BatchId] nvarchar(450) NOT NULL DEFAULT N'',
                [ScriptType] nvarchar(450) NOT NULL,
                [Name] nvarchar(450) NOT NULL,
                [Checksum] nvarchar(max) NOT NULL,
                [Status] nvarchar(450) NOT NULL,
                [DurationMs] bigint NOT NULL DEFAULT 0,
                [Message] nvarchar(max) NOT NULL DEFAULT N'',
                [AppliedAt] nvarchar(max) NOT NULL
            );
            """;
        command.ExecuteNonQuery();
        return database;
    }

    private static Task WriteLogAsync(DbConnection conn, string batch, string type, string name,
        string reason, CancellationToken ct) => Task.CompletedTask;

    private static string WriteScripts(params (string File, string Sql)[] scripts)
    {
        var directory = Path.Combine(Path.GetTempPath(), $"quant-schema-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        foreach (var (file, sql) in scripts)
            File.WriteAllText(Path.Combine(directory, file), sql);
        return directory;
    }

    private static async Task<long> ScalarAsync(SqlConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return Convert.ToInt64(await command.ExecuteScalarAsync());
    }

    [Fact]
    public async Task AddsMissingColumns_UsingScriptDefinition()
    {
        var directory = WriteScripts(("T.sql", """
            IF OBJECT_ID(N'[dbo].[T]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[T] (
                    [Id] int IDENTITY(1,1) NOT NULL,
                    [Name] nvarchar(100) NOT NULL,
                    [Score] int NOT NULL DEFAULT 0,
                    [Note] nvarchar(100) NULL,
                    CONSTRAINT [PK_T] PRIMARY KEY ([Id])
                );
            END;
            """));
        try
        {
            using var database = OpenDatabase();
            await using var connection = database.OpenConnection();
            await using (var create = connection.CreateCommand())
            {
                // 模拟老库：只有 Id 和 Name，缺 Score/Note。
                create.CommandText = "CREATE TABLE [dbo].[T] ([Id] int IDENTITY(1,1) PRIMARY KEY, [Name] nvarchar(100) NOT NULL);";
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);

            Assert.Equal(2, applied);
            await using var check = connection.CreateCommand();
            check.CommandText = """
                SELECT c.[name], dc.[definition], c.[is_nullable]
                FROM sys.columns c
                LEFT JOIN sys.default_constraints dc ON dc.[parent_object_id] = c.[object_id] AND dc.[parent_column_id] = c.[column_id]
                WHERE c.[object_id] = OBJECT_ID(N'[dbo].[T]', N'U')
                ORDER BY c.[column_id];
                """;
            await using var reader = await check.ExecuteReaderAsync();
            var found = new Dictionary<string, (string? dflt, bool nullable)>();
            while (await reader.ReadAsync())
                found[reader.GetString(0)] = (reader.IsDBNull(1) ? null : reader.GetString(1), reader.GetBoolean(2));
            Assert.Equal("((0))", found["Score"].dflt);  // DEFAULT 0 + NOT NULL 原样保留
            Assert.False(found["Score"].nullable);
            Assert.Equal((null, true), found["Note"]);   // NULL 列
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task CreatesMissingIndexes()
    {
        var directory = WriteScripts(("T.sql", """
            IF OBJECT_ID(N'[dbo].[T]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[T] (
                    [Id] int IDENTITY(1,1) NOT NULL,
                    [Code] nvarchar(100) NOT NULL,
                    [Name] nvarchar(100) NULL,
                    CONSTRAINT [PK_T] PRIMARY KEY ([Id])
                );
            END;
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'IX_T_Code')
            CREATE UNIQUE INDEX [IX_T_Code] ON [dbo].[T] ([Code]);
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'IX_T_Name')
            CREATE INDEX [IX_T_Name] ON [dbo].[T] ([Name]) WHERE [Name] IS NOT NULL;
            """));
        try
        {
            using var database = OpenDatabase();
            await using var connection = database.OpenConnection();
            await using (var create = connection.CreateCommand())
            {
                create.CommandText = "CREATE TABLE [dbo].[T] ([Id] int IDENTITY(1,1) PRIMARY KEY, [Code] nvarchar(100) NOT NULL, [Name] nvarchar(100) NULL);";
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(2, applied);

            Assert.Equal(2L, await ScalarAsync(connection,
                "SELECT COUNT(*) FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] LIKE N'IX_T_%';"));
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task DropsExtraUserIndexes_ButKeepsAutoIndexes()
    {
        var directory = WriteScripts(("T.sql", """
            IF OBJECT_ID(N'[dbo].[T]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[T] (
                    [Id] int IDENTITY(1,1) NOT NULL,
                    [Code] nvarchar(100) NOT NULL UNIQUE,
                    [Name] nvarchar(100) NULL,
                    CONSTRAINT [PK_T] PRIMARY KEY ([Id])
                );
            END;
            """));
        try
        {
            using var database = OpenDatabase();
            await using var connection = database.OpenConnection();
            await using (var create = connection.CreateCommand())
            {
                create.CommandText = """
                    CREATE TABLE [dbo].[T] ([Id] int IDENTITY(1,1) PRIMARY KEY, [Code] nvarchar(100) NOT NULL UNIQUE, [Name] nvarchar(100) NULL);
                    CREATE INDEX [IX_T_Obsolete] ON [dbo].[T] ([Name]);
                    """;
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(1, applied); // 只删多余用户索引

            Assert.Equal(0L, await ScalarAsync(connection,
                "SELECT COUNT(*) FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'IX_T_Obsolete';"));

            // UNIQUE 约束自动建的索引（is_unique_constraint=1）必须保留。
            Assert.True(await ScalarAsync(connection,
                "SELECT COUNT(*) FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [is_unique_constraint] = 1;") > 0);
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task RebuildsIndex_WhenDefinitionChanged()
    {
        var directory = WriteScripts(("T.sql", """
            IF OBJECT_ID(N'[dbo].[T]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[T] (
                    [Id] int IDENTITY(1,1) NOT NULL,
                    [A] nvarchar(100) NULL,
                    [B] nvarchar(100) NULL,
                    CONSTRAINT [PK_T] PRIMARY KEY ([Id])
                );
            END;
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'IX_T_Ab')
            CREATE INDEX [IX_T_Ab] ON [dbo].[T] ([A], [B]);
            """));
        try
        {
            using var database = OpenDatabase();
            await using var connection = database.OpenConnection();
            await using (var create = connection.CreateCommand())
            {
                // 老库同名索引但列不同。
                create.CommandText = """
                    CREATE TABLE [dbo].[T] ([Id] int IDENTITY(1,1) PRIMARY KEY, [A] nvarchar(100) NULL, [B] nvarchar(100) NULL);
                    CREATE INDEX [IX_T_Ab] ON [dbo].[T] ([A]);
                    """;
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(2, applied); // drop + create

            Assert.Equal(2L, await ScalarAsync(connection, """
                SELECT COUNT(*) FROM sys.index_columns ic
                JOIN sys.indexes i ON i.[object_id] = ic.[object_id] AND i.[index_id] = ic.[index_id]
                WHERE ic.[object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND i.[name] = N'IX_T_Ab';
                """));
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task IsIdempotent_WhenAlreadyInSync()
    {
        var directory = WriteScripts(("T.sql", """
            IF OBJECT_ID(N'[dbo].[T]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[T] (
                    [Id] int IDENTITY(1,1) NOT NULL,
                    [Code] nvarchar(100) NOT NULL,
                    CONSTRAINT [PK_T] PRIMARY KEY ([Id])
                );
            END;
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'IX_T_Code')
            CREATE INDEX [IX_T_Code] ON [dbo].[T] ([Code]);
            """));
        try
        {
            using var database = OpenDatabase();
            await using var connection = database.OpenConnection();
            await using (var create = connection.CreateCommand())
            {
                create.CommandText = """
                    CREATE TABLE [dbo].[T] ([Id] int IDENTITY(1,1) PRIMARY KEY, [Code] nvarchar(100) NOT NULL);
                    CREATE INDEX [IX_T_Code] ON [dbo].[T] ([Code]);
                    """;
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(0, applied); // 已一致，不产生任何 DDL
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task RealMigrations_FreshDatabase_ProducesNoSchemaDrift()
    {
        // 用仓库真实脚本建全新库，再跑同步器：解析必须与建表结果完全一致，不产生任何 DDL。
        var migrations = Path.Combine(AppContext.BaseDirectory, "Migrations");
        Assert.True(Directory.Exists(migrations), $"迁移脚本未复制到测试输出目录：{migrations}");
        using var database = SqlServerTestDb.Create();
        await using var connection = database.OpenConnection();
        await MigrationRunner.ApplyAsync(connection, migrations);

        var applied = await SchemaSynchronizer.SynchronizeAsync(
            connection, Path.Combine(migrations, "Tables"), WriteLogAsync, "batch", CancellationToken.None);
        Assert.Equal(0, applied);
    }

    [Fact]
    public async Task MigrationRunner_EndToEnd_SyncsSchemaBeforeOnceScripts()
    {
        // 构造最小迁移目录，验证完整链路：Tables 建表 → synchronizer 补列/建索引 → once 脚本幂等跳过。
        var root = Path.Combine(Path.GetTempPath(), $"quant-migrate-e2e-{Guid.NewGuid():N}");
        var tables = Path.Combine(root, "Tables");
        var once = Path.Combine(root, "once");
        Directory.CreateDirectory(tables);
        Directory.CreateDirectory(once);
        try
        {
            var logSql = await File.ReadAllTextAsync(
                Path.Combine(AppContext.BaseDirectory, "Migrations", "Tables", "__MigrationLogs.sql"));
            await File.WriteAllTextAsync(Path.Combine(tables, "__MigrationLogs.sql"), logSql);
            await File.WriteAllTextAsync(Path.Combine(tables, "_Order.txt"), "__MigrationLogs.sql\nT.sql\n");
            await File.WriteAllTextAsync(Path.Combine(tables, "T.sql"), """
                IF OBJECT_ID(N'[dbo].[T]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[T] (
                        [Id] int IDENTITY(1,1) NOT NULL,
                        [Name] nvarchar(100) NOT NULL,
                        [Score] int NOT NULL DEFAULT 0,
                        CONSTRAINT [PK_T] PRIMARY KEY ([Id])
                    );
                END;
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'IX_T_Name')
                CREATE INDEX [IX_T_Name] ON [dbo].[T] ([Name]);
                """);
            // once 脚本重复补列（模拟历史脚本），synchronizer 已补列后应被跳过而非报错。
            await File.WriteAllTextAsync(Path.Combine(once, "T_add_score.sql"),
                "ALTER TABLE [dbo].[T] ADD [Score] int NOT NULL DEFAULT 0;\n");
            await File.WriteAllTextAsync(Path.Combine(once, "_Order.txt"), "T_add_score.sql\n");

            using var database = SqlServerTestDb.Create();
            await using (var connection = database.OpenConnection())
            {
                await MigrationRunner.ApplyAsync(connection, root);
                Assert.Equal(1L, await ScalarAsync(connection,
                    "SELECT COUNT(*) FROM sys.columns WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'Score';"));
                Assert.Equal(1L, await ScalarAsync(connection,
                    "SELECT COUNT(*) FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'IX_T_Name';"));

                // 二次执行：全链路幂等。
                await MigrationRunner.ApplyAsync(connection, root);
            }
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task DoesNotDropExtraColumns_OnlyWarns()
    {
        var directory = WriteScripts(("T.sql", """
            IF OBJECT_ID(N'[dbo].[T]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[T] (
                    [Id] int IDENTITY(1,1) NOT NULL,
                    [Name] nvarchar(100) NULL,
                    CONSTRAINT [PK_T] PRIMARY KEY ([Id])
                );
            END;
            """));
        try
        {
            using var database = OpenDatabase();
            await using var connection = database.OpenConnection();
            await using (var create = connection.CreateCommand())
            {
                // 老库多一个列（典型的 rename/delete 场景，应保留并告警）。
                create.CommandText = "CREATE TABLE [dbo].[T] ([Id] int IDENTITY(1,1) PRIMARY KEY, [Name] nvarchar(100) NULL, [OldColumn] nvarchar(100) NULL);";
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(0, applied); // 不自动删列

            Assert.Equal(1L, await ScalarAsync(connection,
                "SELECT COUNT(*) FROM sys.columns WHERE [object_id] = OBJECT_ID(N'[dbo].[T]', N'U') AND [name] = N'OldColumn';"));
        }
        finally { Directory.Delete(directory, recursive: true); }
    }
}
