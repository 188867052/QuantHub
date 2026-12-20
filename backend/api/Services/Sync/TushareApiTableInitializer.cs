using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// 启动时按配置为 Tushare 积分接口各自建立独立数据表：
/// 固定列 + 文档声明输出字段的真实列 + PayloadJson 兜底。
/// 幂等：已存在的表只补缺失列。已有独立表的接口（12 个基础接口）跳过，避免结构冲突。
/// </summary>
public static class TushareApiTableInitializer
{
    public static async Task EnsureAsync(AppDbContext db, CancellationToken ct = default)
    {
        var connection = (SqliteConnection)db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open) await connection.OpenAsync(ct);

        foreach (var spec in TushareApiCatalog.All.Where(s => !s.AlreadyExists))
        {
            ct.ThrowIfCancellationRequested();
            await EnsureTableAsync(connection, spec, ct);
        }
    }

    private static async Task EnsureTableAsync(SqliteConnection connection, TushareApiSpec spec, CancellationToken ct)
    {
        var table = TushareApiTableSchema.TableName(spec);
        var q = TushareApiTableSchema.Quote;
        var realColumns = TushareApiTableSchema.RealColumns(spec);

        var columnDefs = new List<string>
        {
            $"{q(TushareApiTableSchema.RowKeyColumn)} TEXT NOT NULL PRIMARY KEY",
            $"{q(TushareApiTableSchema.StockCodeColumn)} TEXT NULL",
            $"{q(TushareApiTableSchema.DataDateColumn)} TEXT NULL"
        };
        foreach (var field in realColumns)
            columnDefs.Add($"{q(field.Name)} {TushareApiTableSchema.SqlType(field.Type)} NULL");
        columnDefs.Add($"{q(TushareApiTableSchema.PayloadColumn)} TEXT NOT NULL DEFAULT '{{}}'");
        columnDefs.Add($"{q(TushareApiTableSchema.SyncedColumn)} TEXT NOT NULL");

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $"CREATE TABLE IF NOT EXISTS {q(table)} (\n    " + string.Join(",\n    ", columnDefs) + "\n);";
            await cmd.ExecuteNonQueryAsync(ct);
        }

        // 补列：已存在的表缺失的真实列用 ALTER TABLE ADD COLUMN 补上。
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
            alter.CommandText = $"ALTER TABLE {q(table)} ADD COLUMN {q(field.Name)} {TushareApiTableSchema.SqlType(field.Type)} NULL";
            await alter.ExecuteNonQueryAsync(ct);
        }

        // 索引
        foreach (var column in new[] { TushareApiTableSchema.StockCodeColumn, TushareApiTableSchema.DataDateColumn })
        {
            using var idx = connection.CreateCommand();
            idx.CommandText = $"CREATE INDEX IF NOT EXISTS {q($"IX_{table}_{column}")} ON {q(table)} ({q(column)})";
            await idx.ExecuteNonQueryAsync(ct);
        }
    }
}
