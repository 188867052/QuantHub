using ClosedXML.Excel;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// Excel 导出共用的工作表版式：深绿表头、冻结首行、自动筛选、细边框与浅色斑马底。
/// 由 ExcelExport 统一套用，所有导出接口共享同一套样式。
/// </summary>
public static class ExcelTableStyle
{
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public static void Apply(IXLWorksheet sheet, int columnCount, IReadOnlyList<int> widths, int lastRow)
    {
        var header = sheet.Range(1, 1, 1, columnCount);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#2F4A22");
        header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        sheet.Row(1).Height = 24;

        var data = sheet.Range(1, 1, Math.Max(lastRow, 1), columnCount);
        data.Style.Font.FontName = "Microsoft YaHei";
        data.Style.Font.FontSize = 10;
        data.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        data.Style.Border.InsideBorderColor = XLColor.FromHtml("#DCE5D6");
        data.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        data.Style.Border.OutsideBorderColor = XLColor.FromHtml("#C9D6C1");
        if (lastRow > 1)
        {
            data.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            sheet.Range(2, 1, lastRow, columnCount).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F8F2");
        }

        for (var column = 0; column < widths.Count; column++)
            sheet.Column(column + 1).Width = widths[column];

        sheet.SheetView.FreezeRows(1);
        sheet.Range(1, 1, Math.Max(lastRow, 1), columnCount).SetAutoFilter();
    }
}
