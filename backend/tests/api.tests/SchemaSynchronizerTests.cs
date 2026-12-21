using System.Data.Common;
using Microsoft.Data.Sqlite;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// 声明式 schema 同步：以表脚本为唯一来源，自动补列、增删/重建索引，
/// 并对残留列只告警不自动删除。
/// </summary>
public class SchemaSynchronizerTests
{
    private static async Task<SqliteConnection> OpenAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE [__MigrationLogs] (
                [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                [BatchId] TEXT NOT NULL DEFAULT '',
                [ScriptType] TEXT NOT NULL,
                [Name] TEXT NOT NULL,
                [Checksum] TEXT NOT NULL,
                [Status] TEXT NOT NULL,
                [DurationMs] INTEGER NOT NULL DEFAULT 0,
                [Message] TEXT NOT NULL DEFAULT '',
                [AppliedAt] TEXT NOT NULL
            );
            """;
        await command.ExecuteNonQueryAsync();
        return connection;
    }

    private static Task WriteLogAsync(DbConnection conn, string batch, string type, string name,
        string reason, CancellationToken ct)
    {
        // 测试里无需落库，synchronizer 只依赖回调不抛异常。
        return Task.CompletedTask;
    }

    private static string WriteScripts(params (string File, string Sql)[] scripts)
    {
        var directory = Path.Combine(Path.GetTempPath(), $"quant-schema-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        foreach (var (file, sql) in scripts)
            File.WriteAllText(Path.Combine(directory, file), sql);
        return directory;
    }

    [Fact]
    public async Task AddsMissingColumns_UsingScriptDefinition()
    {
        var directory = WriteScripts(("T.sql", """
            CREATE TABLE IF NOT EXISTS [T] (
                [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                [Name] TEXT NOT NULL,
                [Score] INTEGER NOT NULL DEFAULT 0,
                [Note] TEXT NULL
            );
            """));
        try
        {
            await using var connection = await OpenAsync();
            await using (var create = connection.CreateCommand())
            {
                // 模拟老库：只有 Id 和 Name，缺 Score/Note。
                create.CommandText = "CREATE TABLE [T] ([Id] INTEGER PRIMARY KEY AUTOINCREMENT, [Name] TEXT NOT NULL);";
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);

            Assert.Equal(2, applied);
            await using var check = connection.CreateCommand();
            check.CommandText = "SELECT [name], [dflt_value], [notnull] FROM pragma_table_info('T') ORDER BY [cid];";
            await using var reader = await check.ExecuteReaderAsync();
            var found = new Dictionary<string, (string? dflt, long notnull)>();
            while (await reader.ReadAsync())
                found[reader.GetString(0)] = (reader.IsDBNull(1) ? null : reader.GetString(1), reader.GetInt64(2));
            Assert.Equal(("0", 1L), found["Score"]);   // DEFAULT 0 + NOT NULL 原样保留
            Assert.Equal((null, 0L), found["Note"]);   // NULL 列
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task CreatesMissingIndexes()
    {
        var directory = WriteScripts(("T.sql", """
            CREATE TABLE IF NOT EXISTS [T] (
                [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                [Code] TEXT NOT NULL,
                [Name] TEXT NULL
            );
            CREATE UNIQUE INDEX IF NOT EXISTS [IX_T_Code] ON [T] ([Code]);
            CREATE INDEX IF NOT EXISTS [IX_T_Name] ON [T] ([Name]) WHERE [Name] IS NOT NULL;
            """));
        try
        {
            await using var connection = await OpenAsync();
            await using (var create = connection.CreateCommand())
            {
                create.CommandText = "CREATE TABLE [T] ([Id] INTEGER PRIMARY KEY AUTOINCREMENT, [Code] TEXT NOT NULL, [Name] TEXT NULL);";
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(2, applied);

            await using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name LIKE 'IX_T_%';";
            Assert.Equal(2L, Convert.ToInt64(await check.ExecuteScalarAsync()));
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task DropsExtraUserIndexes_ButKeepsAutoIndexes()
    {
        var directory = WriteScripts(("T.sql", """
            CREATE TABLE IF NOT EXISTS [T] (
                [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                [Code] TEXT NOT NULL UNIQUE,
                [Name] TEXT NULL
            );
            """));
        try
        {
            await using var connection = await OpenAsync();
            await using (var create = connection.CreateCommand())
            {
                create.CommandText = """
                    CREATE TABLE [T] ([Id] INTEGER PRIMARY KEY AUTOINCREMENT, [Code] TEXT NOT NULL UNIQUE, [Name] TEXT NULL);
                    CREATE INDEX [IX_T_Obsolete] ON [T] ([Name]);
                    """;
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(1, applied); // 只删多余用户索引

            await using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='IX_T_Obsolete';";
            Assert.Equal(0L, Convert.ToInt64(await check.ExecuteScalarAsync()));

            // UNIQUE 约束自动建的 sqlite_autoindex 必须保留（sql IS NULL，无法 DROP）。
            await using var auto = connection.CreateCommand();
            auto.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name LIKE 'sqlite_autoindex%';";
            Assert.True(Convert.ToInt64(await auto.ExecuteScalarAsync()) > 0);
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task RebuildsIndex_WhenDefinitionChanged()
    {
        var directory = WriteScripts(("T.sql", """
            CREATE TABLE IF NOT EXISTS [T] (
                [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                [A] TEXT NULL,
                [B] TEXT NULL
            );
            CREATE INDEX IF NOT EXISTS [IX_T_Ab] ON [T] ([A], [B]);
            """));
        try
        {
            await using var connection = await OpenAsync();
            await using (var create = connection.CreateCommand())
            {
                // 老库同名索引但列不同。
                create.CommandText = """
                    CREATE TABLE [T] ([Id] INTEGER PRIMARY KEY AUTOINCREMENT, [A] TEXT NULL, [B] TEXT NULL);
                    CREATE INDEX [IX_T_Ab] ON [T] ([A]);
                    """;
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(2, applied); // drop + create

            await using var check = connection.CreateCommand();
            check.CommandText = "SELECT [sql] FROM sqlite_master WHERE type='index' AND name='IX_T_Ab';";
            var sql = (string?)await check.ExecuteScalarAsync();
            Assert.NotNull(sql);
            Assert.Contains("[A], [B]", sql);
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Fact]
    public async Task IsIdempotent_WhenAlreadyInSync()
    {
        var directory = WriteScripts(("T.sql", """
            CREATE TABLE IF NOT EXISTS [T] (
                [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                [Code] TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS [IX_T_Code] ON [T] ([Code]);
            """));
        try
        {
            await using var connection = await OpenAsync();
            await using (var create = connection.CreateCommand())
            {
                create.CommandText = """
                    CREATE TABLE [T] ([Id] INTEGER PRIMARY KEY AUTOINCREMENT, [Code] TEXT NOT NULL);
                    CREATE INDEX [IX_T_Code] ON [T] ([Code]);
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
        var directory = Path.Combine(Path.GetTempPath(), $"quant-schema-real-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        try
        {
            await using var connection = new SqliteConnection($"Data Source={Path.Combine(directory, "fresh.db")}");
            await MigrationRunner.ApplyAsync(connection, migrations);

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, Path.Combine(migrations, "Tables"), WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(0, applied);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(directory, recursive: true);
        }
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
                CREATE TABLE IF NOT EXISTS [T] (
                    [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                    [Name] TEXT NOT NULL,
                    [Score] INTEGER NOT NULL DEFAULT 0
                );
                CREATE INDEX IF NOT EXISTS [IX_T_Name] ON [T] ([Name]);
                """);
            // once 脚本重复补列（模拟历史脚本），synchronizer 已补列后应被跳过而非报错。
            await File.WriteAllTextAsync(Path.Combine(once, "T_add_score.sql"),
                "ALTER TABLE [T] ADD COLUMN [Score] INTEGER NOT NULL DEFAULT 0;\n");
            await File.WriteAllTextAsync(Path.Combine(once, "_Order.txt"), "T_add_score.sql\n");

            // 用文件库：ApplyAsync 会关闭它自己打开的连接，内存库关闭后数据会丢失。
            // 内层作用域确保连接先释放，finally 才能删掉数据库文件。
            {
                await using var connection = new SqliteConnection($"Data Source={Path.Combine(root, "e2e.db")}");
                await MigrationRunner.ApplyAsync(connection, root);
                await connection.OpenAsync();
                await using var check = connection.CreateCommand();
                check.CommandText = "SELECT COUNT(*) FROM pragma_table_info('T') WHERE [name]='Score';";
                Assert.Equal(1L, Convert.ToInt64(await check.ExecuteScalarAsync()));
                await using var index = connection.CreateCommand();
                index.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='IX_T_Name';";
                Assert.Equal(1L, Convert.ToInt64(await index.ExecuteScalarAsync()));

                // 二次执行：全链路幂等。
                await MigrationRunner.ApplyAsync(connection, root);
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task DoesNotDropExtraColumns_OnlyWarns()
    {
        var directory = WriteScripts(("T.sql", """
            CREATE TABLE IF NOT EXISTS [T] (
                [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
                [Name] TEXT NULL
            );
            """));
        try
        {
            await using var connection = await OpenAsync();
            await using (var create = connection.CreateCommand())
            {
                // 老库多一个列（典型的 rename/delete 场景，应保留并告警）。
                create.CommandText = "CREATE TABLE [T] ([Id] INTEGER PRIMARY KEY AUTOINCREMENT, [Name] TEXT NULL, [OldColumn] TEXT NULL);";
                await create.ExecuteNonQueryAsync();
            }

            var applied = await SchemaSynchronizer.SynchronizeAsync(
                connection, directory, WriteLogAsync, "batch", CancellationToken.None);
            Assert.Equal(0, applied); // 不自动删列

            await using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM pragma_table_info('T') WHERE [name]='OldColumn';";
            Assert.Equal(1L, Convert.ToInt64(await check.ExecuteScalarAsync()));
        }
        finally { Directory.Delete(directory, recursive: true); }
    }
}
