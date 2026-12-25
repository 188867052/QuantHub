using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace QuantHub.Api.Services.Sync;

/// <summary>
/// 数据监控页的数据集行数来自 SQL Server 系统视图 sys.partitions（索引 0/1 的行数估算），
/// 而不是对每张业务表执行 COUNT(*)。统计在启动时初始化，并在对应同步任务成功后刷新。
/// 覆盖 14 个基础数据集 + 全部 Tushare 积分接口独立表。
/// </summary>
public sealed class TableStatsService
{
    /// <summary>数据监控页展示的数据集：同步任务标识 -> 物理表名。</summary>
    public static readonly IReadOnlyDictionary<string, string> DatasetTableByJobKey = BuildTableMap();

    /// <summary>数据监控页需要统计的全部业务表。</summary>
    public static readonly string[] DatasetTables = DatasetTableByJobKey.Values.Distinct().ToArray();

    /// <summary>每张数据集表用于计算「最新数据日期」的列；基础表各异，Tushare 接口表统一为 DataDate。</summary>
    private static readonly IReadOnlyDictionary<string, string?> DatasetDateColumnByJobKey = BuildDateColumnMap();

    private static Dictionary<string, string?> BuildDateColumnMap()
    {
        var map = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["tushare.stock_basic"] = "ListDate",
            ["tushare.stk_premarket"] = "TradeDate",
            ["tushare.trade_cal"] = "CalDate",
            ["tushare.stock_st"] = "TradeDate",
            ["tushare.st"] = "PubDate",
            ["tushare.stock_hsgt"] = "TradeDate",
            ["tushare.namechange"] = "StartDate",
            ["tushare.stock_company"] = null,
            ["tushare.stk_managers"] = "AnnDate",
            ["tushare.stk_rewards"] = "EndDate",
            ["tushare.bse_mapping"] = "ListDate",
            ["tushare.new_share"] = "IpoDate",
            ["tushare.bak_basic"] = "TradeDate",
            ["tushare.daily"] = "TradeDate"
        };
        foreach (var spec in TushareApiCatalog.All.Where(s => !s.AlreadyExists))
            map["tushare.api_" + spec.Key] = TushareApiTableSchema.DataDateColumn;
        return map;
    }

    private static Dictionary<string, string> BuildTableMap()
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["tushare.stock_basic"] = "StockBasics",
            ["tushare.stk_premarket"] = "StockPremarkets",
            ["tushare.trade_cal"] = "TradeCals",
            ["tushare.stock_st"] = "StockSts",
            ["tushare.st"] = "StRiskStocks",
            ["tushare.stock_hsgt"] = "HsgtStocks",
            ["tushare.namechange"] = "NameChanges",
            ["tushare.stock_company"] = "StockCompanies",
            ["tushare.stk_managers"] = "StockManagers",
            ["tushare.stk_rewards"] = "StockRewards",
            ["tushare.bse_mapping"] = "BseMappings",
            ["tushare.new_share"] = "NewShares",
            ["tushare.bak_basic"] = "BakBasics",
            ["tushare.daily"] = "DailyQuotes"
        };

        // Tushare 积分接口独立表：jobKey = tushare.api_{key}，表名 = key。
        foreach (var spec in TushareApiCatalog.All.Where(s => !s.AlreadyExists))
            map.TryAdd("tushare.api_" + spec.Key, TushareApiTableSchema.TableName(spec));

        return map;
    }

    // sys.partitions 的行数可能落后于频繁增删，日志/记录表用精确 COUNT(*)。
    private static readonly HashSet<string> VolatileTables = new(StringComparer.OrdinalIgnoreCase)
    {
        "ApiLogs", "TushareApiCalls", "__MigrationLogs"
    };

    private readonly string _connectionString;
    private readonly SemaphoreSlim _analyzeLock = new(1, 1);
    private readonly ILogger<TableStatsService> _logger;
    private readonly IMemoryCache _cache;

    public TableStatsService(
        IConfiguration configuration, ILogger<TableStatsService> logger, IMemoryCache cache)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? "Server=localhost;Database=quant-hub;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Encrypt=False;Connect Timeout=30";
        _logger = logger;
        _cache = cache;
    }

    /// <summary>
    /// 一次性读取单张表的行数、列数、最新日期与写入时间，全程复用一个连接。
    /// </summary>
    public async Task<TableStatsSnapshot> GetTableStatsAsync(
        string table, string? dateColumn, CancellationToken ct = default)
    {
        if (!IsSafeTableName(table))
            return new TableStatsSnapshot(0, 0, new TableFreshness(null, null, null));

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        if (!await TableExistsAsync(connection, table, ct))
            return new TableStatsSnapshot(0, 0, new TableFreshness(null, null, null));

        var counts = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        await ReadStatsAsync(connection, new[] { table }, counts, ct);
        var rowCount = counts.TryGetValue(table, out var rc) ? rc : await CountAsync(connection, table, ct);
        if (VolatileTables.Contains(table))
            await ReadExactRowCountsAsync(connection, new[] { table }, counts, ct);
        if (counts.TryGetValue(table, out var exact)) rowCount = exact;

        var columnCount = await ReadColumnCountAsync(connection, table, ct);
        var freshness = await ReadFreshnessAsync(connection, table, dateColumn, ct);
        return new TableStatsSnapshot(rowCount, columnCount, freshness);
    }

    /// <summary>取单张表的行数；优先读 sys.partitions，高频写入表用精确 COUNT(*)。</summary>
    public async Task<long> GetRowCountAsync(string tableName, CancellationToken ct = default)
    {
        var counts = await GetRowCountsAsync(new[] { tableName }, ct);
        return counts.TryGetValue(tableName, out var count) ? count : 0;
    }

    /// <summary>批量取表行数：一次查询 sys.partitions，避免逐表 COUNT(*)。</summary>
    public async Task<IReadOnlyDictionary<string, long>> GetRowCountsAsync(
        IEnumerable<string> tableNames, CancellationToken ct = default)
    {
        var names = tableNames.Where(IsSafeTableName).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var result = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        if (names.Length == 0) return result;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await ReadStatsAsync(connection, names, result, ct);

        var volatileTables = names.Where(VolatileTables.Contains).ToArray();
        if (volatileTables.Length > 0)
            await ReadExactRowCountsAsync(connection, volatileTables, result, ct);

        foreach (var name in names)
        {
            if (result.ContainsKey(name)) continue;
            result[name] = await TableExistsAsync(connection, name, ct)
                ? await CountAsync(connection, name, ct)
                : 0L;
        }

        return result;
    }

    /// <summary>一次批量取指定表的精确行数（UNION ALL COUNT(*)），消除行数估算误差。</summary>
    private static async Task ReadExactRowCountsAsync(
        SqlConnection connection,
        string[] names,
        Dictionary<string, long> result,
        CancellationToken ct)
    {
        const int batchSize = 100;
        foreach (var batch in names.Chunk(batchSize))
        {
            var selects = batch.Select(t => $"SELECT {SqlLiteral(t)} AS n, COUNT(*) AS c FROM {Quote(t)}");
            await using var command = connection.CreateCommand();
            command.CommandText = string.Join(" UNION ALL ", selects);
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                result[reader.GetString(0)] = Convert.ToInt64(reader.GetValue(1));
        }
    }

    /// <summary>启动时为数据监控页涉及的表建立统计（SQL Server 自动维护统计，无需 ANALYZE）。</summary>
    public Task EnsureDatasetStatsAsync(CancellationToken ct = default) => Task.CompletedTask;

    /// <summary>任务种子之后把物化快照写入 SyncJobs，确保新种子的任务行也已存在。</summary>
    public Task RefreshAllMonitorSnapshotsAsync(CancellationToken ct = default)
        => RefreshMonitorSnapshotAsync(DatasetTableByJobKey.Keys, ct);

    /// <summary>某个同步任务成功后刷新对应表的统计与物化快照。</summary>
    public async Task RefreshForJobAsync(string jobKey, CancellationToken ct = default)
    {
        if (!DatasetTableByJobKey.TryGetValue(jobKey, out _)) return;
        await RefreshMonitorSnapshotAsync(new[] { jobKey }, ct);
    }

    /// <summary>
    /// 计算指定任务对应表的行数/列数/最新日期/最近同步时间，一次性 UPDATE 回 SyncJobs。
    /// 列表页直接读这些字段，不再逐表查询。失败只记日志，不影响同步任务或启动。
    /// </summary>
    private async Task RefreshMonitorSnapshotAsync(
        IEnumerable<string> jobKeys, CancellationToken ct = default)
    {
        var jobs = jobKeys
            .Where(k => DatasetTableByJobKey.ContainsKey(k))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (jobs.Length == 0) return;

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(ct);

            var rowCounts = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            await ReadStatsAsync(connection,
                jobs.Select(k => DatasetTableByJobKey[k]).ToArray(), rowCounts, ct);

            await using var update = connection.CreateCommand();
            update.CommandText = """
                UPDATE [SyncJobs]
                SET [RowCount] = @rows, [ColumnCount] = @cols, [LatestDate] = @date,
                    [EarliestDate] = @earliest, [DataSyncedAtUtc] = @synced
                WHERE [JobKey] = @key;
                """;
            var rowsParam = update.Parameters.Add("@rows", SqlDbType.BigInt);
            var colsParam = update.Parameters.Add("@cols", SqlDbType.Int);
            var dateParam = update.Parameters.Add("@date", SqlDbType.NVarChar, 64);
            var earliestParam = update.Parameters.Add("@earliest", SqlDbType.NVarChar, 64);
            var syncedParam = update.Parameters.Add("@synced", SqlDbType.NVarChar, 64);
            var keyParam = update.Parameters.Add("@key", SqlDbType.NVarChar, 256);

            foreach (var jobKey in jobs)
            {
                ct.ThrowIfCancellationRequested();
                var table = DatasetTableByJobKey[jobKey];
                if (!await TableExistsAsync(connection, table, ct)) continue;

                DatasetDateColumnByJobKey.TryGetValue(jobKey, out var dateColumn);
                var freshness = await ReadFreshnessAsync(connection, table, dateColumn, ct);
                var columnCount = await ReadColumnCountAsync(connection, table, ct);
                var rowCount = rowCounts.TryGetValue(table, out var rc)
                    ? rc : await CountAsync(connection, table, ct);
                if (VolatileTables.Contains(table))
                    rowCount = await CountAsync(connection, table, ct);

                rowsParam.Value = rowCount;
                colsParam.Value = columnCount;
                dateParam.Value = (object?)freshness.LatestDate ?? DBNull.Value;
                earliestParam.Value = (object?)freshness.EarliestDate ?? DBNull.Value;
                syncedParam.Value = freshness.SyncedAtUtc.HasValue
                    ? freshness.SyncedAtUtc.Value.ToString("o", CultureInfo.InvariantCulture)
                    : DBNull.Value;
                keyParam.Value = jobKey;
                await update.ExecuteNonQueryAsync(ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "刷新数据监控物化快照失败");
        }
    }

    /// <summary>
    /// 批量取数据表的最新数据日期与最近写入时间（通用表读 DataDate / SyncedAtUtc）。
    /// 只查当前页可见的表，避免为数百张表逐一查询。
    /// </summary>
    public async Task<IReadOnlyDictionary<string, TableFreshness>> GetFreshnessAsync(
        IEnumerable<string> tableNames, CancellationToken ct = default)
        => await GetFreshnessAsync(tableNames.Select(t => (Table: t, DateColumn: (string?)null)), ct);

    /// <summary>按每张表各自的日期列读取最新数据日期与最近写入时间。</summary>
    public async Task<IReadOnlyDictionary<string, TableFreshness>> GetFreshnessAsync(
        IEnumerable<(string Table, string? DateColumn)> targets, CancellationToken ct = default)
    {
        var items = targets
            .Where(t => IsSafeTableName(t.Table))
            .GroupBy(t => t.Table, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToArray();
        var result = new Dictionary<string, TableFreshness>(StringComparer.OrdinalIgnoreCase);
        if (items.Length == 0) return result;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        foreach (var item in items)
        {
            result[item.Table] = await TableExistsAsync(connection, item.Table, ct)
                ? await ReadFreshnessAsync(connection, item.Table, item.DateColumn, ct)
                : new TableFreshness(null, null, null);
        }
        return result;
    }

    /// <summary>
    /// 缓存键前缀 + 当前 schema 版本。列数只在 DDL 时变化，
    /// 用 sys.tables 的最大 modify_date 作失效键。
    /// </summary>
    private const string ColumnCountsCacheKeyPrefix = "table.column-counts.";

    /// <summary>批量取表的列数（sys.columns），结果按 schema 版本缓存。</summary>
    public async Task<IReadOnlyDictionary<string, int>> GetColumnCountsAsync(
        IEnumerable<string> tableNames, CancellationToken ct = default)
    {
        var names = tableNames.Where(IsSafeTableName).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (names.Length == 0) return result;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        var schemaVersion = await ReadSchemaVersionAsync(connection, ct);
        var cacheKey = ColumnCountsCacheKeyPrefix + schemaVersion.ToString(CultureInfo.InvariantCulture);
        if (!_cache.TryGetValue(cacheKey, out Dictionary<string, int>? all) || all is null)
        {
            all = await ReadAllColumnCountsAsync(connection, ct);
            _cache.Set(cacheKey, all, new MemoryCacheEntryOptions
            {
                Size = 1,
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
            });
        }

        foreach (var name in names)
            if (all.TryGetValue(name, out var count)) result[name] = count;
        return result;
    }

    /// <summary>读取当前 schema 版本，供调用方构造缓存键（DDL 变化时自动失效）。</summary>
    public async Task<int> GetSchemaVersionAsync(CancellationToken ct = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        return await ReadSchemaVersionAsync(connection, ct);
    }

    private static async Task<int> ReadSchemaVersionAsync(SqlConnection connection, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        // DDL 会更新对应表的 modify_date；以全库最大值 + column 总数作为失效信号。
        // 毫秒差自 2000 年起已超过 int 上限，取模回绕到 int 范围作为缓存签名。
        command.CommandText = """
            SELECT CAST(ISNULL(MAX(DATEDIFF_BIG(MILLISECOND, CAST('2000-01-01' AS datetime2), t.[modify_date])), 0) % 1999999997 AS int)
                   + (SELECT COUNT(*) FROM sys.columns c JOIN sys.tables t2 ON t2.[object_id] = c.[object_id])
            FROM sys.tables t
            """;
        var raw = await command.ExecuteScalarAsync(ct);
        return Convert.ToInt32(raw ?? 0L);
    }

    /// <summary>一次批量读取所有表的列数，单次往返。</summary>
    private static async Task<Dictionary<string, int>> ReadAllColumnCountsAsync(
        SqlConnection connection, CancellationToken ct)
    {
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT t.[name], COUNT(c.[column_id])
            FROM sys.tables t
            JOIN sys.columns c ON c.[object_id] = t.[object_id]
            WHERE t.[is_ms_shipped] = 0
            GROUP BY t.[name]
            """;
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            result[reader.GetString(0)] = Convert.ToInt32(reader.GetValue(1));
        return result;
    }

    private static async Task<int> ReadColumnCountAsync(
        SqlConnection connection, string table, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM sys.columns
            WHERE [object_id] = OBJECT_ID(@tbl, N'U')
            """;
        command.Parameters.AddWithValue("@tbl", $"[dbo].[{table}]");
        return Convert.ToInt32(await command.ExecuteScalarAsync(ct) ?? 0);
    }

    private static async Task<bool> TableExistsAsync(
        SqlConnection connection, string table, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT CASE WHEN OBJECT_ID(@tbl, N'U') IS NULL THEN 0 ELSE 1 END";
        command.Parameters.AddWithValue("@tbl", $"[dbo].[{table}]");
        return Convert.ToInt32(await command.ExecuteScalarAsync(ct) ?? 0) == 1;
    }

    /// <summary>按固定列分组取 Top N（orderByKey=true 时按键值倒序，适合日期序列）。</summary>
    public async Task<IReadOnlyList<TableValueCount>> GetGroupCountsAsync(
        string table,
        string column,
        int take,
        bool orderByKey,
        CancellationToken ct = default)
    {
        if (!IsSafeTableName(table) || !IsSafeTableName(column)) return Array.Empty<TableValueCount>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        if (!await TableExistsAsync(connection, table, ct)) return Array.Empty<TableValueCount>();

        await using var command = connection.CreateCommand();
        var order = orderByKey ? "k DESC" : "c DESC";
        var top = Math.Clamp(take, 1, 100);
        command.CommandText =
            $"SELECT TOP (@take) [{column}] AS k, COUNT(*) AS c FROM {Quote(table)} " +
            $"WHERE [{column}] IS NOT NULL AND CAST([{column}] AS nvarchar(4000)) <> '' " +
            $"GROUP BY [{column}] ORDER BY {order}";
        command.Parameters.AddWithValue("@take", top);

        var rows = new List<TableValueCount>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add(new TableValueCount(
                FormatDateLike(reader.GetValue(0)) ?? string.Empty,
                Convert.ToInt32(reader.GetValue(1), CultureInfo.InvariantCulture)));
        }
        return rows;
    }

    private static async Task<TableFreshness> ReadFreshnessAsync(
        SqlConnection connection, string table, string? dateColumn, CancellationToken ct)
    {
        var hasDate = !string.IsNullOrWhiteSpace(dateColumn) && IsSafeTableName(dateColumn);
        await using var command = connection.CreateCommand();
        var dateExpr = hasDate ? $"MAX([{dateColumn}]), MIN([{dateColumn}])" : "NULL, NULL";
        command.CommandText = $"SELECT {dateExpr}, MAX([{TushareApiTableSchema.SyncedColumn}]) FROM {Quote(table)}";
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return new TableFreshness(null, null, null);

        var latestDate = reader.IsDBNull(0) ? null : FormatDateLike(reader.GetValue(0));
        var earliestDate = reader.IsDBNull(1) ? null : FormatDateLike(reader.GetValue(1));
        DateTime? synced = null;
        if (!reader.IsDBNull(2))
        {
            if (reader.GetValue(2) is DateTime dt)
                synced = dt;
            else if (DateTime.TryParse(Convert.ToString(reader.GetValue(2), CultureInfo.InvariantCulture),
                         CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed))
                synced = parsed;
        }
        return new TableFreshness(latestDate, earliestDate, synced);
    }

    private static string? FormatDateLike(object? value)
    {
        if (value is null || value is DBNull) return null;
        if (value is DateTime dt)
            return dt.ToString(dt.TimeOfDay == TimeSpan.Zero ? "yyyy-MM-dd" : "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);
        if (value is DateOnly d)
            return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return Convert.ToString(value, CultureInfo.InvariantCulture);
    }

    private static async Task ReadStatsAsync(
        SqlConnection connection,
        string[] names,
        Dictionary<string, long> result,
        CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        var union = string.Join(" UNION ALL ", names.Select((_, i) =>
            $"SELECT @p{i} AS [name], ISNULL(SUM(p.[rows]), 0) AS [rows] " +
            "FROM sys.partitions p WHERE p.[object_id] = OBJECT_ID(@p" + i + ", N'U') AND p.[index_id] IN (0, 1)"));
        command.CommandText = union;
        for (var i = 0; i < names.Length; i++)
            command.Parameters.AddWithValue($"@p{i}", $"[dbo].[{names[i]}]");

        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var table = reader.GetString(0).Trim('[', ']');
            if (!result.ContainsKey(table))
                result[table] = Convert.ToInt64(reader.GetValue(1));
        }
    }

    private static async Task<long> CountAsync(SqlConnection connection, string table, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM {Quote(table)}";
        return Convert.ToInt64(await command.ExecuteScalarAsync(ct) ?? 0L);
    }

    private static bool IsSafeTableName(string? name)
        => !string.IsNullOrWhiteSpace(name) && name.All(ch => char.IsLetterOrDigit(ch) || ch == '_');

    private static string Quote(string name) => $"[{name.Replace("]", "]]")}]";

    private static string SqlLiteral(string value) => "'" + value.Replace("'", "''") + "'";
}

/// <summary>数据表的最新数据日期与最近写入时间。</summary>
public sealed record TableFreshness(string? LatestDate, string? EarliestDate, DateTime? SyncedAtUtc);

/// <summary>单张表的一次性统计快照：行数、列数、最新日期与写入时间。</summary>
public sealed record TableStatsSnapshot(long RowCount, int ColumnCount, TableFreshness Freshness);

/// <summary>按固定列分组的统计结果。</summary>
public sealed record TableValueCount(string Key, int Count);
