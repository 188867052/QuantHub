using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Models;

namespace QuantHub.Api.Services.Sync.Jobs;

/// <summary>
/// 通用理杏仁「公司接口」同步任务：按配置遍历本地股票代码逐只拉取，
/// 原始 JSON 行按文档声明字段展开为真实列、并保留 PayloadJson 兜底，
/// 以 RowKey 幂等写入该接口对应的独立表（见表 LixingerCompanyTableSchema）。
/// 每个接口注册一个带不同 spec 的实例（见 Program.Services.AddSyncJobs）。
/// </summary>
public sealed class LixingerCompanyApiSyncJob : ISyncJob
{
    private readonly LixingerCompanyApiSpec _spec;
    private readonly LixingerClient _client;
    private readonly ILogger<LixingerCompanyApiSyncJob> _logger;

    public LixingerCompanyApiSyncJob(
        LixingerCompanyApiSpec spec,
        LixingerClient client,
        ILogger<LixingerCompanyApiSyncJob> logger)
    {
        _spec = spec;
        _client = client;
        _logger = logger;
    }

    public string JobKey => "lixinger.company_" + _spec.Key.Replace("lixinger_cn_", string.Empty, StringComparison.OrdinalIgnoreCase);
    public string ApiName => _spec.ApiName + "（理杏仁）";
    public string DisplayName => _spec.DisplayName + "（理杏仁 " + _spec.ApiName + "）";

    // 每次运行最多处理的股票数；可通过系统变量 Lixinger.CompanyStockLimit 调整。
    private const int DefaultStockLimit = 200;
    private const string StockLimitVariable = "Lixinger.CompanyStockLimit";

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync($"开始同步理杏仁 {_spec.ApiName}（{_spec.DisplayName}）...");
        var connection = await ctx.Variables.GetLixingerConnectionAsync(ct);
        var syncedAt = DateTime.UtcNow;

