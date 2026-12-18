namespace QuantFold.Api.Infrastructure;

/// <summary>
/// 列表接口通用的排序参数归一化。
/// 字段白名单由各控制器提供，sortDir 的解析与「未指定方向时按字段决定默认降序」是公共逻辑。
/// </summary>
public static class SortSpec
{
    /// <summary>
    /// 归一化排序字段与方向。
    /// </summary>
    /// <param name="sortBy">客户端传入的排序字段。</param>
    /// <param name="sortDir">客户端传入的方向（asc/desc）。</param>
    /// <param name="normalizeField">把输入字段映射到白名单字段的委托。</param>
    /// <param name="defaultDescendingFields">未指定方向时默认降序的字段集合；其余字段默认升序。</param>
    public static (string Field, bool Descending) Normalize(
        string? sortBy,
        string? sortDir,
        Func<string, string> normalizeField,
        params string[] defaultDescendingFields)
    {
        var field = normalizeField((sortBy ?? string.Empty).Trim().ToLowerInvariant());
        var descending = (sortDir ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "asc" => false,
            "desc" => true,
            _ => defaultDescendingFields.Contains(field, StringComparer.Ordinal)
        };
        return (field, descending);
    }
}
