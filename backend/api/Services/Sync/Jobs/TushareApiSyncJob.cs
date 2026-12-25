using System.Globalization;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;

namespace QuantHub.Api.Services.Sync.Jobs;

/// <summary>
/// 通用 Tushare 积分接口同步任务：按配置（spec）调用 TushareClient.QueryAllAsync 拉取全部分页，
/// 把返回行按文档声明字段展开为真实列 + PayloadJson 兜底，以 RowKey 幂等写入该接口独立表。
/// 每个接口注册一个带不同 spec 的实例（见 Program.Services.AddSyncJobs）。
/// 请求限速由 TushareClient 内的 ApiRateLimiter 统一处理。
/// </summary>
public sealed class TushareApiSyncJob : ISyncJob
{
    private readonly TushareApiSpec _spec;
    private readonly TushareClient _client;
    private readonly ILogger<TushareApiSyncJob> _logger;

    public TushareApiSyncJob(TushareApiSpec spec, TushareClient client, ILogger<TushareApiSyncJob> logger)
    {
        _spec = spec;
        _client = client;
        _logger = logger;
    }

    public string JobKey => "tushare.api_" + _spec.Key;
    public string ApiName => _spec.ApiName;
    public string DisplayName => _spec.DisplayName + "（Tushare " + _spec.ApiName + "）";

    /// <summary>单次同步最多写入行数（防止超大接口一次拉爆）；可通过系统变量调整。</summary>
    private const int DefaultMaxRows = 100_000;
    private const string MaxRowsVariable = "Tushare.ApiMaxRows";

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync($"开始同步 Tushare {_spec.ApiName}（{_spec.DisplayName}）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，限流：{connection.RequestsPerSecond} 次/秒。");

        // 接口入参：使用文档声明的非分页参数，留空由接口用默认值；分页由 QueryAllAsync 处理。
        var parameters = new Dictionary<string, object?>();
        foreach (var input in _spec.Inputs)
        {
            if (input.Name is "limit" or "offset") continue;
            // 日期类参数默认给近 90 天，避免历史全量拉取消耗过多积分。
            if (input.Name is "start_date")
                parameters[input.Name] = DateTime.UtcNow.AddDays(-90).ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            else if (input.Name is "end_date")
                parameters[input.Name] = DateTime.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }

        TushareResult result;
        try
        {
            result = await _client.QueryAllAsync(_spec.ApiName, parameters, connection, ct, source: "sync:" + _spec.Key);
        }
        catch (InvalidOperationException ex)
        {
            await ctx.ErrorAsync($"调用接口失败：{ex.Message}");
            throw;
        }

        await ctx.InfoAsync($"拉取完成：共 {result.Items.Count} 行，{result.Fields.Length} 个字段（接口上报 total={result.TotalCount}）。");
        if (result.Items.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        var maxRows = await ResolveMaxRowsAsync(ctx, ct);
        var idx = TushareClient.IndexFields(result.Fields);
        var syncedAt = DateTime.UtcNow;
        var rowKeyFields = _spec.RowKeyFields.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var realColumns = TushareApiTableSchema.RealColumns(_spec);

        var prepared = new List<PreparedRow>(Math.Min(result.Items.Count, maxRows));
        var skipped = 0;
        foreach (var item in result.Items)
        {
            if (prepared.Count >= maxRows) break;
            var row = BuildRow(item, idx, rowKeyFields, realColumns, syncedAt);
            if (row is null) { skipped++; continue; }
            prepared.Add(row);
        }
        if (skipped > 0)
            await ctx.WarnAsync($"跳过 {skipped} 行（主键字段全空）。");
        if (prepared.Count == 0)
        {
            await ctx.WarnAsync("没有可写入的行，本次结束。");
            return 0;
        }

        var written = await FlushAsync(ctx.Db, prepared, ct);
        await ctx.InfoAsync($"同步完成：写入 {written} 行到独立表 [{_spec.Key}]。");
        return written;
    }

    private PreparedRow? BuildRow(
        object?[] item,
        Dictionary<string, int> idx,
        IReadOnlyList<string> rowKeyFields,
        IReadOnlyList<ApiField> realColumns,
        DateTime syncedAt)
    {
        var keyParts = new List<string>();
        foreach (var field in rowKeyFields)
        {
            var value = TushareClient.GetCell(item, idx, field);
            keyParts.Add(string.IsNullOrWhiteSpace(value) ? "-" : value);
        }
        var rowKey = string.Join("|", keyParts);
        if (string.IsNullOrWhiteSpace(rowKey) || rowKey.All(c => c == '|' || c == '-')) return null;

        // 股票代码 / 数据日期：按已知别名读取。
        var stockCode = FirstCell(item, idx, "ts_code", "stock_code");
        var dataDate = _spec.DateField is not null ? TushareClient.GetCell(item, idx, _spec.DateField) : null;

        // 真实列值：按文档声明字段从返回行读取。
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (var field in realColumns)
        {
            var column = TushareApiTableSchema.PhysicalColumn(field.Name);
            values[column] = ToDbValue(TushareClient.GetCell(item, idx, field.Name));
        }

        // PayloadJson：用字段名 -> 值重建完整行对象，保留所有原始字段。
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var kv in idx)
            payload[kv.Key] = ToJsonValue(item[kv.Value]);

