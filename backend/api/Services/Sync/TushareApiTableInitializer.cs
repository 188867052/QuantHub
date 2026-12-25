using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;

namespace QuantHub.Api.Services.Sync;

/// <summary>
/// 启动时按配置为 Tushare 积分接口各自建立独立数据表：
/// 固定列 + 文档声明输出字段的真实列 + PayloadJson 兜底。
/// 幂等：已存在的表只补缺失列。已有独立表的接口（12 个基础接口）跳过，避免结构冲突。
/// </summary>
public static class TushareApiTableInitializer
{
    public static async Task EnsureAsync(AppDbContext db, CancellationToken ct = default)
    {
        var connection = (SqlConnection)db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open) await connection.OpenAsync(ct);

        foreach (var spec in TushareApiCatalog.All.Where(s => !s.AlreadyExists))
        {
            ct.ThrowIfCancellationRequested();
            await EnsureTableAsync(connection, spec, ct);
        }
    }

    private static async Task EnsureTableAsync(SqlConnection connection, TushareApiSpec spec, CancellationToken ct)
    {
        var table = TushareApiTableSchema.TableName(spec);
        var q = TushareApiTableSchema.Quote;
        var realColumns = TushareApiTableSchema.RealColumns(spec);

        var columnDefs = new List<string>
        {
            $"{q(TushareApiTableSchema.RowKeyColumn)} nvarchar(450) NOT NULL",
            $"{q(TushareApiTableSchema.StockCodeColumn)} nvarchar(100) NULL",
            $"{q(TushareApiTableSchema.DataDateColumn)} nvarchar(50) NULL"
        };
        foreach (var field in realColumns)
            columnDefs.Add($"{q(field.Name)} {TushareApiTableSchema.SqlType(field.Type)} NULL");
        columnDefs.Add($"{q(TushareApiTableSchema.PayloadColumn)} nvarchar(max) NOT NULL DEFAULT N'{{}}'");
        columnDefs.Add($"{q(TushareApiTableSchema.SyncedColumn)} nvarchar(64) NOT NULL");
        columnDefs.Add($"CONSTRAINT {q($"PK_{table}")} PRIMARY KEY ({q(TushareApiTableSchema.RowKeyColumn)})");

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

        // 补列：已存在的表缺失的真实列用 ALTER TABLE ADD 补上。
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
            alter.CommandText = $"ALTER TABLE {q(table)} ADD {q(field.Name)} {TushareApiTableSchema.SqlType(field.Type)} NULL";
            await alter.ExecuteNonQueryAsync(ct);
        }

        // 索引
        foreach (var column in new[] { TushareApiTableSchema.StockCodeColumn, TushareApiTableSchema.DataDateColumn })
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
}
