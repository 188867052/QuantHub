namespace QuantFold.Api.Infrastructure;

/// <summary>
/// 字符串截断。写入数据库前限制长度的地方（日志、调用记录、同步运行信息）统一走这里，
/// 避免每个中间件 / 服务各写一份 Truncate。
/// </summary>
public static class TextExtensions
{
    /// <summary>null 或空串继续返回 null，超长按长度截断。</summary>
    public static string? Truncate(this string? value, int maxLength)
        => string.IsNullOrEmpty(value) ? null : value.Length <= maxLength ? value : value[..maxLength];

    /// <summary>把 null / 空串归一成空串，超长按长度截断。</summary>
    public static string TruncateOrEmpty(this string? value, int maxLength)
        => string.IsNullOrEmpty(value) ? string.Empty : value.Length <= maxLength ? value : value[..maxLength];

    /// <summary>列表接口的查询关键词：null 归一成空串并去掉首尾空白，空串表示不做过滤。</summary>
    public static string SearchTerm(this string? value)
        => (value ?? string.Empty).Trim();
}
