namespace QuantHub.Api.Services.Sync;

/// <summary>
/// Tushare 积分接口独立表 schema：每个接口一张表，表名即 spec.Key（api_name）。
/// 表内 = 固定列(RowKey/StockCode/DataDate/PayloadJson/SyncedAtUtc)
///        + 文档声明输出字段对应的真实列 + PayloadJson 兜底动态字段。
/// 常见字段别名（ts_code/trade_date/date 等）复用固定列，不重复建列。
/// 建表、同步写入、在线读取三处共用此映射，保证列与字段一致。
/// </summary>
public static class TushareApiTableSchema
{
    public const string RowKeyColumn = "RowKey";
    public const string StockCodeColumn = "StockCode";
    public const string DataDateColumn = "DataDate";
    public const string PayloadColumn = "PayloadJson";
    public const string SyncedColumn = "SyncedAtUtc";

    public static readonly IReadOnlyList<string> FixedColumns =
    [
        RowKeyColumn, StockCodeColumn, DataDateColumn, PayloadColumn, SyncedColumn
    ];

    private static readonly HashSet<string> FixedSet = new(FixedColumns, StringComparer.OrdinalIgnoreCase);

    /// <summary>复用固定列的字段名别名（小写）。这些字段不建真实列，读取时映射到固定列。</summary>
    private static readonly HashSet<string> StockCodeAliases = new(["ts_code", "stock_code"], StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> DataDateAliases = new(["trade_date", "date"], StringComparer.OrdinalIgnoreCase);

    /// <summary>接口对应的独立表名（即 api_name，如 cn_gdp）。</summary>
    public static string TableName(TushareApiSpec spec) => spec.Key;

    public static string SqlType(string apiType) => apiType switch
    {
        "int" => "bigint",
        "float" => "float",
        _ => "nvarchar(4000)"
    };

    /// <summary>输出字段对应的物理列名；常见别名/固定列复用固定列，其余用原名。</summary>
    public static string PhysicalColumn(string apiFieldName)
    {
        if (StockCodeAliases.Contains(apiFieldName)) return StockCodeColumn;
        if (DataDateAliases.Contains(apiFieldName)) return DataDateColumn;
        if (string.Equals(apiFieldName, "rowKey", StringComparison.OrdinalIgnoreCase)) return RowKeyColumn;
        if (string.Equals(apiFieldName, "payloadJson", StringComparison.OrdinalIgnoreCase)) return PayloadColumn;
        if (string.Equals(apiFieldName, "syncedAtUtc", StringComparison.OrdinalIgnoreCase)) return SyncedColumn;
        return apiFieldName;
    }

    private static bool IsFixedAlias(string name)
        => FixedSet.Contains(name) || StockCodeAliases.Contains(name) || DataDateAliases.Contains(name);

    /// <summary>需要建为真实列的输出字段（去重、排除固定列及其别名）。</summary>
    public static IReadOnlyList<ApiField> RealColumns(TushareApiSpec spec)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<ApiField>();
        foreach (var field in spec.Outputs)
        {
            if (IsFixedAlias(field.Name)) continue;
            if (!seen.Add(field.Name)) continue;
            result.Add(field);
        }
        return result;
    }

    /// <summary>从一行 JSON 中取股票代码（ts_code / stock_code）。</summary>
    public static string? ReadStockCode(IReadOnlyDictionary<string, object?> row)
    {
        foreach (var key in StockCodeAliases)
            if (row.TryGetValue(key, out var v) && v is not null) return Convert.ToString(v);
        return null;
    }

    public static string Quote(string identifier)
        => $"[{identifier.Replace("]", "]]", StringComparison.Ordinal)}]";
}
