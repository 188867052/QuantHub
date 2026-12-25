using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Data.Common;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Models;
using QuantHub.Api.Security;
using QuantHub.Api.Services.Sync;

namespace QuantHub.Api.Controllers;

/// <summary>
/// 数据读取共享基类：封装配额检查、数据读取（通用表 / 独立表）、调用记录。
/// 通用 DataApiController 与每个 Tushare 接口的独立 Controller 都继承此类，
/// 既保证每个接口有独立路由/类，又零重复读取逻辑。
/// </summary>
public abstract class DataApiControllerBase : ControllerBase
{
    private readonly AppDbContext db;
    private readonly ILogger logger;
    private readonly IConfiguration configuration;
    private readonly IAppCache? cache;

    protected DataApiControllerBase(
        AppDbContext db, ILogger logger, IConfiguration configuration, IAppCache? cache = null)
    {
        this.db = db;
        this.logger = logger;
        this.configuration = configuration;
        this.cache = cache;
    }

    private const int MaxLimit = 200;

    /// <summary>数据 API 查询结果缓存 TTL 默认值（秒），配置项 DataApi:CacheTtlSeconds；0 表示关闭缓存。</summary>
    private const int DefaultCacheTtlSeconds = 30;

    /// <summary>匿名调用（未登录）按来源 IP 统计的每日上限默认值，配置项 DataApi:AnonymousDailyLimit。</summary>
    private const int DefaultAnonymousDailyLimit = 20;

    /// <summary>客户 token 的每日上限默认值，配置项 DataApi:ClientDailyLimit（远高于匿名）。</summary>
    private const int DefaultClientDailyLimit = 5000;

