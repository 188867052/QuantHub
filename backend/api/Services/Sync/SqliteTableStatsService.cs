using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Caching.Memory;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// 数据监控页的数据集行数来自 SQLite 系统表 sqlite_stat1（由 ANALYZE 写入），
/// 而不是对每张业务表执行 COUNT(*)。统计在启动时初始化，并在对应同步任务成功后刷新。
/// 当前 .NET 内置 SQLite 未编译 dbstat 虚拟表，sqlite_stat1 是唯一可用的系统表行数来源。
/// 覆盖 14 个基础数据集 + 全部 Tushare 积分接口独立表。
/// </summary>
public sealed class SqliteTableStatsService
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

    // sqlite_stat1 只在 ANALYZE 时刷新，日志/记录表频繁增删，快照会过期
    // （线上曾出现 ApiLogs 快照 652 行、实际 315 行）。这几张表用精确 COUNT(*)，
    // 其余表保留 stat1 估算，避免对大表做全表扫描。新增高频写入表时请加入此集合。
    private static readonly HashSet<string> VolatileTables = new(StringComparer.OrdinalIgnoreCase)
    {
        "ApiLogs", "TushareApiCalls", "__MigrationLogs"
    };

    private readonly string _connectionString;
    private readonly SemaphoreSlim _analyzeLock = new(1, 1);
    private readonly ILogger<SqliteTableStatsService> _logger;
    private readonly IMemoryCache _cache;

    public SqliteTableStatsService(
        IConfiguration configuration, ILogger<SqliteTableStatsService> logger, IMemoryCache cache)
    {
        _connectionString = configuration.GetConnectionString("Default") ?? "Data Source=qdcdata.db";
        _logger = logger;
        _cache = cache;
    }

    /// <summary>
    /// 一次性读取单张表的行数、列数、最新日期与写入时间，全程复用一个连接。
    /// 数据监控详情页原来分别调用 GetRowCount/GetFreshness/GetColumnCounts，
    /// 每次都 OpenAsync 一个新连接；这里合并为一次往返，降低 SQLite 连接开销。
    /// </summary>
    public async Task<TableStatsSnapshot> GetTableStatsAsync(
        string table, string? dateColumn, CancellationToken ct = default)
    {
        if (!IsSafeTableName(table))
            return new TableStatsSnapshot(0, 0, new TableFreshness(null, null, null));

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(ct);
        if (!await TableExistsAsync(connection, table, ct))
            return new TableStatsSnapshot(0, 0, new TableFreshness(null, null, null));

        var counts = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        await ReadStatsAsync(connection, new[] { table }, counts, ct);
        if (!counts.ContainsKey(table))
        {
            await EnsureAnalyzedAsync(connection, new[] { table }, ct);
            counts.Clear();
            await ReadStatsAsync(connection, new[] { table }, counts, ct);
        }
        var rowCount = counts.TryGetValue(table, out var rc) ? rc : await CountAsync(connection, table, ct);

        var columnCount = await ReadColumnCountAsync(connection, table, ct);
        var freshness = await ReadFreshnessAsync(connection, table, dateColumn, ct);
        return new TableStatsSnapshot(rowCount, columnCount, freshness);
    }

    /// <summary>取单张表的行数；优先读 sqlite_stat1，缺失时补做 ANALYZE，再退化为 COUNT(*)。</summary>
    public async Task<long> GetRowCountAsync(string tableName, CancellationToken ct = default)
    {
        var counts = await GetRowCountsAsync(new[] { tableName }, ct);
        return counts.TryGetValue(tableName, out var count) ? count : 0;
    }

    /// <summary>批量取表行数：一次查询 sqlite_stat1，避免逐表 COUNT(*)。</summary>
    public async Task<IReadOnlyDictionary<string, long>> GetRowCountsAsync(
        IEnumerable<string> tableNames, CancellationToken ct = default)
    {
        var names = tableNames.Where(IsSafeTableName).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var result = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        if (names.Length == 0) return result;

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(ct);

        await ReadStatsAsync(connection, names, result, ct);

        // 统计缺失（首次运行 / 手动删过 sqlite_stat1）时补做一次 ANALYZE。
        if (names.Any(name => !result.ContainsKey(name)))
        {
            await EnsureAnalyzedAsync(connection, names, ct);
            result.Clear();
            await ReadStatsAsync(connection, names, result, ct);
        }

        // 日志/记录表频繁增删，sqlite_stat1 快照会过期（线上 ApiLogs 快照 652 行、实际 315 行）。
        // 这些表用 COUNT(*) 校正，保证列表与详情页一致；其余表保留 stat1，避免大表全表扫描。
        var volatileTables = names.Where(VolatileTables.Contains).ToArray();
        if (volatileTables.Length > 0)
            await ReadExactRowCountsAsync(connection, volatileTables, result, ct);

        // 极端情况下仍拿不到统计，则退化为精确 COUNT(*)，保证页面数字可用。
        foreach (var name in names)
        {
            if (result.ContainsKey(name)) continue;
            result[name] = await CountAsync(connection, name, ct);
        }

        return result;
    }

    /// <summary>一次批量取指定表的精确行数（UNION ALL COUNT(*)），消除 sqlite_stat1 快照过期误差。</summary>
    private static async Task ReadExactRowCountsAsync(
        SqliteConnection connection,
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

    /// <summary>启动时为数据监控页涉及的表建立统计（在任务种子之前执行）。</summary>
    public Task EnsureDatasetStatsAsync(CancellationToken ct = default)
        => EnsureAnalyzedAsync(DatasetTables, ct);

    /// <summary>任务种子之后把物化快照写入 SyncJobs，确保新种子的任务行也已存在。</summary>
    public Task RefreshAllMonitorSnapshotsAsync(CancellationToken ct = default)
        => RefreshMonitorSnapshotAsync(DatasetTableByJobKey.Keys, ct);

    /// <summary>某个同步任务成功后刷新对应表的统计与物化快照。</summary>
    public async Task RefreshForJobAsync(string jobKey, CancellationToken ct = default)
    {
        if (!DatasetTableByJobKey.TryGetValue(jobKey, out var table)) return;
        await EnsureAnalyzedAsync(new[] { table }, ct);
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
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync(ct);

            var rowCounts = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            await ReadStatsAsync(connection,
                jobs.Select(k => DatasetTableByJobKey[k]).ToArray(), rowCounts, ct);

            await using var update = connection.CreateCommand();
            update.CommandText = """
                UPDATE [SyncJobs]
                SET [RowCount] = $rows, [ColumnCount] = $cols, [LatestDate] = $date,
                    [EarliestDate] = $earliest, [DataSyncedAtUtc] = $synced
                WHERE [JobKey] = $key;
                """;
            var rowsParam = update.Parameters.Add("$rows", SqliteType.Integer);
            var colsParam = update.Parameters.Add("$cols", SqliteType.Integer);
            var dateParam = update.Parameters.Add("$date", SqliteType.Text);
            var earliestParam = update.Parameters.Add("$earliest", SqliteType.Text);
            var syncedParam = update.Parameters.Add("$synced", SqliteType.Text);
            var keyParam = update.Parameters.Add("$key", SqliteType.Text);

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

        await using var connection = new SqliteConnection(_connectionString);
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
    /// 缓存键前缀 + 当前 schema 版本。列数只在 DDL（建表/加列/删列）时变化，
    /// 用 PRAGMA schema_version 作失效键：命中时只需一次标量查询（约 0.01ms），
    /// 避免每次对 300+ 张表逐表 pragma_table_info（实测约 11ms，是 database/tables 的主要耗时）。
    /// </summary>
    private const string ColumnCountsCacheKeyPrefix = "table.column-counts.";

    /// <summary>
    /// 批量取表的列数（PRAGMA table_info），结果按 schema 版本缓存。
    /// 缓存的是全库表，与调用方传入的表子集无关，因此任意请求都能命中；DDL 后版本变化自动失效。
    /// </summary>
    public async Task<IReadOnlyDictionary<string, int>> GetColumnCountsAsync(
        IEnumerable<string> tableNames, CancellationToken ct = default)
    {
        var names = tableNames.Where(IsSafeTableName).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (names.Length == 0) return result;

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(ct);

        var schemaVersion = await ReadSchemaVersionAsync(connection, ct);
        var cacheKey = ColumnCountsCacheKeyPrefix + schemaVersion.ToString(CultureInfo.InvariantCulture);
        if (!_cache.TryGetValue(cacheKey, out Dictionary<string, int>? all) || all is null)
        {
            all = await ReadAllColumnCountsAsync(connection, ct);
            _cache.Set(cacheKey, all, new MemoryCacheEntryOptions
            {
                // 列数只在 DDL 时变化，缓存 1 小时足够；带 Size 以符合缓存 SizeLimit=10000。
                Size = 1,
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
            });
        }

        foreach (var name in names)
            if (all.TryGetValue(name, out var count)) result[name] = count;
        return result;
    }

    /// <summary>
    /// 读取当前 schema 版本，供调用方构造缓存键（DDL 变化时自动失效）。
    /// 与列数缓存共用同一个版本信号，避免重复查询。
    /// </summary>
    public async Task<int> GetSchemaVersionAsync(CancellationToken ct = default)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(ct);
        return await ReadSchemaVersionAsync(connection, ct);
    }

    private static async Task<int> ReadSchemaVersionAsync(SqliteConnection connection, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA schema_version";
        return Convert.ToInt32(await command.ExecuteScalarAsync(ct) ?? 0);
    }

    /// <summary>
    /// 一次批量读取所有表的列数。表名拼接与 pragma_table_info 统计都下推到 SQLite 内部：
    /// GROUP_CONCAT 用 quote() 生成安全的字符串字面量并拼出 UNION ALL，
    /// C# 侧不再先把 300+ 表名读进内存再 foreach 拼接，整个统计只有一次往返。
    /// </summary>
    private static async Task<Dictionary<string, int>> ReadAllColumnCountsAsync(
        SqliteConnection connection, CancellationToken ct)
    {
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        await using var namesCommand = connection.CreateCommand();
        namesCommand.CommandText = """
            SELECT GROUP_CONCAT(
                'SELECT ' || quote(name) || ' AS n, COUNT(*) AS c FROM pragma_table_info(' || quote(name) || ')',
                ' UNION ALL ') AS sql
            FROM sqlite_master
            WHERE type = 'table' AND name NOT LIKE 'sqlite_%'
            """;
        var sql = Convert.ToString(await namesCommand.ExecuteScalarAsync(ct));
        if (string.IsNullOrEmpty(sql)) return result;

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            result[reader.GetString(0)] = Convert.ToInt32(reader.GetValue(1));
        return result;
    }

    private static async Task<int> ReadColumnCountAsync(
        SqliteConnection connection, string table, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info({Quote(table)})";
        var count = 0;
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) count++;
        return count;
    }

    private static async Task<bool> TableExistsAsync(
        SqliteConnection connection, string table, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = $tbl";
        command.Parameters.AddWithValue("$tbl", table);
        return await command.ExecuteScalarAsync(ct) is not null;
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

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(ct);
        if (!await TableExistsAsync(connection, table, ct)) return Array.Empty<TableValueCount>();

        await using var command = connection.CreateCommand();
        var order = orderByKey ? "k DESC" : "c DESC";
        command.CommandText =
            $"SELECT [{column}] AS k, COUNT(*) AS c FROM {Quote(table)} " +
            $"WHERE [{column}] IS NOT NULL AND [{column}] <> '' GROUP BY [{column}] ORDER BY {order} LIMIT {Math.Clamp(take, 1, 100)}";

        var rows = new List<TableValueCount>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            rows.Add(new TableValueCount(
                Convert.ToString(reader.GetValue(0), CultureInfo.InvariantCulture) ?? string.Empty,
                Convert.ToInt32(reader.GetValue(1), CultureInfo.InvariantCulture)));
        }
        return rows;
    }

    private static async Task<TableFreshness> ReadFreshnessAsync(
        SqliteConnection connection, string table, string? dateColumn, CancellationToken ct)
    {
        // 日期列逐表不同（基础表用 ListDate/TradeDate 等，通用表用 DataDate）；无日期列时只取写入时间。
        // 一次扫描同时取最早/最新日期，避免为了「最老数据」再遍历一遍全表。
        var hasDate = !string.IsNullOrWhiteSpace(dateColumn) && IsSafeTableName(dateColumn);
        await using var command = connection.CreateCommand();
        var dateExpr = hasDate ? $"MAX([{dateColumn}]), MIN([{dateColumn}])" : "NULL, NULL";
        command.CommandText = $"SELECT {dateExpr}, MAX([{TushareApiTableSchema.SyncedColumn}]) FROM {Quote(table)}";
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return new TableFreshness(null, null, null);

        var latestDate = reader.IsDBNull(0) ? null : Convert.ToString(reader.GetValue(0), CultureInfo.InvariantCulture);
        var earliestDate = reader.IsDBNull(1) ? null : Convert.ToString(reader.GetValue(1), CultureInfo.InvariantCulture);
        DateTime? synced = null;
        if (!reader.IsDBNull(2))
        {
            var raw = Convert.ToString(reader.GetValue(2), CultureInfo.InvariantCulture);
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed))
                synced = parsed;
        }
        return new TableFreshness(latestDate, earliestDate, synced);
    }

    private async Task EnsureAnalyzedAsync(IEnumerable<string> tableNames, CancellationToken ct)
    {
        await _analyzeLock.WaitAsync(ct);
        try
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync(ct);
            await EnsureAnalyzedAsync(connection, tableNames, ct);
        }
        catch (Exception ex)
        {
            // ANALYZE 失败不应影响同步任务或监控页，后续读会退回 COUNT(*)。
            _logger.LogWarning(ex, "刷新 SQLite 表统计失败");
        }
        finally
        {
            _analyzeLock.Release();
        }
    }

    private static async Task EnsureAnalyzedAsync(
        SqliteConnection connection, IEnumerable<string> tableNames, CancellationToken ct)
    {
        foreach (var table in tableNames.Where(IsSafeTableName).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            // 表可能尚未由迁移脚本创建，跳过避免中断其余表的统计。
            await using var exists = connection.CreateCommand();
            exists.CommandText = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = $tbl";
            exists.Parameters.AddWithValue("$tbl", table);
            if (await exists.ExecuteScalarAsync(ct) is null) continue;

            await using var analyze = connection.CreateCommand();
            analyze.CommandText = $"ANALYZE {Quote(table)};";
            await analyze.ExecuteNonQueryAsync(ct);

            // 空表 ANALYZE 不会写入 sqlite_stat1，补一条 0，避免每次请求都退化成 COUNT(*)。
            await using var stat = connection.CreateCommand();
            stat.CommandText = "SELECT 1 FROM sqlite_stat1 WHERE tbl = $tbl LIMIT 1";
            stat.Parameters.AddWithValue("$tbl", table);
            if (await stat.ExecuteScalarAsync(ct) is not null) continue;

            if (await CountAsync(connection, table, ct) != 0) continue;
            await using var insert = connection.CreateCommand();
            insert.CommandText = "INSERT OR REPLACE INTO sqlite_stat1 (tbl, idx, stat) VALUES ($tbl, NULL, '0')";
            insert.Parameters.AddWithValue("$tbl", table);
            await insert.ExecuteNonQueryAsync(ct);
        }
    }

    private static async Task ReadStatsAsync(
        SqliteConnection connection,
        string[] names,
        Dictionary<string, long> result,
        CancellationToken ct)
    {
        await using var exists = connection.CreateCommand();
        exists.CommandText = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'sqlite_stat1'";
        if (await exists.ExecuteScalarAsync(ct) is null) return;

        await using var command = connection.CreateCommand();
        var placeholders = string.Join(", ", names.Select((_, i) => $"$p{i}"));
        // sqlite_stat1 每条索引记录的 stat 首位就是表行数；无索引表会有 idx IS NULL 的表级记录。
        command.CommandText = $"SELECT tbl, stat FROM sqlite_stat1 WHERE tbl IN ({placeholders})";
        for (var i = 0; i < names.Length; i++)
            command.Parameters.AddWithValue($"$p{i}", names[i]);

        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var table = reader.GetString(0);
            if (result.ContainsKey(table)) continue;
            var stat = reader.GetString(1);
            var first = stat.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            if (long.TryParse(first, out var count))
                result[table] = count;
        }
    }

    private static async Task<long> CountAsync(SqliteConnection connection, string table, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM {Quote(table)}";
        return Convert.ToInt64(await command.ExecuteScalarAsync(ct) ?? 0L);
    }

    private static bool IsSafeTableName(string? name)
        => !string.IsNullOrWhiteSpace(name) && name.All(ch => char.IsLetterOrDigit(ch) || ch == '_');

    private static string Quote(string name) => $"\"{name.Replace("\"", "\"\"")}\"";

    private static string SqlLiteral(string value) => "'" + value.Replace("'", "''") + "'";
}

/// <summary>数据表的最新数据日期与最近写入时间。</summary>
public sealed record TableFreshness(string? LatestDate, string? EarliestDate, DateTime? SyncedAtUtc);

/// <summary>单张表的一次性统计快照：行数、列数、最新日期与写入时间。</summary>
public sealed record TableStatsSnapshot(long RowCount, int ColumnCount, TableFreshness Freshness);

/// <summary>按固定列分组的统计结果。</summary>
public sealed record TableValueCount(string Key, int Count);
