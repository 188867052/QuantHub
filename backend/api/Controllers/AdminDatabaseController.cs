using System.Globalization;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Security;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Controllers;

/// <summary>
/// 只读数据库浏览：列出所有表并分页查看表数据，支持按当前搜索/排序导出整表为 Excel。
/// 只执行 SELECT / PRAGMA，表名经白名单与正则双重校验，杜绝注入与任何写操作。
/// </summary>
[ApiController]
[Route("api/admin/database")]
[RequirePermission("database.view")]
public sealed class AdminDatabaseController(
    IConfiguration configuration, SqliteTableStatsService tableStats) : ControllerBase
{
    private static readonly Regex TableNamePattern = new("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private static readonly Regex IsoDateTimePattern = new(
        @"^(?<date>\d{4}-\d{2}-\d{2})(?:[T ](?<time>\d{2}:\d{2}:\d{2})(?:\.\d+)?(?<zone>Z|[+-]\d{2}:?\d{2})?)?$",
        RegexOptions.Compiled);

    // 按列名脱敏（大小写不敏感）：密码、令牌、密钥、凭据类字段。
    private static readonly HashSet<string> SensitiveColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "PasswordHash", "Password", "Pwd", "Token", "AccessToken", "RefreshToken",
        "ApiKey", "Secret", "Credential", "PrivateKey"
    };

    private const string Mask = "••••••";

    // 单次导出上限：防止大表一次性写入 Excel 占满内存；超过时截断并在响应头告知前端。
    private const int MaxExportRows = 50_000;

    private string ConnectionString => configuration.GetConnectionString("Default") ?? "Data Source=qdcdata.db";

    [HttpGet("tables")]
    public async Task<ActionResult<DatabaseTablesDto>> ListTables(CancellationToken ct)
    {
        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync(ct);

        var tables = new List<DatabaseTableDto>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' ORDER BY name";
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                tables.Add(new DatabaseTableDto(reader.GetString(0), 0, 0));
        }

        // 行数读 sqlite_stat1（ANALYZE 快照）：一次系统表查询即可覆盖全部表，
        // 取代对 300+ 张表逐张 COUNT(*) 全表扫描（stk_rewards 118 万行等大表是主要慢源）。
        // 列数只在 DDL 时变化，按 schema_version 缓存全库列数，命中时零 pragma 查询。
        var rowCounts = await tableStats.GetRowCountsAsync(tables.Select(t => t.Name), ct);
        var columnCounts = await tableStats.GetColumnCountsAsync(tables.Select(t => t.Name), ct);
        foreach (var table in tables)
        {
            table.RowCount = rowCounts.TryGetValue(table.Name, out var rows) ? (int)Math.Min(rows, int.MaxValue) : 0;
            table.ColumnCount = columnCounts.TryGetValue(table.Name, out var cols) ? cols : 0;
        }

        return Ok(new DatabaseTablesDto(tables, tables.Count));
    }

    /// <summary>
    /// 读取指定表的 DDL：CREATE TABLE 语句与该表的用户索引定义（来自 sqlite_master.sql）。
    /// 系统自动索引没有 SQL（值为 NULL），天然被过滤。
    /// </summary>
    [HttpGet("tables/{tableName}/ddl")]
    public async Task<ActionResult<DatabaseDdlDto>> GetDdl(string tableName, CancellationToken ct)
    {
        if (!IsValidTableName(tableName))
            return BadRequest(new { message = "无效的表名。" });

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync(ct);

        if (!await TableExistsAsync(connection, tableName, ct))
            return NotFound(new { message = "表不存在。" });

        var ddl = await ReadDdlAsync(connection, tableName, ct);
        return Ok(new DatabaseDdlDto(tableName, ddl?.CreateSql ?? string.Empty, ddl?.Indexes ?? []));
    }

    /// <summary>从 sqlite_master 读取建表语句与用户索引 DDL，供接口与测试共用。</summary>
    internal static async Task<(string CreateSql, List<string> Indexes)?> ReadDdlAsync(
        SqliteConnection connection, string tableName, CancellationToken ct)
    {
        string? createSql = null;
        var indexes = new List<string>();
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT type, sql FROM sqlite_master
            WHERE tbl_name = @name AND type IN ('table', 'index') AND sql IS NOT NULL
            ORDER BY CASE type WHEN 'table' THEN 0 ELSE 1 END, name
            """;
        var parameter = cmd.CreateParameter();
        parameter.ParameterName = "@name";
        parameter.Value = tableName;
        cmd.Parameters.Add(parameter);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var sql = reader.GetString(1);
            if (string.Equals(reader.GetString(0), "table", StringComparison.Ordinal))
                createSql = NormalizeIdentifierQuotes(sql);
            else
                indexes.Add(NormalizeIdentifierQuotes(sql));
        }
        return createSql is null ? null : (createSql, indexes);
    }

    /// <summary>
    /// 把 DDL 中的双引号标识符统一为方括号，与 Tables 脚本风格一致。
    /// sqlite_master 里 EF Core 建的表用双引号（如 "Users"），迁移脚本建的表用方括号（如 [Users]），
    /// 两者在 SQLite 中语义等价。仅转换双引号包裹的标识符，跳过单引号字符串字面量（如 DEFAULT 'a"b'）。
    /// </summary>
    internal static string NormalizeIdentifierQuotes(string sql)
    {
        var sb = new System.Text.StringBuilder(sql.Length);
        for (var i = 0; i < sql.Length; i++)
        {
            var c = sql[i];
            if (c == '\'')
            {
                // 字符串字面量：原样复制到配对的单引号（含 '' 转义）。
                sb.Append(c);
                i++;
                while (i < sql.Length)
                {
                    sb.Append(sql[i]);
                    if (sql[i] == '\'')
                    {
                        if (i + 1 < sql.Length && sql[i + 1] == '\'') { sb.Append(sql[i + 1]); i++; }
                        else break;
                    }
                    i++;
                }
            }
            else if (c == '"')
            {
                // 双引号标识符：转为方括号，内容里的 "" 转义原样保留。
                sb.Append('[');
                i++;
                while (i < sql.Length)
                {
                    if (sql[i] == '"')
                    {
                        if (i + 1 < sql.Length && sql[i + 1] == '"') { sb.Append('"'); sb.Append('"'); i++; }
                        else break;
                    }
                    sb.Append(sql[i]);
                    i++;
                }
                sb.Append(']');
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    [HttpGet("tables/{tableName}/rows")]
    public async Task<ActionResult<DatabaseRowsDto>> GetRows(
        string tableName,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (!IsValidTableName(tableName))
            return BadRequest(new { message = "无效的表名。" });

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync(ct);

        if (!await TableExistsAsync(connection, tableName, ct))
            return NotFound(new { message = "表不存在。" });

        var columns = await LoadColumnsAsync(connection, tableName, ct);

        (page, pageSize) = Paging.Normalize(page, pageSize);
        var searchFilter = search.SearchTerm();
        var (where, orderBy) = BuildFilterAndOrder(columns, searchFilter, sortBy, sortDir);

        var total = 0;
        await using (var countCmd = connection.CreateCommand())
        {
            countCmd.CommandText = $"SELECT COUNT(*) FROM [{tableName}]{where}";
            AddSearchParameter(countCmd, searchFilter);
            total = Convert.ToInt32(await countCmd.ExecuteScalarAsync(ct));
        }
        page = Paging.ClampPage(page, total, pageSize);

        var rows = new List<Dictionary<string, object?>>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $"SELECT * FROM [{tableName}]{where} ORDER BY {orderBy} LIMIT @take OFFSET @skip";
            AddSearchParameter(cmd, searchFilter);
            var take = cmd.CreateParameter();
            take.ParameterName = "@take";
            take.Value = pageSize;
            cmd.Parameters.Add(take);
            var skip = cmd.CreateParameter();
            skip.ParameterName = "@skip";
            skip.Value = (page - 1) * pageSize;
            cmd.Parameters.Add(skip);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var row = new Dictionary<string, object?>(StringComparer.Ordinal);
                for (var i = 0; i < reader.FieldCount; i++)
                {
                    var name = reader.GetName(i);
                    object? value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    if (value is byte[] bytes)
                        value = $"<binary {bytes.Length} bytes>";
                    row[name] = value;
                }
                rows.Add(row);
            }
        }

        ApplyMasking(tableName, rows);
        FormatDisplayValues(rows);

        return Ok(new DatabaseRowsDto(
            tableName,
            columns.Select(c => new DatabaseColumnDto(c.Name, c.Type)).ToList(),
            rows,
            total,
            page,
            pageSize,
            Paging.TotalPages(total, pageSize)));
    }

    /// <summary>
    /// 按当前搜索词与排序导出整张表（不受分页限制，单次最多 <see cref="MaxExportRows"/> 行）为 Excel。
    /// 敏感字段脱敏规则、时间显示格式与页面保持一致；响应头 X-Export-Rows / X-Export-Total /
    /// X-Export-Truncated / X-Export-Limit 告知实际导出与截断情况。
    /// </summary>
    [HttpGet("tables/{tableName}/export")]
    public async Task<IActionResult> Export(
        string tableName,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken ct = default)
    {
        if (!IsValidTableName(tableName))
            return BadRequest(new { message = "无效的表名。" });

        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync(ct);

        if (!await TableExistsAsync(connection, tableName, ct))
            return NotFound(new { message = "表不存在。" });

        var columns = await LoadColumnsAsync(connection, tableName, ct);
        var searchFilter = search.SearchTerm();
        var (where, orderBy) = BuildFilterAndOrder(columns, searchFilter, sortBy, sortDir);

        var total = 0;
        await using (var countCmd = connection.CreateCommand())
        {
            countCmd.CommandText = $"SELECT COUNT(*) FROM [{tableName}]{where}";
            AddSearchParameter(countCmd, searchFilter);
            total = Convert.ToInt32(await countCmd.ExecuteScalarAsync(ct));
        }
        var exportRows = Math.Min(total, MaxExportRows);

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(SafeSheetName(tableName));
        var widths = new int[columns.Count];
        for (var i = 0; i < columns.Count; i++)
        {
            sheet.Cell(1, i + 1).Value = columns[i].Name;
            widths[i] = Math.Clamp(DisplayWidth(columns[i].Name) + 4, 10, 48);
        }

        var isSystemVariables = tableName.Equals("SystemVariables", StringComparison.OrdinalIgnoreCase);
        var secretFlagIndex = isSystemVariables
            ? FindColumn(columns, "IsSecret")
            : -1;
        var secretValueIndex = isSystemVariables
            ? FindColumn(columns, "VariableValue")
            : -1;

        var lastRow = 1;
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $"SELECT * FROM [{tableName}]{where} ORDER BY {orderBy} LIMIT @take";
            AddSearchParameter(cmd, searchFilter);
            var take = cmd.CreateParameter();
            take.ParameterName = "@take";
            take.Value = MaxExportRows;
            cmd.Parameters.Add(take);

            // SQLite 是本地同步读取：一次性把整行物化到数组，避免逐单元格 await
            // IsDBNullAsync/GetValue 产生数万次异步状态机开销（导出 5 万行时尤其明显）。
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            var values = new object?[columns.Count];
            while (await reader.ReadAsync(ct))
            {
                lastRow++;
                for (var i = 0; i < columns.Count; i++)
                    values[i] = reader.IsDBNull(i) ? null : reader.GetValue(i);

                var secretRow = secretFlagIndex >= 0
                    && values[secretFlagIndex] is not null
                    && Convert.ToInt32(values[secretFlagIndex]) == 1;

                for (var i = 0; i < columns.Count; i++)
                {
                    object? value = values[i];
                    if (value is not null && (SensitiveColumns.Contains(columns[i].Name) || (secretRow && i == secretValueIndex)))
                        value = Mask;
                    if (value is byte[] bytes)
                        value = $"<binary {bytes.Length} bytes>";
                    if (value is string text)
                        value = FormatDisplayValue(columns[i].Name, text);

                    var width = WriteCell(sheet.Cell(lastRow, i + 1), value);
                    if (width > 0)
                        widths[i] = Math.Max(widths[i], Math.Clamp(width + 2, 10, 48));
                }
            }
        }

        ExcelTableStyle.Apply(sheet, columns.Count, widths, lastRow);

        // 直接把流交给 FileStreamResult，避免 ToArray() 再复制一份完整工作簿；
        // 流由框架在响应结束后释放，这里只负责在异常时回收。
        var stream = new MemoryStream();
        try
        {
            workbook.SaveAs(stream);
            stream.Position = 0;
        }
        catch
        {
            stream.Dispose();
            throw;
        }

        Response.Headers["X-Export-Rows"] = exportRows.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Export-Total"] = total.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Export-Limit"] = MaxExportRows.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Export-Truncated"] = (total > exportRows).ToString().ToLowerInvariant();

        var fileName = $"{tableName}-{DateTime.UtcNow.Add(BeijingTime.Offset):yyyyMMdd-HHmm}.xlsx";
        return File(stream, ExcelTableStyle.ContentType, fileName);
    }

    private static async Task<List<ColumnInfo>> LoadColumnsAsync(SqliteConnection connection, string tableName, CancellationToken ct)
    {
        var columns = new List<ColumnInfo>();
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = $"PRAGMA table_info([{tableName}])";
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var type = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
            columns.Add(new ColumnInfo(reader.GetString(1), type, reader.GetInt32(5) > 0));
        }
        return columns;
    }

    /// <summary>按搜索词生成 WHERE（字段搜索，参数化），按排序列生成 ORDER BY（列名来自 PRAGMA 白名单）。</summary>
    private static (string Where, string OrderBy) BuildFilterAndOrder(
        IReadOnlyList<ColumnInfo> columns,
        string searchFilter,
        string? sortBy,
        string? sortDir)
    {
        var where = string.Empty;
        if (searchFilter.Length > 0)
        {
            var clauses = columns.Select(c => $"CAST([{c.Name}] AS TEXT) LIKE @search");
            where = " WHERE " + string.Join(" OR ", clauses);
        }

        // 排序：列名必须来自 PRAGMA 白名单，方向只允许 asc/desc；追加主键保证分页/导出顺序稳定。
        var pkColumns = columns.Where(c => c.IsPrimaryKey).Select(c => $"[{c.Name}]").ToList();
        var stableTail = pkColumns.Count > 0 ? string.Join(", ", pkColumns) : "rowid";
        var sortColumn = columns.FirstOrDefault(
            c => string.Equals(c.Name, sortBy?.Trim(), StringComparison.OrdinalIgnoreCase));
        string orderBy;
        if (sortColumn != null)
        {
            var direction = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
            var collate = IsTextColumn(sortColumn.Type) ? " COLLATE NOCASE" : string.Empty;
            orderBy = $"[{sortColumn.Name}]{collate} {direction}, {stableTail}";
        }
        else
        {
            orderBy = stableTail;
        }

        return (where, orderBy);
    }

    private static int FindColumn(IReadOnlyList<ColumnInfo> columns, string name)
    {
        for (var i = 0; i < columns.Count; i++)
            if (columns[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return i;
        return -1;
    }

    // 布尔/整数/浮点写为数值，文本原样写入；返回显示宽度（用于估算列宽），空值返回 0。
    private static int WriteCell(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null:
                return 0;
            case string text:
                cell.Value = text;
                return DisplayWidth(text);
            case bool flag:
                cell.Value = flag;
                return 5;
            case long integer:
                cell.Value = (double)integer;
                cell.Style.NumberFormat.Format = "0";
                return integer.ToString(CultureInfo.InvariantCulture).Length;
            case int integer:
                cell.Value = integer;
                return integer.ToString(CultureInfo.InvariantCulture).Length;
            case double number:
                cell.Value = number;
                return number.ToString("0.############", CultureInfo.InvariantCulture).Length;
            case decimal amount:
                cell.Value = (double)amount;
                return amount.ToString("0.############", CultureInfo.InvariantCulture).Length;
            default:
                var fallback = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
                cell.Value = fallback;
                return DisplayWidth(fallback);
        }
    }

    // 估算 Excel 列宽：中文等全角字符按 2 个字符计，换行后的内容按最长一行计。
    private static int DisplayWidth(string text)
    {
        var best = 0;
        var current = 0;
        foreach (var ch in text)
        {
            if (ch == '\n' || ch == '\r')
            {
                best = Math.Max(best, current);
                current = 0;
                continue;
            }
            current += ch > 0x2E7F ? 2 : 1;
            if (current > 48) return 48;
        }
        return Math.Max(best, current);
    }

    // 工作表名不能包含 \ / ? * [ ] : 且最长 31 个字符；表名已经过白名单校验，这里仅截断兜底。
    private static string SafeSheetName(string tableName)
        => tableName.Length <= 31 ? tableName : tableName[..31];

    // 日期类字段统一显示：*AtUtc 从 UTC 转北京时间；其他 ISO 时间戳只保留日期部分。
    private static string FormatDisplayValue(string key, string text)
    {
        if (text.Length == 0) return text;
        var match = IsoDateTimePattern.Match(text);
        if (!match.Success) return text;

        var date = match.Groups["date"].Value;
        var time = match.Groups["time"].Value;

        if (key.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase))
        {
            // SQLite 中 *AtUtc 以无时区字符串存储（UTC）；带 Z/偏移的按原偏移换算。
            if (!DateTime.TryParse(text, CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var utc))
                return text;
            return BeijingTime.FromUtc(utc).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }
        if (time == "00:00:00")
        {
            // 非 *AtUtc 的 ISO 时间戳，时间恰好是 00:00:00（如 1991-04-03T00:00:00+08:00）只保留日期。
            return date;
        }
        if (match.Groups["time"].Success)
        {
            // 带有效时分的 ISO 时间戳保留可读的日期时间。
            return $"{date} {time}";
        }
        return text;
    }

    private static void FormatDisplayValues(List<Dictionary<string, object?>> rows)
    {
        foreach (var row in rows)
        {
            foreach (var key in row.Keys.ToList())
            {
                if (row[key] is not string text || text.Length == 0) continue;
                row[key] = FormatDisplayValue(key, text);
            }
        }
    }

    private static bool IsTextColumn(string type)
    {
        if (string.IsNullOrWhiteSpace(type)) return true;
        var upper = type.ToUpperInvariant();
        return upper.Contains("CHAR") || upper.Contains("CLOB") || upper.Contains("TEXT");
    }

    private static void AddSearchParameter(SqliteCommand cmd, string searchFilter)
    {
        if (searchFilter.Length == 0) return;
        var parameter = cmd.CreateParameter();
        parameter.ParameterName = "@search";
        parameter.Value = $"%{searchFilter}%";
        cmd.Parameters.Add(parameter);
    }

    private static void ApplyMasking(string tableName, List<Dictionary<string, object?>> rows)
    {
        var isSystemVariables = tableName.Equals("SystemVariables", StringComparison.OrdinalIgnoreCase);
        foreach (var row in rows)
        {
            var secretRow = isSystemVariables
                && row.TryGetValue("IsSecret", out var flag)
                && Convert.ToInt32(flag ?? 0) == 1;
            foreach (var key in row.Keys.ToList())
            {
                var byName = SensitiveColumns.Contains(key);
                var byValue = secretRow && key.Equals("VariableValue", StringComparison.OrdinalIgnoreCase);
                if ((byName || byValue) && row[key] != null)
                    row[key] = Mask;
            }
        }
    }

    private static bool IsValidTableName(string name)
        => !string.IsNullOrWhiteSpace(name)
           && TableNamePattern.IsMatch(name)
           && !name.StartsWith("sqlite_", StringComparison.OrdinalIgnoreCase);

    private static async Task<bool> TableExistsAsync(SqliteConnection connection, string tableName, CancellationToken ct)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=@name";
        var parameter = cmd.CreateParameter();
        parameter.ParameterName = "@name";
        parameter.Value = tableName;
        cmd.Parameters.Add(parameter);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct)) > 0;
    }

    private sealed record ColumnInfo(string Name, string Type, bool IsPrimaryKey);
}

public sealed record DatabaseTablesDto(IReadOnlyList<DatabaseTableDto> Tables, int Total);

public sealed class DatabaseTableDto(string name, int rowCount, int columnCount)
{
    public string Name { get; } = name;
    public int RowCount { get; set; } = rowCount;
    public int ColumnCount { get; set; } = columnCount;
}

public sealed record DatabaseColumnDto(string Name, string Type);

public sealed record DatabaseDdlDto(string TableName, string CreateSql, IReadOnlyList<string> Indexes);

public sealed record DatabaseRowsDto(
    string TableName,
    IReadOnlyList<DatabaseColumnDto> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows,
    int Total,
    int Page,
    int PageSize,
    int TotalPages);