    /// <summary>Chinese labels mirror the admin data-monitor page.</summary>
    private static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["stock_basic"] = "股票列表",
        ["stk_premarket"] = "每日股本·盘前",
        ["trade_cal"] = "交易日历",
        ["stock_st"] = "ST 股票列表",
        ["st"] = "ST 风险警示板股票",
        ["stock_hsgt"] = "沪深港通股票列表",
        ["namechange"] = "股票曾用名",
        ["stock_company"] = "上市公司基本信息",
        ["stk_managers"] = "上市公司管理层",
        ["stk_rewards"] = "管理层薪酬和持股",
        ["bse_mapping"] = "北交所新旧代码对照",
        ["new_share"] = "IPO 新股上市",
        ["bak_basic"] = "股票历史列表",
        ["daily"] = "A股日线行情",
        ["lixinger_cn_company"] = "A股公司基础信息",
        ["lixinger_us_index"] = "美股指数基础信息",
        ["lixinger_us_index_candlestick"] = "美股指数K线数据",
        ["lixinger_us_index_constituents"] = "美股指数样本信息",
        ["lixinger_us_index_drawdown"] = "美股指数回撤",
        ["lixinger_us_index_volatility"] = "美股指数波动率",
        ["lixinger_us_index_tracking_fund"] = "美股指数跟踪基金",
        ["lixinger_us_index_fundamental"] = "美股指数基本面数据",
        ["lixinger_us_index_fs"] = "美股指数财务报表",
        ["lixinger_us_index_hot"] = "美股指数热度数据"
    };

    /// <summary>Date column used by start_date / end_date range filters (PascalCase table columns).</summary>
    private static readonly Dictionary<string, string> DateColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        ["stock_basic"] = "ListDate",
        ["stk_premarket"] = "TradeDate",
        ["trade_cal"] = "CalDate",
        ["stock_st"] = "TradeDate",
        ["st"] = "PubDate",
        ["stock_hsgt"] = "TradeDate",
        ["namechange"] = "StartDate",
        ["stk_managers"] = "AnnDate",
        ["stk_rewards"] = "EndDate",
        ["bse_mapping"] = "ListDate",
        ["new_share"] = "IpoDate",
        ["bak_basic"] = "TradeDate",
        ["daily"] = "TradeDate"
    };

    /// <summary>共享读取入口：配额检查 + 数据读取 + 调用记录。独立 Controller 复用此方法。</summary>
    protected async Task<ActionResult<DataApiResult>> ExecuteAsync(
        string key,
        string? limit,
        HttpContext http,
        CancellationToken cancellationToken = default)
    {
        // 探测请求（服务端可验证：内部 token / 本机来源 / 管理员会话）：跳过配额检查与调用记录，
        // 避免测试流量污染统计、消耗客户额度并产生每次请求的数据库写事务。
        if (ProbeRequest.IsProbe(http))
            return await GetRecordsCoreAsync(key, limit, http, cancellationToken);

        var callerEmail = http.User.FindFirstValue(ClaimTypes.Email)?.Trim().ToLowerInvariant();
        var clientIp = ClientIp.Of(http);

        // 客户 token 优先于登录会话：有效 token 走更高的专属配额，并累积到 token 的调用统计。
        // 带了 token 形态的凭据但无效（过期/停用/错误的 token）时明确拒绝，不悄悄退化为匿名。
        var presentedToken = ClientTokenService.Extract(http);
        ClientToken? activeToken = null;
        if (presentedToken is not null)
        {
            activeToken = await ResolveClientTokenAsync(presentedToken, cancellationToken);
            if (activeToken is null)
                return Unauthorized(new { message = "API token 无效、已停用或已过期，请重新申请。" });
            callerEmail = activeToken.Email; // 调用记录绑定客户邮箱，与后台统计口径一致。
        }

        var quota = activeToken is not null
            ? await CheckClientTokenQuotaAsync(activeToken, cancellationToken)
            : callerEmail is null
                ? await CheckAnonymousQuotaAsync(clientIp, cancellationToken)
                : await CheckDailyQuotaAsync(callerEmail, cancellationToken);
        if (!quota.Allowed)
        {
            await RecordCallAsync(key, callerEmail, clientIp, StatusCodes.Status429TooManyRequests, 0, activeToken);
            return StatusCode(StatusCodes.Status429TooManyRequests, new { message = quota.Message });
        }

        var result = await GetRecordsCoreAsync(key, limit, http, cancellationToken);
        await RecordCallAsync(key, callerEmail, clientIp, StatusOf(result), RowsOf(result), activeToken);
        return result;
    }

    private async Task<ActionResult<DataApiResult>> GetRecordsCoreAsync(
        string key,
        string? limit,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        var doc = TushareDatasetCatalog.Get(key);
        if (doc is null)
            return NotFound(new { message = $"未知的数据集：{key}" });

        // Accept anything gracefully: invalid values fall back to the default instead of a 400.
        var effectiveLimit = int.TryParse(limit, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? Math.Clamp(parsed, 1, MaxLimit)
            : 20;

        // 理杏仁 / Tushare 积分接口：每个接口独立表，走专用读取分支。
        if (doc.IsJsonTable)
            return await GetJsonRecordsAsync(doc, effectiveLimit, http, cancellationToken);

        var watch = Stopwatch.StartNew();

        var connection = db.Database.GetDbConnection();
        await connection.OpenAsync(cancellationToken);
        try
        {
            var columns = await LoadColumnsAsync(connection, doc.Table, cancellationToken);
            if (columns.Count == 0)
                return Ok(BuildResult(doc, effectiveLimit, [], [], 0, watch));

            // Only columns that actually exist and are declared in the API doc are exposed.
            var selected = new List<SelectedColumn>();
            foreach (var field in doc.Outputs)
            {
                var column = MatchColumn(columns, field.Name);
                if (column is not null && !selected.Any(s => string.Equals(s.Column, column, StringComparison.OrdinalIgnoreCase)))
                    selected.Add(new SelectedColumn(column, field.Name));
            }
            if (selected.Count == 0)
                return Ok(BuildResult(doc, effectiveLimit, [], [], 0, watch));

            var parameters = new List<(string Name, object Value)>();
            var conditions = new List<string>();

            foreach (var input in doc.Inputs)
            {
                var raw = http.Request.Query[input.Name].ToString().Trim();
                if (raw.Length == 0 || raw.Length > 200) continue;

                var column = MatchColumn(columns, input.Name);
                if (column is not null)
                {
                    var name = $"@p{parameters.Count}";
                    conditions.Add($"{Quote(column)} = {name}");
                    parameters.Add((name, NormalizeDateValue(raw)));
                    continue;
                }

                // start_date / end_date are range filters over the dataset's date column.
                if (input.Name is "start_date" or "end_date"
                    && DateColumns.TryGetValue(doc.DatasetKey, out var dateColumn)
                    && columns.Contains(dateColumn))
                {
                    var name = $"@p{parameters.Count}";
                    conditions.Add($"{Quote(dateColumn)} {(input.Name == "start_date" ? ">=" : "<=")} {name}");
                    parameters.Add((name, NormalizeDateValue(raw)));
                }
            }

            var where = conditions.Count > 0 ? " WHERE " + string.Join(" AND ", conditions) : string.Empty;
            var columnList = string.Join(", ", selected.Select(s => Quote(s.Column)));
            return await QueryRowsAsync(connection, doc, effectiveLimit, columnList,
                selected.Select(s => s.ApiName).ToArray(), where, parameters, "1", watch, cancellationToken);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    /// <summary>
    /// 理杏仁公司接口：每个接口有独立数据表，字段是文档声明的真实列，PayloadJson 兜底动态字段。
    /// 只暴露文档声明的输出字段，输入参数走参数化过滤；排序用固定列 DataDate/RowKey。
    /// </summary>
    private async Task<ActionResult<DataApiResult>> GetJsonRecordsAsync(
        TushareApiDoc doc, int effectiveLimit, HttpContext http, CancellationToken cancellationToken)
    {
        var watch = Stopwatch.StartNew();
        var connection = db.Database.GetDbConnection();
        await connection.OpenAsync(cancellationToken);
        try
        {
            var selected = doc.Outputs.Select(f => f.Name).ToArray();
            if (selected.Length == 0)
                return Ok(BuildResult(doc, effectiveLimit, [], [], 0, watch));

            // 输出列：物理真实列（ts_code/stockCode 等固定列按映射），别名用 API 字段名。
            // 理杏仁与 Tushare 独立表结构一致，但字段名映射不同，按 spec 归属选 schema。
            var isTushare = TushareApiCatalog.Get(doc.DatasetKey) is not null;
            Func<string, string> physicalOf = name => isTushare
                ? TushareApiTableSchema.PhysicalColumn(name)
                : LixingerCompanyTableSchema.PhysicalColumn(name);
            var columnExprs = doc.Outputs.Select(f =>
                $"{Quote(physicalOf(f.Name))} AS {Quote(f.Name)}").ToArray();
            var columnList = string.Join(", ", columnExprs);

            var conditions = new List<string>();
            var parameters = new List<(string Name, object Value)>();

            // 输入参数过滤：仅文档声明字段，按真实列等值过滤。
            var outputSet = new HashSet<string>(doc.Outputs.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
            foreach (var input in doc.Inputs)
            {
                var raw = http.Request.Query[input.Name].ToString().Trim();
                if (raw.Length == 0 || raw.Length > 200) continue;
                if (!outputSet.Contains(input.Name)) continue;
                var name = $"@p{parameters.Count}";
                var physical = physicalOf(input.Name);
                conditions.Add($"{Quote(physical)} = " + name);
                parameters.Add((name, raw));
            }

            var where = conditions.Count > 0 ? " WHERE " + string.Join(" AND ", conditions) : string.Empty;
            const string orderBy = "[DataDate] DESC, [RowKey]";
            return await QueryRowsAsync(connection, doc, effectiveLimit, columnList,
                selected, where, parameters, orderBy, watch, cancellationToken);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    /// <summary>
    /// 两个读取分支共用的查询执行：总数统计（快照优先）+ 分页读取 + 组装响应。
    /// 差异部分（列表达式、过滤条件、排序）由调用方构建后传入。
    /// QH-48：同一查询（数据集 + 列 + 过滤条件 + 排序 + 条数）在 TTL 内命中 Redis 读缓存，
    /// 不再重复执行 COUNT(*) 与大表分页查询；同步任务成功写入新数据后整组失效。
    /// </summary>
    private async Task<ActionResult<DataApiResult>> QueryRowsAsync(
        DbConnection connection,
        TushareApiDoc doc,
        int effectiveLimit,
        string columnList,
        string[] fields,
        string where,
        IReadOnlyList<(string Name, object Value)> parameters,
        string orderBy,
        Stopwatch watch,
        CancellationToken cancellationToken)
    {
        var ttl = ResolveCacheTtl();
        CachedRows rows;
        if (cache is not null && ttl > TimeSpan.Zero)
        {
            var cacheKey = BuildRowsCacheKey(doc.DatasetKey, effectiveLimit, columnList, where, parameters, orderBy);
            rows = await cache.GetOrCreateAsync(
                CacheScopes.Data,
                cacheKey,
                ttl,
                ct => LoadRowsAsync(connection, doc.Table, effectiveLimit, columnList, fields, where, parameters, orderBy, ct),
                cancellationToken);
        }
        else
        {
            rows = await LoadRowsAsync(
                connection, doc.Table, effectiveLimit, columnList, fields, where, parameters, orderBy, cancellationToken);
        }

        return Ok(BuildResult(doc, effectiveLimit, fields, AsItemObjects(rows), rows.Total, watch));
    }

    /// <summary>实际查库：总数（无过滤读 sys.partitions 快照，有过滤精确 COUNT(*)）+ TOP N 分页读取。</summary>
    private static async Task<CachedRows> LoadRowsAsync(
        DbConnection connection,
        string table,
        int limit,
        string columnList,
        string[] fields,
        string where,
        IReadOnlyList<(string Name, object Value)> parameters,
        string orderBy,
        CancellationToken cancellationToken)
    {
        var total = await ResolveRowCountAsync(
            connection, table, parameters.Count > 0,
            $"SELECT COUNT(*) FROM {Quote(table)}{where}", parameters, cancellationToken);

        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT TOP (@p_limit) {columnList} FROM {Quote(table)}{where} ORDER BY {orderBy}";
        BindParameters(command, parameters);
        var limitParameter = command.CreateParameter();
        limitParameter.ParameterName = "@p_limit";
        limitParameter.Value = limit;
        command.Parameters.Add(limitParameter);

        var items = new List<string?[]>();
        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new string?[fields.Length];
                for (var i = 0; i < fields.Length; i++)
                    row[i] = ReadCell(reader, i);
                items.Add(row);
            }
        }
        return new CachedRows(items.ToArray(), total);
    }

    /// <summary>缓存 TTL（秒）：DataApi:CacheTtlSeconds，&lt;= 0 关闭缓存。</summary>
    private TimeSpan ResolveCacheTtl()
    {
        var seconds = configuration.GetValue("DataApi:CacheTtlSeconds", DefaultCacheTtlSeconds);
        return seconds > 0 ? TimeSpan.FromSeconds(seconds) : TimeSpan.Zero;
    }

    /// <summary>
    /// 查询缓存键：数据集 + 条数 + 查询形态（列/排序/条件/参数）的 SHA-256 摘要，
    /// 键短且不含用户输入原文，不会因 query string 顺序或特殊字符造成误命中/超长键。
    /// </summary>
    private static string BuildRowsCacheKey(
        string datasetKey,
        int limit,
        string columnList,
        string where,
        IReadOnlyList<(string Name, object Value)> parameters,
        string orderBy)
    {
        var canonical = new StringBuilder()
            .Append(datasetKey).Append('\n')
            .Append(columnList).Append('\n')
            .Append(orderBy).Append('\n')
            .Append(where);
        foreach (var (name, value) in parameters)
            canonical.Append('\n').Append(name).Append('=')
                .Append(Convert.ToString(value, CultureInfo.InvariantCulture));
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical.ToString())));
        return $"{datasetKey}:{limit}:{hash[..32]}";
    }

    private static IReadOnlyList<object?[]> AsItemObjects(CachedRows rows)
    {
        var result = new object?[rows.Items.Length][];
        for (var i = 0; i < rows.Items.Length; i++)
            result[i] = rows.Items[i]; // ReadCell 只产出 string/null，string?[] 协变为 object?[]。
        return result;
    }

    /// <summary>缓存中的查询结果：单元格已字符串化，字段/总数与实时查询一致。</summary>
    private sealed record CachedRows(string?[][] Items, long Total);

    /// <summary>
    /// 把读取结果写成 Excel：复用 ExecuteAsync 的配额/限流/读数据/调用记录，
    /// 仅把结果转成 xlsx。所有单元格值在 ReadCell 中已字符串化，按文本写入以保留股票代码前导零。
    /// </summary>
    protected async Task<IActionResult> ExportAsync(
        string key,
        string? limit,
        HttpContext http,
        CancellationToken cancellationToken = default)
    {
        var result = await ExecuteAsync(key, limit, http, cancellationToken);

        // ExecuteAsync 的成功分支返回 Ok(DataApiResult)，在 ActionResult<T> 中落在 Result
        // （OkObjectResult，StatusCode=200），Value 反而是 null；错误分支（404/401/429）同样是
        // ObjectResult。因此必须先按状态码区分：只有非 2xx 才原样透传，2xx 要取出 DataApiResult 生成 xlsx。
        DataApiResultData? data;
        if (result.Result is ObjectResult objectResult)
        {
            var status = objectResult.StatusCode ?? StatusCodes.Status200OK;
            if (status < 200 || status >= 300)
                return objectResult; // 配额拒绝 / 404 等错误原样透传。
            data = (objectResult.Value as DataApiResult)?.Data;
        }
        else if (result.Result is not null)
        {
            return result.Result; // 其他非 ObjectResult 的 IActionResult 原样透传。
        }
        else
        {
            data = result.Value?.Data;
        }

        if (data is null)
            return NotFound(new { message = "没有找到该数据集。" });

        var stream = BuildExcelStream(key, data);
        Response.Headers["X-Export-Rows"] = data.Items.Count.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Export-Total"] = data.Total.ToString(CultureInfo.InvariantCulture);
        var fileName = $"{key}-{BeijingTime.FileNameStamp}.xlsx";
        return File(stream, ExcelExport.ContentType, fileName);
    }

    /// <summary>把读取结果写成 xlsx 流，供导出接口与测试共用。单元格按文本写入以保留前导零与原始精度。</summary>
    internal static MemoryStream BuildExcelStream(string key, DataApiResultData data)
    {
        using var workbook = new XLWorkbook();
        var (sheet, widths) = ExcelExport.AddSheet(workbook, key, data.Fields);
        var lastRow = 1;
        foreach (var item in data.Items)
            ExcelExport.WriteTextRow(sheet, ++lastRow, item, widths);
        return ExcelExport.Save(workbook, sheet, data.Fields.Length, widths, lastRow);
    }

    protected static DataApiDocResponse ToDoc(TushareApiDoc doc) => new(
        doc.DatasetKey,
        doc.IsJsonTable && LixingerCompanyApiCatalog.Get(doc.DatasetKey) is { } lxSpec
            ? lxSpec.DisplayName
            : TushareApiCatalog.Get(doc.DatasetKey) is { } tsSpec && !tsSpec.AlreadyExists
                ? tsSpec.DisplayName
                : Labels.TryGetValue(doc.DatasetKey, out var label) ? label : doc.DatasetKey,
        doc.ApiName,
        $"/api/data/{doc.DatasetKey}/records",
        "GET",
        doc.DocId,
        doc.DocUrl,
        doc.Provider,
        doc.DocReference,
        doc.Description,
        doc.Permission,
        doc.Strategy,
        doc.Table,
        doc.PrimaryKey,
        doc.Inputs.Select(f => new ApiFieldResponse(f.Name, f.Type, f.Required, f.Description)).ToArray(),
        doc.Outputs.Select(f => new ApiFieldResponse(f.Name, f.Type, f.Required, f.Description)).ToArray());

    private static DataApiResult BuildResult(
        TushareApiDoc doc,
        int limit,
        string[] fields,
        IReadOnlyList<object?[]> items,
        long total,
        Stopwatch watch)
    {
        watch.Stop();
        return new DataApiResult(
            0,
            "",
            new DataApiResultData(fields, items, items.Count, total, total > items.Count),
            doc.DatasetKey,
            doc.ApiName,
            doc.Table,
            limit,
            Math.Round(watch.Elapsed.TotalMilliseconds, 1));
    }

    private static void BindParameters(System.Data.Common.DbCommand command, IReadOnlyList<(string Name, object Value)> parameters)
    {
        foreach (var (name, value) in parameters)
        {
            var p = command.CreateParameter();
            p.ParameterName = name;
            p.Value = value;
            command.Parameters.Add(p);
        }
    }

    private static async Task<HashSet<string>> LoadColumnsAsync(
        System.Data.Common.DbConnection connection,
        string table,
        CancellationToken ct)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT [name] FROM sys.columns WHERE [object_id] = OBJECT_ID(@table, N'U')";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "@table";
        parameter.Value = $"[dbo].[{table}]";
        command.Parameters.Add(parameter);

        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            result.Add(reader.GetString(0));
        return result;
    }

    /// <summary>snake_case API field name -> actual PascalCase column name.</summary>
    private static string? MatchColumn(HashSet<string> columns, string apiField)
    {
        var pascal = string.Concat(apiField.Split('_')
            .Where(part => part.Length > 0)
            .Select(part => char.ToUpperInvariant(part[0]) + part[1..]));
        foreach (var column in columns)
            if (string.Equals(column, pascal, StringComparison.OrdinalIgnoreCase)
                || string.Equals(column.Replace("_", string.Empty), apiField.Replace("_", string.Empty), StringComparison.OrdinalIgnoreCase))
                return column;
        return null;
    }

    /// <summary>Tushare dates are yyyyMMdd; table columns store the same compact form.</summary>
    private static string NormalizeDateValue(string raw)
        => raw.Length == 10 && raw[4] == '-' && raw[7] == '-' ? raw.Replace("-", string.Empty) : raw;

    private static string? ReadCell(System.Data.Common.DbDataReader reader, int index)
    {
        if (reader.IsDBNull(index)) return null;
        var value = reader.GetValue(index);
        return value switch
        {
            DateTime dt => dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            DateTimeOffset dto => dto.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            byte[] bytes => Convert.ToHexString(bytes),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture)
        };
    }

    private static string Quote(string identifier) => $"[{identifier.Replace("]", "]]", StringComparison.Ordinal)}]";

    private static int StatusOf(ActionResult<DataApiResult> result)
        => result.Result is ObjectResult objectResult
            ? objectResult.StatusCode ?? StatusCodes.Status200OK
            : StatusCodes.Status200OK;

    private static int RowsOf(ActionResult<DataApiResult> result) => result.Value?.Data.Items.Count ?? 0;

    /// <summary>
    /// 无过滤条件时的行数：优先读 SQL Server 系统目录（sys.partitions），
    /// 避免每次请求对大表做全表 COUNT(*)。读不到统计时回退到精确 COUNT(*)。
    /// 带过滤条件时不能用快照，仍走精确 COUNT(*)。
    /// </summary>
    private static async Task<long> ResolveRowCountAsync(
        DbConnection connection, string table, bool hasFilter,
        string exactSql, IReadOnlyList<(string Name, object Value)> parameters,
        CancellationToken ct)
    {
        if (!hasFilter)
        {
            try
            {
                await using var stat = connection.CreateCommand();
                stat.CommandText = """
                    SELECT ISNULL(SUM(p.[rows]), 0)
                    FROM sys.partitions p
                    WHERE p.[object_id] = OBJECT_ID(@tbl, N'U') AND p.[index_id] IN (0, 1);
                    """;
                var tblParam = stat.CreateParameter();
                tblParam.ParameterName = "@tbl";
                tblParam.Value = $"[dbo].[{table}]";
                stat.Parameters.Add(tblParam);
                var raw = await stat.ExecuteScalarAsync(ct);
                if (raw is not null && raw != DBNull.Value) return Convert.ToInt64(raw, CultureInfo.InvariantCulture);
            }
            catch
            {
                // 统计读取失败时回退精确计数，不影响接口。
            }
        }

        await using var countCommand = connection.CreateCommand();
        countCommand.CommandText = exactSql;
        BindParameters(countCommand, parameters);
        return Convert.ToInt64(await countCommand.ExecuteScalarAsync(ct), CultureInfo.InvariantCulture);
    }

    /// <summary>Daily quota lookup; customers without a row (or with 0) are unlimited.</summary>
    private async Task<(bool Allowed, string Message)> CheckDailyQuotaAsync(string? email, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (true, string.Empty);

        var quota = await db.DataApiQuotas.AsNoTracking()
            .FirstOrDefaultAsync(item => item.UserEmail == email, ct);
        if (quota is null || quota.DailyLimit <= 0)
            return (true, string.Empty);

        var todayStartMs = BeijingTime.TodayStartMs;
        var used = await db.DataApiCallLogs.AsNoTracking().CountAsync(
            item => item.UserEmail == email
                && item.CalledAtUnixMs >= todayStartMs
                && item.StatusCode != StatusCodes.Status429TooManyRequests,
            ct);

        return used >= quota.DailyLimit
            ? (false, $"今日 API 调用次数已达上限（{quota.DailyLimit} 次），请明天再试或联系管理员提升额度。")
            : (true, string.Empty);
    }

    /// <summary>匿名（未登录）调用按来源 IP 的每日配额：额度远低于付费客户，防止整库抓取。</summary>
    private async Task<(bool Allowed, string Message)> CheckAnonymousQuotaAsync(string clientIp, CancellationToken ct)
    {
        var limit = configuration.GetValue("DataApi:AnonymousDailyLimit", DefaultAnonymousDailyLimit);
        if (limit <= 0)
            return (true, string.Empty);

        var todayStartMs = BeijingTime.TodayStartMs;
        var used = await db.DataApiCallLogs.AsNoTracking().CountAsync(
            item => item.ClientIp == clientIp
                && item.UserEmail == null
                && item.CalledAtUnixMs >= todayStartMs
                && item.StatusCode != StatusCodes.Status429TooManyRequests,
            ct);

        return used >= limit
            ? (false, $"未登录调用的今日额度已用完（{limit} 次），请登录后继续调用。")
            : (true, string.Empty);
    }

    private async Task RecordCallAsync(
        string apiKey, string? email, string? clientIp, int statusCode, int rows,
        ClientToken? token = null)
    {
        try
        {
            var now = DateTimeOffset.UtcNow;
            db.DataApiCallLogs.Add(new DataApiCallLog
            {
                ApiKey = apiKey.Truncate(120) ?? string.Empty,
                UserEmail = email.Truncate(320),
                ClientIp = clientIp,
                StatusCode = statusCode,
                Rows = rows,
                CalledAtUtc = now,
                CalledAtUnixMs = now.ToUnixTimeMilliseconds()
            });
            if (token is not null)
            {
                token.CallCount++;
                token.LastCalledAtUtc = now;
            }
            await db.SaveChangesAsync();
        }
        catch (Exception exception)
        {
            // Usage accounting must never change the API response.
            logger.LogWarning(exception, "无法记录数据接口调用（{Api}）。", apiKey);
        }
    }

    /// <summary>按 token 哈希查库，校验启用状态与到期时间；无效返回 null。返回跟踪实体以便累积调用次数。</summary>
    private async Task<ClientToken?> ResolveClientTokenAsync(string plain, CancellationToken ct)
    {
        var hash = ClientTokenService.Hash(plain);
        var token = await db.ClientTokens.FirstOrDefaultAsync(item => item.TokenHash == hash, ct);
        return token is not null && token.IsEnabled && token.ExpiresAtUtc > DateTimeOffset.UtcNow
            ? token
            : null;
    }

    /// <summary>
    /// 客户 token 的每日配额：走专属上限（配置项 DataApi:ClientDailyLimit，默认 5000），
    /// 按客户邮箱在调用日志里统计；0 表示不限。
    /// </summary>
    private async Task<(bool Allowed, string Message)> CheckClientTokenQuotaAsync(
        ClientToken token, CancellationToken ct)
    {
        var limit = configuration.GetValue("DataApi:ClientDailyLimit", DefaultClientDailyLimit);
        if (limit <= 0)
            return (true, string.Empty);

        var todayStartMs = BeijingTime.TodayStartMs;
        var used = await db.DataApiCallLogs.AsNoTracking().CountAsync(
            item => item.UserEmail == token.Email
                && item.CalledAtUnixMs >= todayStartMs
                && item.StatusCode != StatusCodes.Status429TooManyRequests,
            ct);
        return used >= limit
            ? (false, $"今日 API 调用次数已达上限（{limit} 次），请明天再试或联系管理员提升额度。")
            : (true, string.Empty);
    }

    private sealed record SelectedColumn(string Column, string ApiName);
}

public sealed record DataApiDocResponse(
    string Key,
    string DisplayName,
    string ApiName,
    string Endpoint,
    string Method,
    int DocId,
    string DocUrl,
    string Provider,
    string DocRef,
    string Description,
    string Permission,
    string Strategy,
    string Table,
    string PrimaryKey,
    IReadOnlyList<ApiFieldResponse> Inputs,
    IReadOnlyList<ApiFieldResponse> Outputs);

public sealed record ApiFieldResponse(string Name, string Type, string Required, string Description);

public sealed record DataApiResult(
    int Code,
    string Msg,
    DataApiResultData Data,
    string Key,
    string ApiName,
    string Table,
    int Limit,
    double ElapsedMs);

public sealed record DataApiResultData(
    string[] Fields,
    IReadOnlyList<object?[]> Items,
    int Count,
    long Total,
    bool HasMore);