        return _spec.FetchMode == LixingerFetchMode.AllAtOnce
            ? await ExecuteAllAtOnceAsync(ctx, connection, syncedAt, ct)
            : await ExecutePerStockAsync(ctx, connection, syncedAt, ct);
    }

    /// <summary>全市场汇总接口：一次请求拉全部行，行内自带 stockCode。</summary>
    private async Task<int> ExecuteAllAtOnceAsync(
        SyncRunContext ctx, LixingerConnection connection, DateTime syncedAt, CancellationToken ct)
    {
        await ctx.InfoAsync("全市场汇总接口：一次拉取全部数据。");
        var parameters = BuildBaseParams();
        parameters["pageIndex"] = 0;
        var (total, rawRows) = await _client.QueryAsync(connection, _spec.ApiName, parameters, ct);
        await ctx.InfoAsync($"接口返回 {rawRows.Count} 行（total={total}）。");

        if (rawRows.Count == 0)
        {
            await ctx.WarnAsync("接口本次无数据返回。");
            return 0;
        }

        var pageRows = new List<PreparedRow>();
        foreach (var e in rawRows)
        {
            var row = BuildRow(e, ReadString(e, "stockCode") ?? string.Empty, syncedAt);
            if (row is not null) pageRows.Add(row);
        }
        var written = 0;
        // 分批落库，控制事务大小。
        for (var i = 0; i < pageRows.Count; i += 500)
        {
            var batch = pageRows.GetRange(i, Math.Min(500, pageRows.Count - i));
            written += await FlushAsync(ctx.Db, batch, ct);
        }
        await ctx.InfoAsync($"同步完成：写入 {written} 行。");
        return written;
    }

    /// <summary>逐股票接口：遍历本地股票代码，逐只拉取。</summary>
    private async Task<int> ExecutePerStockAsync(
        SyncRunContext ctx, LixingerConnection connection, DateTime syncedAt, CancellationToken ct)
    {
        var stockLimit = await ResolveStockLimitAsync(ctx, ct);
        var codes = await ctx.Db.LixingerCompanies.AsNoTracking()
            .Where(c => c.StockCode != null && c.StockCode != "")
            .OrderBy(c => c.StockCode)
            .Take(stockLimit)
            .Select(c => c.StockCode!)
            .ToListAsync(ct);

        if (codes.Count == 0)
        {
            await ctx.WarnAsync("本地公司表为空，请先运行「A 股公司基础信息」同步任务。");
            return 0;
        }

        await ctx.InfoAsync($"待处理股票 {codes.Count} 只（上限 {stockLimit}）。");
        var written = 0;
        var emptyCount = 0;
        var errorCount = 0;
        var pageRows = new List<PreparedRow>();

        foreach (var code in codes)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var parameters = BuildParams(code);
                var (_, rawRows) = await _client.QueryAsync(connection, _spec.ApiName, parameters, ct);
                if (rawRows.Count == 0) emptyCount++;

                foreach (var e in rawRows)
                {
                    var rowCode = ReadString(e, "stockCode") ?? code;
                    var row = BuildRow(e, rowCode, syncedAt);
                    if (row is null) continue;
                    pageRows.Add(row);
                }

                // 每 100 行落一次库，控制内存与事务大小。
                if (pageRows.Count >= 100)
                {
                    written += await FlushAsync(ctx.Db, pageRows, ct);
                    pageRows.Clear();
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                errorCount++;
                _logger.LogWarning(ex, "Lixinger {Path} failed for {Code}.", _spec.ApiName, code);
                if (errorCount <= 3)
                    await ctx.WarnAsync($"股票 {code} 拉取失败：{ex.Message}");
            }
        }

        if (pageRows.Count > 0)
            written += await FlushAsync(ctx.Db, pageRows, ct);

        await ctx.InfoAsync($"同步完成：写入 {written} 行，空数据 {emptyCount} 只，失败 {errorCount} 只。");
        return written;
    }

    /// <summary>基础参数：日期范围 + FixedParams，两种模式共用。</summary>
    private Dictionary<string, object?> BuildBaseParams()
    {
        var p = new Dictionary<string, object?>();
        if (_spec.NeedsStartDate)
        {
            var days = _spec.Key.Contains("revenue") || _spec.Key.Contains("pledge")
                || _spec.Key.Contains("change") || _spec.Key.Contains("fs_") || _spec.Key.Contains("inquiry")
                || _spec.Key.Contains("fundamental") ? 365 : 90;
            p["startDate"] = DateTime.UtcNow.AddDays(-days).ToString("yyyy-MM-dd");
            p["endDate"] = DateTime.UtcNow.ToString("yyyy-MM-dd");
        }
        if (_spec.FixedParams is not null)
            foreach (var kv in _spec.FixedParams) p[kv.Key] = kv.Value;
        return p;
    }

    private Dictionary<string, object?> BuildParams(string code)
    {
        var p = BuildBaseParams();
        // fundamental/fs 接口要求 stockCodes 数组 + metricsList；其余用 stockCode。
        if (_spec.FixedParams?.ContainsKey("metricsList") == true)
        {
            p["stockCodes"] = new[] { code };
            p["date"] = DateTime.UtcNow.AddMonths(-3).ToString("yyyy-MM-dd");
        }
        else
        {
            p["stockCode"] = code;
        }
        p["pageIndex"] = 0;
        return p;
    }

    private PreparedRow? BuildRow(JsonElement e, string code, DateTime syncedAt)
    {
        var keyParts = new List<string>();
        foreach (var field in _spec.RowKeyFields.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var value = field.Equals("stockCode", StringComparison.OrdinalIgnoreCase) ? code : ReadString(e, field);
            keyParts.Add(value ?? "-");
        }
        var rowKey = string.Join("|", keyParts);
        if (string.IsNullOrWhiteSpace(rowKey) || rowKey == "-") return null;

        string? dataDate = null;
        if (_spec.DateField is not null)
        {
            var raw = ReadString(e, _spec.DateField);
            if (!string.IsNullOrWhiteSpace(raw) && raw.Length >= 10)
                dataDate = raw[..10];
        }

        // 按文档声明字段展开为真实列值（json_extract 等价的读取，用 JsonElement 直接取）。
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (var field in LixingerCompanyTableSchema.RealColumns(_spec))
        {
            var column = LixingerCompanyTableSchema.PhysicalColumn(field.Name);
            values[column] = ReadValue(e, field.Name);
        }
        // stockCode 是固定列，用行内代码或传入代码填充。
        values[LixingerCompanyTableSchema.StockCodeColumn] = code;

        return new PreparedRow(
            rowKey,
            code,
            dataDate,
            values,
            JsonSerializer.Serialize(e),
            syncedAt);
    }

    private static string? ReadString(JsonElement e, string name)
        => e.TryGetProperty(name, out var v)
            ? v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString()
            : null;

    /// <summary>把 JSON 值转成适合 SQL Server 参数的对象：空/null → DBNull，其余按字符串。</summary>
    private static object? ReadValue(JsonElement e, string name)
    {
        if (!e.TryGetProperty(name, out var v) || v.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            return DBNull.Value;
        return v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString();
    }

    private async Task<int> FlushAsync(AppDbContext db, IReadOnlyList<PreparedRow> rows, CancellationToken ct)
    {
        // 用原生 SQL 批量 upsert 到该接口独立表，避免加载整表到内存。
        var connection = (SqlConnection)db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open) await connection.OpenAsync(ct);
        var q = LixingerCompanyTableSchema.Quote;
        var table = q(LixingerCompanyTableSchema.TableName(_spec));

        var columns = new List<string>
        {
            LixingerCompanyTableSchema.RowKeyColumn,
            LixingerCompanyTableSchema.StockCodeColumn,
            LixingerCompanyTableSchema.DataDateColumn
        };
        foreach (var field in LixingerCompanyTableSchema.RealColumns(_spec))
            columns.Add(field.Name);
        columns.Add(LixingerCompanyTableSchema.PayloadColumn);
        columns.Add(LixingerCompanyTableSchema.SyncedColumn);

        var columnList = string.Join(", ", columns.Select(q));
        var placeholders = string.Join(", ", columns.Select(c => "@" + c));
        var sourceCols = string.Join(", ", columns.Select(c => "S." + q(c)));
        var updateSet = string.Join(",\n    ", columns
            .Where(c => !string.Equals(c, LixingerCompanyTableSchema.RowKeyColumn, StringComparison.OrdinalIgnoreCase))
            .Select(c => $"T.{q(c)}=S.{q(c)}"));

        var sql = $@"
MERGE INTO {table} AS T
USING (VALUES ({placeholders})) AS S ({columnList})
ON T.{q(LixingerCompanyTableSchema.RowKeyColumn)} = S.{q(LixingerCompanyTableSchema.RowKeyColumn)}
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
                cmd.Parameters.AddWithValue("@StockCode", (object?)row.StockCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DataDate", (object?)row.DataDate ?? DBNull.Value);
                foreach (var field in LixingerCompanyTableSchema.RealColumns(_spec))
                    cmd.Parameters.AddWithValue("@" + field.Name,
                        row.Values.TryGetValue(field.Name, out var v) ? v ?? DBNull.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@PayloadJson", row.PayloadJson);
                cmd.Parameters.AddWithValue("@SyncedAtUtc", row.SyncedAtUtc.ToString("O"));
                await cmd.ExecuteNonQueryAsync(ct);
                written++;
            }
            await tx.CommitAsync(ct);
        }
        return written;
    }

    private async Task<int> ResolveStockLimitAsync(SyncRunContext ctx, CancellationToken ct)
    {
        var values = await ctx.Variables.GetValuesAsync(new[] { StockLimitVariable }, ct);
        return int.TryParse(values.TryGetValue(StockLimitVariable, out var raw) ? raw : null, out var n) && n > 0
            ? Math.Min(n, 5000)
            : DefaultStockLimit;
    }

    private sealed record PreparedRow(
        string RowKey,
        string StockCode,
        string? DataDate,
        IReadOnlyDictionary<string, object?> Values,
        string PayloadJson,
        DateTime SyncedAtUtc);
}
