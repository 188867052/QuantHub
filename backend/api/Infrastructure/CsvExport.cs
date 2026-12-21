using System.Text;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// CSV 导出的统一构建入口：UTF-8 BOM（Excel 直接打开不乱码）、CSV 转义与异常时的流回收。
/// 网盘链接导出与行情数据导出共用，避免各写一遍 StreamWriter 与转义规则。
/// </summary>
public static class CsvExport
{
    public const string ContentType = "text/csv; charset=utf-8";

    /// <summary>把表头与数据行写成可直接返回的 UTF-8 BOM CSV 流。</summary>
    public static MemoryStream BuildStream(IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows)
    {
        var stream = new MemoryStream();
        try
        {
            using (var writer = new StreamWriter(stream, new UTF8Encoding(true), 4096, leaveOpen: true))
            {
                writer.Write(string.Join(",", headers.Select(Escape)));
                writer.Write("\r\n");
                foreach (var row in rows)
                {
                    writer.Write(string.Join(",", row.Select(Escape)));
                    writer.Write("\r\n");
                }
            }
            stream.Position = 0;
            return stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    /// <summary>按 CSV 规则转义字段：含逗号、引号或换行时加引号，并把内部引号双写。</summary>
    public static string Escape(string value)
    {
        if (value.Length == 0) return "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}