        return new PreparedRow(rowKey, stockCode, dataDate, values,
            JsonSerializer.Serialize(payload), syncedAt);
    }

    private static string? FirstCell(object?[] item, Dictionary<string, int> idx, params string[] names)
    {
        foreach (var name in names)
        {
            var value = TushareClient.GetCell(item, idx, name);
            if (!string.IsNullOrWhiteSpace(value)) return value;
        }
        return null;
    }

    private static object? ToDbValue(string? raw)
        => string.IsNullOrWhiteSpace(raw) ? DBNull.Value : raw;

    private static object? ToJsonValue(object? value)
    {
        if (value is null) return null;
        if (value is JsonElement el)
            return el.ValueKind switch
            {
                JsonValueKind.Null or JsonValueKind.Undefined => null,
                JsonValueKind.String => el.GetString(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Number => el.TryGetDouble(out var d) ? d : el.GetRawText(),
                _ => el.GetRawText()
            };
        return value;
    }

    private async Task<int> FlushAsync(AppDbContext db, IReadOnlyList<PreparedRow> rows, CancellationToken ct)
    {
        var connection = (SqlConnection)db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open) await connection.OpenAsync(ct);
        var q = TushareApiTableSchema.Quote;
        var table = q(TushareApiTableSchema.TableName(_spec));
        var realColumns = TushareApiTableSchema.RealColumns(_spec);

        var columns = new List<string>
        {
            TushareApiTableSchema.RowKeyColumn,
            TushareApiTableSchema.StockCodeColumn,
            TushareApiTableSchema.DataDateColumn
        };
        columns.AddRange(realColumns.Select(f => f.Name));
        columns.Add(TushareApiTableSchema.PayloadColumn);
        columns.Add(TushareApiTableSchema.SyncedColumn);

        var columnList = string.Join(", ", columns.Select(q));
        var placeholders = string.Join(", ", columns.Select(c => "@" + c));
        var sourceCols = string.Join(", ", columns.Select(c => "S." + q(c)));
        var updateSet = string.Join(",\n    ", columns
            .Where(c => !string.Equals(c, TushareApiTableSchema.RowKeyColumn, StringComparison.OrdinalIgnoreCase))
            .Select(c => $"T.{q(c)}=S.{q(c)}"));

        var sql = $@"
MERGE INTO {table} AS T
USING (VALUES ({placeholders})) AS S ({columnList})
ON T.{q(TushareApiTableSchema.RowKeyColumn)} = S.{q(TushareApiTableSchema.RowKeyColumn)}
WHEN MATCHED THEN UPDATE SET
    {updateSet}
WHEN NOT MATCHED THEN INSERT ({columnList}) VALUES ({sourceCols});";

        var written = 0;
        using (var tx = await connection.BeginTransactionAsync(ct))
        {
            foreach (var row in rows)
            {
                using var cmd = connection.CreateCommand();
                cmd.Transaction = (SqlTransaction)tx;
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("@RowKey", row.RowKey);
                cmd.Parameters.AddWithValue("@StockCode", row.StockCode is null ? DBNull.Value : row.StockCode);
                cmd.Parameters.AddWithValue("@DataDate", row.DataDate is null ? DBNull.Value : row.DataDate);
                foreach (var field in realColumns)
                {
                    var column = TushareApiTableSchema.PhysicalColumn(field.Name);
                    var val = row.Values.TryGetValue(column, out var v) ? v : DBNull.Value;
                    cmd.Parameters.AddWithValue("@" + field.Name, val ?? DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@PayloadJson", row.PayloadJson);
                cmd.Parameters.AddWithValue("@SyncedAtUtc", row.SyncedAtUtc.ToString("O"));
                await cmd.ExecuteNonQueryAsync(ct);
                written++;
            }
            await tx.CommitAsync(ct);
        }
        return written;
    }

    private async Task<int> ResolveMaxRowsAsync(SyncRunContext ctx, CancellationToken ct)
    {
        var values = await ctx.Variables.GetValuesAsync([MaxRowsVariable], ct);
        return int.TryParse(values.TryGetValue(MaxRowsVariable, out var raw) ? raw : null, out var n) && n > 0
            ? Math.Min(n, 1_000_000)
            : DefaultMaxRows;
    }

    private sealed record PreparedRow(
        string RowKey,
        string? StockCode,
        string? DataDate,
        IReadOnlyDictionary<string, object?> Values,
        string PayloadJson,
        DateTime SyncedAtUtc);
}
