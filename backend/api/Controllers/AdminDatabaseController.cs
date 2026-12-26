using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Security;
using QuantHub.Api.Services.Sync;

namespace QuantHub.Api.Controllers;

/// <summary>
/// 只读数据库浏览：列出所有表并分页查看表数据，支持按当前搜索/排序导出整表为 Excel。
/// 只执行 SELECT，表名经白名单与正则双重校验，杜绝注入与任何写操作。
/// </summary>
[ApiController]
[Route("api/admin/database")]
[RequirePermission("database.view")]
public sealed class AdminDatabaseController(
    IConfiguration configuration, TableStatsService tableStats) : ControllerBase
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

    private string ConnectionString => configuration.GetConnectionString("Default")
        ?? "Server=localhost;Database=quant-hub;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Encrypt=False";

    [HttpGet("tables")]
    public async Task<ActionResult<DatabaseTablesDto>> ListTables(CancellationToken ct)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(ct);

        var tables = new List<DatabaseTableDto>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT [name] FROM sys.tables ORDER BY [name]";
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                tables.Add(new DatabaseTableDto(reader.GetString(0), 0, 0));
        }

        // 行数与列数均从 SQL Server 系统目录读取，避免对 300+ 张表逐张 COUNT(*)。
        var rowCounts = await tableStats.GetRowCountsAsync(tables.Select(t => t.Name), ct);
        var columnCounts = await tableStats.GetColumnCountsAsync(tables.Select(t => t.Name), ct);
        foreach (var table in tables)
        {
            table.RowCount = rowCounts.TryGetValue(table.Name, out var rows) ? (int)Math.Min(rows, int.MaxValue) : 0;
            table.ColumnCount = columnCounts.TryGetValue(table.Name, out var cols) ? cols : 0;
        }

        return Ok(new DatabaseTablesDto(tables, tables.Count));
    }

    /// <summary>读取指定表的 DDL：CREATE TABLE 与用户索引定义（从 SQL Server 系统目录重建）。</summary>
    [HttpGet("tables/{tableName}/ddl")]
    public async Task<ActionResult<DatabaseDdlDto>> GetDdl(string tableName, CancellationToken ct)
    {
        if (!IsValidTableName(tableName))
            return BadRequest(new { message = "无效的表名。" });

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(ct);

        if (!await TableExistsAsync(connection, tableName, ct))
            return NotFound(new { message = "表不存在。" });

        var ddl = await ReadDdlAsync(connection, tableName, ct);
        return Ok(new DatabaseDdlDto(tableName, ddl?.CreateSql ?? string.Empty, ddl?.Indexes ?? []));
    }

    /// <summary>从 SQL Server 系统目录重建建表语句与用户索引 DDL，供接口与测试共用。</summary>
    internal static async Task<(string CreateSql, List<string> Indexes)?> ReadDdlAsync(
        SqlConnection connection, string tableName, CancellationToken ct)
    {
        var columns = new List<string>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT c.[name], ty.[name], c.[max_length], c.[precision], c.[scale],
                       c.[is_nullable], c.[is_identity], dc.[definition]
                FROM sys.columns c
                JOIN sys.types ty ON ty.[user_type_id] = c.[user_type_id]
                LEFT JOIN sys.default_constraints dc ON dc.[parent_object_id] = c.[object_id] AND dc.[parent_column_id] = c.[column_id]
                WHERE c.[object_id] = OBJECT_ID(@name, N'U')
                ORDER BY c.[column_id];
                """;
            cmd.Parameters.AddWithValue("@name", $"[dbo].[{tableName}]");
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var col = reader.GetString(0);
                var type = reader.GetString(1);
                var maxLen = reader.GetInt16(2);
                var precision = reader.GetByte(3);
                var scale = reader.GetByte(4);
                var nullable = reader.GetBoolean(5);
                var identity = reader.GetBoolean(6);
                var defaultExpr = reader.IsDBNull(7) ? null : reader.GetString(7);

                var sqlType = type switch
                {
                    "nvarchar" or "nchar" => $"{type}({(maxLen == -1 ? "max" : (maxLen / 2).ToString(CultureInfo.InvariantCulture))})",
                    "varchar" or "char" => $"{type}({(maxLen == -1 ? "max" : maxLen.ToString(CultureInfo.InvariantCulture))})",
                    "varbinary" or "binary" => $"{type}({(maxLen == -1 ? "max" : maxLen.ToString(CultureInfo.InvariantCulture))})",
                    "decimal" or "numeric" => $"{type}({precision},{scale})",
                    "datetime2" or "datetimeoffset" or "time" => $"{type}({scale})",
                    _ => type
                };
                var line = new StringBuilder($"    [{col}] {sqlType}");
                if (identity) line.Append(" IDENTITY(1,1)");
                line.Append(nullable ? " NULL" : " NOT NULL");
                if (defaultExpr is not null) line.Append(" DEFAULT ").Append(defaultExpr);
                columns.Add(line.ToString());
            }
        }
        if (columns.Count == 0) return null;

        var pkColumns = new List<string>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT c.[name]
                FROM sys.index_columns ic
                JOIN sys.columns c ON c.[object_id] = ic.[object_id] AND c.[column_id] = ic.[column_id]
                WHERE ic.[object_id] = OBJECT_ID(@name, N'U') AND ic.[is_included_column] = 0
                  AND ic.[index_id] = (SELECT i.[index_id] FROM sys.indexes i
                                       WHERE i.[object_id] = ic.[object_id] AND i.[is_primary_key] = 1)
                ORDER BY ic.[key_ordinal];
                """;
            cmd.Parameters.AddWithValue("@name", $"[dbo].[{tableName}]");
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct)) pkColumns.Add($"[{reader.GetString(0)}]");
        }
        if (pkColumns.Count > 0)
            columns.Add($"    CONSTRAINT [PK_{tableName}] PRIMARY KEY ({string.Join(", ", pkColumns)})");

        var createSql = $"CREATE TABLE [dbo].[{tableName}] (\n{string.Join(",\n", columns)}\n);";

        var indexes = new List<string>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = """
                SELECT i.[name], i.[is_unique], i.[filter_definition],
                       STUFF((SELECT ', ' + QUOTENAME(c.[name])
                              FROM sys.index_columns ic
                              JOIN sys.columns c ON c.[object_id] = ic.[object_id] AND c.[column_id] = ic.[column_id]
                              WHERE ic.[object_id] = i.[object_id] AND ic.[index_id] = i.[index_id] AND ic.[is_included_column] = 0
                              ORDER BY ic.[key_ordinal]
                              FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, '') AS [cols]
                FROM sys.indexes i
                WHERE i.[object_id] = OBJECT_ID(@name, N'U')
                  AND i.[is_primary_key] = 0 AND i.[is_unique_constraint] = 0 AND i.[name] IS NOT NULL
                ORDER BY i.[name];
                """;
            cmd.Parameters.AddWithValue("@name", $"[dbo].[{tableName}]");
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var name = reader.GetString(0);
                var unique = reader.GetBoolean(1);
                var filter = reader.IsDBNull(2) ? string.Empty : " WHERE " + reader.GetString(2);
                var cols = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                indexes.Add($"CREATE {(unique ? "UNIQUE " : string.Empty)}INDEX [{name}] ON [dbo].[{tableName}] ({cols}){filter};");
            }
        }
        return (createSql, indexes);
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

        await using var connection = new SqlConnection(ConnectionString);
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
            countCmd.CommandText = $"SELECT COUNT(*) FROM [dbo].[{tableName}]{where}";
            AddSearchParameter(countCmd, searchFilter);
            total = Convert.ToInt32(await countCmd.ExecuteScalarAsync(ct));
        }
        page = Paging.ClampPage(page, total, pageSize);

        var rows = new List<Dictionary<string, object?>>();
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $"SELECT * FROM [dbo].[{tableName}]{where} ORDER BY {orderBy} OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY";
            AddSearchParameter(cmd, searchFilter);
            cmd.Parameters.AddWithValue("@take", pageSize);
            cmd.Parameters.AddWithValue("@skip", (page - 1) * pageSize);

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

        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(ct);

        if (!await TableExistsAsync(connection, tableName, ct))
            return NotFound(new { message = "表不存在。" });

        var columns = await LoadColumnsAsync(connection, tableName, ct);
        var searchFilter = search.SearchTerm();
        var (where, orderBy) = BuildFilterAndOrder(columns, searchFilter, sortBy, sortDir);

        var total = 0;
        await using (var countCmd = connection.CreateCommand())
        {
            countCmd.CommandText = $"SELECT COUNT(*) FROM [dbo].[{tableName}]{where}";
            AddSearchParameter(countCmd, searchFilter);
            total = Convert.ToInt32(await countCmd.ExecuteScalarAsync(ct));
        }
        var exportRows = Math.Min(total, MaxExportRows);

        using var workbook = new XLWorkbook();
        var (sheet, widths) = ExcelExport.AddSheet(
            workbook, tableName, columns.Select(c => c.Name).ToArray());

        var isSystemVariables = tableName.Equals("SystemVariables", StringComparison.OrdinalIgnoreCase);
        var secretFlagIndex = isSystemVariables ? FindColumn(columns, "IsSecret") : -1;
        var secretValueIndex = isSystemVariables ? FindColumn(columns, "VariableValue") : -1;

        var lastRow = 1;
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $"SELECT TOP (@take) * FROM [dbo].[{tableName}]{where} ORDER BY {orderBy}";
            AddSearchParameter(cmd, searchFilter);
            cmd.Parameters.AddWithValue("@take", MaxExportRows);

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

        var stream = ExcelExport.Save(workbook, sheet, columns.Count, widths, lastRow);

        Response.Headers["X-Export-Rows"] = exportRows.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Export-Total"] = total.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Export-Limit"] = MaxExportRows.ToString(CultureInfo.InvariantCulture);
        Response.Headers["X-Export-Truncated"] = (total > exportRows).ToString().ToLowerInvariant();

        var fileName = $"{tableName}-{BeijingTime.FileNameStamp}.xlsx";
        return File(stream, ExcelExport.ContentType, fileName);
    }

    internal static async Task<List<ColumnInfo>> LoadColumnsAsync(SqlConnection connection, string tableName, CancellationToken ct)
    {
        var columns = new List<ColumnInfo>();
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT c.[name], ty.[name], c.[max_length], c.[is_nullable],
                   CASE WHEN pk.[column_id] IS NOT NULL THEN 1 ELSE 0 END AS [is_pk]
            FROM sys.columns c
            JOIN sys.types ty ON ty.[user_type_id] = c.[user_type_id]
            LEFT JOIN (
                SELECT ic.[object_id], ic.[column_id]
                FROM sys.index_columns ic
                JOIN sys.indexes i ON i.[object_id] = ic.[object_id] AND i.[index_id] = ic.[index_id]
                WHERE i.[is_primary_key] = 1
            ) pk ON pk.[object_id] = c.[object_id] AND pk.[column_id] = c.[column_id]
            WHERE c.[object_id] = OBJECT_ID(@name, N'U')
            ORDER BY c.[column_id];
            """;
        cmd.Parameters.AddWithValue("@name", $"[dbo].[{tableName}]");
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var type = reader.GetString(1);
            var maxLen = reader.GetInt16(2);
            var displayType = type is "nvarchar" or "nchar" && maxLen != -1
                ? $"{type}({maxLen / 2})"
                : type is "varchar" or "char" or "varbinary" or "binary" && maxLen != -1
                    ? $"{type}({maxLen})"
                    : type;
            // 第 4 列 is_pk 由 CASE 返回 1/0（int）；第 3 列 is_nullable 是 bit（Boolean）。
            // 原来误把第 3 列当 int 读取，SqlDataReader.GetInt32 对 bit 列抛 InvalidCastException，导致浏览表数据 500。
            columns.Add(new ColumnInfo(reader.GetString(0), displayType, reader.GetInt32(4) == 1));
        }
        return columns;
    }

    /// <summary>按搜索词生成 WHERE（参数化），按排序列生成 ORDER BY（列名来自系统目录白名单）。</summary>
    private static (string Where, string OrderBy) BuildFilterAndOrder(
        IReadOnlyList<ColumnInfo> columns,
        string searchFilter,
        string? sortBy,
        string? sortDir)
    {
        var where = string.Empty;
        if (searchFilter.Length > 0)
        {
            var clauses = columns.Select(c => $"CAST([{c.Name}] AS nvarchar(max)) LIKE @search");
            where = " WHERE " + string.Join(" OR ", clauses);
        }

        // 排序：列名必须来自系统目录白名单，方向只允许 asc/desc；追加主键保证分页/导出顺序稳定。
        var pkColumns = columns.Where(c => c.IsPrimaryKey).Select(c => $"[{c.Name}]").ToList();
        var stableTail = pkColumns.Count > 0 ? string.Join(", ", pkColumns) : $"[{columns[0].Name}]";
        var sortColumn = columns.FirstOrDefault(
            c => string.Equals(c.Name, sortBy?.Trim(), StringComparison.OrdinalIgnoreCase));
        string orderBy;
        if (sortColumn != null)
        {
            var direction = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
            orderBy = $"[{sortColumn.Name}] {direction}, {stableTail}";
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

    private static int WriteCell(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null:
                return 0;
            case string text:
                cell.Value = text;
                return ExcelExport.DisplayWidth(text);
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
            case DateTime dt:
                cell.Value = dt;
                return 19;
            case DateTimeOffset dto:
                cell.Value = dto.UtcDateTime;
                return 19;
            default:
                var fallback = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
                cell.Value = fallback;
                return ExcelExport.DisplayWidth(fallback);
        }
    }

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
            if (!DateTime.TryParse(text, CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var utc))
                return text;
            return BeijingTime.FromUtc(utc).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }
        if (time == "00:00:00") return date;
        if (match.Groups["time"].Success) return $"{date} {time}";
        return text;
    }

    private static void FormatDisplayValues(List<Dictionary<string, object?>> rows)
    {
        foreach (var row in rows)
        {
            foreach (var key in row.Keys.ToList())
            {
                var value = row[key];
                if (value is DateTime dt)
                    row[key] = key.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase)
                        ? BeijingTime.FromUtc(dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc))
                            .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                        : dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                else if (value is DateTimeOffset dto)
                    row[key] = key.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase)
                        ? BeijingTime.FromUtc(dto.UtcDateTime).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                        : dto.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                else if (value is string text && text.Length > 0)
                    row[key] = FormatDisplayValue(key, text);
            }
        }
    }

    private static bool IsTextColumn(string type)
    {
        if (string.IsNullOrWhiteSpace(type)) return true;
        var upper = type.ToUpperInvariant();
        return upper.Contains("CHAR") || upper.Contains("TEXT");
    }

    private static void AddSearchParameter(SqlCommand cmd, string searchFilter)
    {
        if (searchFilter.Length == 0) return;
        cmd.Parameters.AddWithValue("@search", $"%{searchFilter}%");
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
           && TableNamePattern.IsMatch(name);

    private static async Task<bool> TableExistsAsync(SqlConnection connection, string tableName, CancellationToken ct)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN OBJECT_ID(@name, N'U') IS NULL THEN 0 ELSE 1 END";
        cmd.Parameters.AddWithValue("@name", $"[dbo].[{tableName}]");
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct)) > 0;
    }

    internal sealed record ColumnInfo(string Name, string Type, bool IsPrimaryKey);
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
