using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;

namespace QuantHub.Api.Services.Sync;

/// <summary>
/// 启动时按配置为 53 个理杏仁公司接口各自建立独立数据表：
/// 固定列 + 文档声明输出字段的真实列 + PayloadJson 兜底。
/// 幂等：已存在的表只补缺失列；并把旧通用表 LixingerCompanyApiRows 的数据
/// 按 ApiKey 一次性拆分迁移到各自的表（NOT EXISTS 靠 RowKey 去重）。
/// </summary>
public static class LixingerCompanyTableInitializer
{
    public const string LegacyTable = "LixingerCompanyApiRows";

    public static async Task EnsureAsync(AppDbContext db, CancellationToken ct = default)
    {
        var connection = (SqlConnection)db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open) await connection.OpenAsync(ct);

        foreach (var spec in LixingerCompanyApiCatalog.All)
        {
            ct.ThrowIfCancellationRequested();
            await EnsureTableAsync(connection, spec, ct);
        }

        await MigrateLegacyAsync(connection, ct);
    }

    private static async Task EnsureTableAsync(SqlConnection connection, LixingerCompanyApiSpec spec, CancellationToken ct)
    {
        var table = LixingerCompanyTableSchema.TableName(spec);
        var q = LixingerCompanyTableSchema.Quote;
        var realColumns = LixingerCompanyTableSchema.RealColumns(spec);

        // 1) 建表（幂等）
        var columnDefs = new List<string>
        {
            $"{q(LixingerCompanyTableSchema.RowKeyColumn)} nvarchar(450) NOT NULL",
            $"{q(LixingerCompanyTableSchema.StockCodeColumn)} nvarchar(100) NULL",
            $"{q(LixingerCompanyTableSchema.DataDateColumn)} nvarchar(50) NULL"
        };
        foreach (var field in realColumns)
            columnDefs.Add($"{q(field.Name)} {LixingerCompanyTableSchema.SqlType(field.Type)} NULL");
        columnDefs.Add($"{q(LixingerCompanyTableSchema.PayloadColumn)} nvarchar(max) NOT NULL DEFAULT N'{{}}'");
        columnDefs.Add($"{q(LixingerCompanyTableSchema.SyncedColumn)} nvarchar(64) NOT NULL");
        columnDefs.Add($"CONSTRAINT {q($"PK_{table}")} PRIMARY KEY ({q(LixingerCompanyTableSchema.RowKeyColumn)})");

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $"""
                IF OBJECT_ID(N'[dbo].{q(table)}', N'U') IS NULL
                BEGIN
                    CREATE TABLE {q(table)} (
                        {string.Join(",\n        ", columnDefs)}
                    );
                END;
                """;
            await cmd.ExecuteNonQueryAsync(ct);
        }

        // 2) 补列：读取现有列，缺失的真实列用 ALTER TABLE ADD 补上
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var cols = connection.CreateCommand())
        {
            cols.CommandText = """
                SELECT [name] FROM sys.columns
                WHERE [object_id] = OBJECT_ID(@tbl, N'U')
                """;
            cols.Parameters.AddWithValue("@tbl", $"[dbo].{q(table)}");
            using var reader = await cols.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct)) existing.Add(reader.GetString(0));
        }
        foreach (var field in realColumns)
        {
            if (existing.Contains(field.Name)) continue;
            using var alter = connection.CreateCommand();
            alter.CommandText = $"ALTER TABLE {q(table)} ADD {q(field.Name)} {LixingerCompanyTableSchema.SqlType(field.Type)} NULL";
            await alter.ExecuteNonQueryAsync(ct);
        }

        // 3) 索引
        foreach (var column in new[] { LixingerCompanyTableSchema.StockCodeColumn, LixingerCompanyTableSchema.DataDateColumn })
        {
            var indexName = $"IX_{table}_{column}";
            using var idx = connection.CreateCommand();
            idx.CommandText = $"""
                IF NOT EXISTS (SELECT 1 FROM sys.indexes
                    WHERE [object_id] = OBJECT_ID(@tbl, N'U') AND [name] = @idx)
                BEGIN
                    CREATE INDEX {q(indexName)} ON {q(table)} ({q(column)});
                END;
                """;
            idx.Parameters.AddWithValue("@tbl", $"[dbo].{q(table)}");
            idx.Parameters.AddWithValue("@idx", indexName);
            await idx.ExecuteNonQueryAsync(ct);
        }
    }

    private static async Task MigrateLegacyAsync(SqlConnection connection, CancellationToken ct)
    {
        using (var exists = connection.CreateCommand())
        {
            exists.CommandText = "SELECT CASE WHEN OBJECT_ID(@name, N'U') IS NULL THEN 0 ELSE 1 END";
            exists.Parameters.AddWithValue("@name", $"[dbo].[{LegacyTable}]");
            if (Convert.ToInt32(await exists.ExecuteScalarAsync(ct)) == 0) return;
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
                sourceExprs.Add($"JSON_VALUE({q(LixingerCompanyTableSchema.PayloadColumn)}, '$.{field.Name}')");
            }
            targetColumns.Add(LixingerCompanyTableSchema.PayloadColumn);
            targetColumns.Add(LixingerCompanyTableSchema.SyncedColumn);
            sourceExprs.Add(q(LixingerCompanyTableSchema.PayloadColumn));
            sourceExprs.Add(q(LixingerCompanyTableSchema.SyncedColumn));

            using var cmd = connection.CreateCommand();
            cmd.CommandText = $@"
INSERT INTO {q(table)} ({string.Join(", ", targetColumns.Select(q))})
SELECT {string.Join(", ", sourceExprs)}
FROM {q(LegacyTable)}
WHERE [ApiKey]=@key
  AND NOT EXISTS (SELECT 1 FROM {q(table)} t WHERE t.[RowKey] = {q(LegacyTable)}.[RowKey]);";
            cmd.Parameters.AddWithValue("@key", spec.Key);
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }
}
