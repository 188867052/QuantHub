using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// 启动时按配置为 53 个理杏仁公司接口各自建立独立数据表：
/// 固定列 + 文档声明输出字段的真实列 + PayloadJson 兜底。
/// 幂等：已存在的表只补缺失列；并把旧通用表 LixingerCompanyApiRows 的数据
/// 按 ApiKey 一次性拆分迁移到各自的表（INSERT OR IGNORE，靠 RowKey 去重）。
/// </summary>
public static class LixingerCompanyTableInitializer
{
    public const string LegacyTable = "LixingerCompanyApiRows";

    public static async Task EnsureAsync(AppDbContext db, CancellationToken ct = default)
    {
        var connection = (SqliteConnection)db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open) await connection.OpenAsync(ct);

        foreach (var spec in LixingerCompanyApiCatalog.All)
        {
            ct.ThrowIfCancellationRequested();
            await EnsureTableAsync(connection, spec, ct);
        }

        await MigrateLegacyAsync(connection, ct);
    }

    private static async Task EnsureTableAsync(SqliteConnection connection, LixingerCompanyApiSpec spec, CancellationToken ct)
    {
        var table = LixingerCompanyTableSchema.TableName(spec);
        var q = LixingerCompanyTableSchema.Quote;
        var realColumns = LixingerCompanyTableSchema.RealColumns(spec);

        // 1) 建表（IF NOT EXISTS）
        var columnDefs = new List<string>
        {
            $"{q(LixingerCompanyTableSchema.RowKeyColumn)} TEXT NOT NULL PRIMARY KEY",
            $"{q(LixingerCompanyTableSchema.StockCodeColumn)} TEXT NULL",
            $"{q(LixingerCompanyTableSchema.DataDateColumn)} TEXT NULL"
        };
        foreach (var field in realColumns)
            columnDefs.Add($"{q(field.Name)} {LixingerCompanyTableSchema.SqlType(field.Type)} NULL");
        columnDefs.Add($"{q(LixingerCompanyTableSchema.PayloadColumn)} TEXT NOT NULL DEFAULT '{{}}'");
        columnDefs.Add($"{q(LixingerCompanyTableSchema.SyncedColumn)} TEXT NOT NULL");

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $"CREATE TABLE IF NOT EXISTS {q(table)} (\n    " + string.Join(",\n    ", columnDefs) + "\n);";
            await cmd.ExecuteNonQueryAsync(ct);
        }

        // 2) 补列：读取现有列，缺失的真实列用 ALTER TABLE ADD COLUMN 补上
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var pragma = connection.CreateCommand())
        {
            pragma.CommandText = $"PRAGMA table_info({q(table)})";
            using var reader = await pragma.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct)) existing.Add(reader.GetString(1));
        }
        foreach (var field in realColumns)
        {
            if (existing.Contains(field.Name)) continue;
            using var alter = connection.CreateCommand();
            alter.CommandText = $"ALTER TABLE {q(table)} ADD COLUMN {q(field.Name)} {LixingerCompanyTableSchema.SqlType(field.Type)} NULL";
            await alter.ExecuteNonQueryAsync(ct);
        }

        // 3) 索引
        foreach (var column in new[] { LixingerCompanyTableSchema.StockCodeColumn, LixingerCompanyTableSchema.DataDateColumn })
        {
            using var idx = connection.CreateCommand();
            idx.CommandText = $"CREATE INDEX IF NOT EXISTS {q($"IX_{table}_{column}")} ON {q(table)} ({q(column)})";
            await idx.ExecuteNonQueryAsync(ct);
        }
    }

    private static async Task MigrateLegacyAsync(SqliteConnection connection, CancellationToken ct)
    {
        // 旧通用表不存在则无需迁移
        using (var exists = connection.CreateCommand())
        {
            exists.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=$name";
            exists.Parameters.AddWithValue("$name", LegacyTable);
            if (Convert.ToInt64(await exists.ExecuteScalarAsync(ct)) == 0) return;
        }

        foreach (var spec in LixingerCompanyApiCatalog.All)
        {
            ct.ThrowIfCancellationRequested();
            var table = LixingerCompanyTableSchema.TableName(spec);
            var q = LixingerCompanyTableSchema.Quote;
            var realColumns = LixingerCompanyTableSchema.RealColumns(spec);

            var targetColumns = new List<string>
            {
                LixingerCompanyTableSchema.RowKeyColumn,
                LixingerCompanyTableSchema.StockCodeColumn,
                LixingerCompanyTableSchema.DataDateColumn
            };
            var sourceExprs = new List<string>
            {
                q(LixingerCompanyTableSchema.RowKeyColumn),
                q(LixingerCompanyTableSchema.StockCodeColumn),
                q(LixingerCompanyTableSchema.DataDateColumn)
            };
            foreach (var field in realColumns)
            {
                targetColumns.Add(field.Name);
                sourceExprs.Add($"json_extract({q(LixingerCompanyTableSchema.PayloadColumn)}, '$.{field.Name}')");
            }
            targetColumns.Add(LixingerCompanyTableSchema.PayloadColumn);
            targetColumns.Add(LixingerCompanyTableSchema.SyncedColumn);
            sourceExprs.Add(q(LixingerCompanyTableSchema.PayloadColumn));
            sourceExprs.Add(q(LixingerCompanyTableSchema.SyncedColumn));

            using var cmd = connection.CreateCommand();
            cmd.CommandText = $@"
INSERT OR IGNORE INTO {q(table)} ({string.Join(", ", targetColumns.Select(q))})
SELECT {string.Join(", ", sourceExprs)}
FROM {q(LegacyTable)}
WHERE [ApiKey]=$key;";
            cmd.Parameters.AddWithValue("$key", spec.Key);
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }
}
