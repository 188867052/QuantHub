namespace QuantHub.Api.Services.Sync;

/// <summary>
/// 理杏仁「公司接口」独立表 schema：每个接口一张表，表名即 spec.Key。
/// 表内 = 固定列(RowKey/StockCode/DataDate/PayloadJson/SyncedAtUtc)
///        + 文档声明输出字段对应的真实列 + PayloadJson 兜底动态字段。
/// 建表、同步写入、在线读取三处共用此映射，保证列与字段一致。
/// </summary>
public static class LixingerCompanyTableSchema
{
    public const string RowKeyColumn = "RowKey";
    public const string StockCodeColumn = "StockCode";
    public const string DataDateColumn = "DataDate";
    public const string PayloadColumn = "PayloadJson";
    public const string SyncedColumn = "SyncedAtUtc";

    /// <summary>所有接口表共有的固定列。</summary>
    public static readonly IReadOnlyList<string> FixedColumns =
    [
        RowKeyColumn, StockCodeColumn, DataDateColumn, PayloadColumn, SyncedColumn
    ];

    private static readonly HashSet<string> FixedSet = new(FixedColumns, StringComparer.OrdinalIgnoreCase);

    /// <summary>接口对应的独立表名（即 API key，如 lixinger_cn_profile）。</summary>
    public static string TableName(LixingerCompanyApiSpec spec) => spec.Key;

    /// <summary>API 字段类型 → SQL Server 列类型。</summary>
    public static string SqlType(string apiType) => apiType switch
    {
        "int" => "bigint",
        "float" => "float",
        _ => "nvarchar(4000)" // str / json / date / 其他
    };

    /// <summary>
    /// 输出字段对应的物理列名。与固定列同名（忽略大小写）的字段（如 stockCode）
    /// 复用固定列，不重复建列。
    /// </summary>
    public static string PhysicalColumn(string apiFieldName)
    {
        if (string.Equals(apiFieldName, "stockCode", StringComparison.OrdinalIgnoreCase)) return StockCodeColumn;
        if (string.Equals(apiFieldName, "dataDate", StringComparison.OrdinalIgnoreCase)) return DataDateColumn;
        if (string.Equals(apiFieldName, "rowKey", StringComparison.OrdinalIgnoreCase)) return RowKeyColumn;
        if (string.Equals(apiFieldName, "payloadJson", StringComparison.OrdinalIgnoreCase)) return PayloadColumn;
        if (string.Equals(apiFieldName, "syncedAtUtc", StringComparison.OrdinalIgnoreCase)) return SyncedColumn;
        return apiFieldName;
    }

    /// <summary>需要建为真实列的输出字段（去重、排除与固定列同名者）。</summary>
    public static IReadOnlyList<ApiField> RealColumns(LixingerCompanyApiSpec spec)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<ApiField>();
        foreach (var field in spec.Outputs)
        {
            if (FixedSet.Contains(field.Name)) continue;
            if (!seen.Add(field.Name)) continue;
            result.Add(field);
        }
        return result;
    }

    public static string Quote(string identifier)
        => $"[{identifier.Replace("]", "]]", StringComparison.Ordinal)}]";
}
