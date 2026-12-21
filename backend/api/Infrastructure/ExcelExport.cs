using System.Globalization;
using ClosedXML.Excel;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// Excel 导出的统一构建入口：工作表名清洗、表头写入、列宽估算、单元格写入、样式套用与流保存。
/// 数据集导出、数据库表导出与订单导出共用这一层；需要数值/日期格式的单元格可在写入后自行覆盖样式。
/// </summary>
public static class ExcelExport
{
    public const string ContentType = ExcelTableStyle.ContentType;

    /// <summary>创建工作簿并添加一张已写好表头的工作表，同时返回初始列宽供写入数据行时更新。</summary>
    public static (IXLWorksheet Sheet, int[] Widths) AddSheet(
        XLWorkbook workbook,
        string name,
        IReadOnlyList<string> headers)
    {
        var sheet = workbook.Worksheets.Add(SafeSheetName(name));
        var widths = new int[headers.Count];
        for (var i = 0; i < headers.Count; i++)
        {
            sheet.Cell(1, i + 1).Value = headers[i];
            widths[i] = ClampWidth(DisplayWidth(headers[i]) + 4);
        }
        return (sheet, widths);
    }

    /// <summary>按文本写入一行（保留股票代码前导零与原始精度），并同步更新列宽。</summary>
    public static void WriteTextRow(
        IXLWorksheet sheet,
        int row,
        IReadOnlyList<object?> values,
        int[] widths)
    {
        for (var i = 0; i < values.Count && i < widths.Length; i++)
            widths[i] = Math.Max(widths[i], WriteTextCell(sheet.Cell(row, i + 1), values[i]));
    }

    /// <summary>按文本写入单个单元格，返回估算列宽；空值返回 0。</summary>
    public static int WriteTextCell(IXLCell cell, object? value)
    {
        var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        cell.Value = text;
        return text.Length == 0 ? 0 : ClampWidth(DisplayWidth(text) + 2);
    }

    /// <summary>套用统一版式并保存为可直接返回给客户端的 xlsx 流。</summary>
    public static MemoryStream Save(
        XLWorkbook workbook,
        IXLWorksheet sheet,
        int columnCount,
        IReadOnlyList<int> widths,
        int lastRow)
    {
        ApplyStyle(sheet, columnCount, widths, lastRow);
        return SaveToStream(workbook);
    }

    /// <summary>多工作表导出时逐张套用版式，最后统一保存。</summary>
    public static void ApplyStyle(
        IXLWorksheet sheet,
        int columnCount,
        IReadOnlyList<int> widths,
        int lastRow)
        => ExcelTableStyle.Apply(sheet, columnCount, widths, lastRow);

    /// <summary>把工作簿保存成流；异常时回收已分配的流。</summary>
    public static MemoryStream SaveToStream(XLWorkbook workbook)
    {
        var stream = new MemoryStream();
        try
        {
            workbook.SaveAs(stream);
            stream.Position = 0;
            return stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    /// <summary>清洗 Excel 工作表名：替换非法字符、去空并截断至 31 字符。</summary>
    public static string SafeSheetName(string name)
    {
        var invalid = new[] { '\\', '/', '?', '*', '[', ']', ':' };
        var cleaned = new string(name.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
        if (cleaned.Length == 0) cleaned = "data";
        return cleaned[..Math.Min(cleaned.Length, 31)];
    }

    /// <summary>估算 Excel 列宽：中文等全角字符按 2 个字符计，换行按最长一行计，夹在 10–48 之间。</summary>
    public static int DisplayWidth(string text)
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

    private static int ClampWidth(int width) => Math.Clamp(width, 10, 48);
}
