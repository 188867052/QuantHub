using ClosedXML.Excel;
using QuantFold.Api.Infrastructure;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// 锁定共用的 Excel 构建工具：工作表名清洗、文本写入、列宽估算与版式套用。
/// </summary>
public class ExcelExportTests
{
    [Fact]
    public void AddSheetAndSave_CleansSheetNameAndWritesText()
    {
        using var workbook = new XLWorkbook();
        var (sheet, widths) = ExcelExport.AddSheet(workbook, "bad/name", ["代码", "名称"]);
        ExcelExport.WriteTextRow(sheet, 2, ["000001", "平安银行"], widths);

        using var stream = ExcelExport.Save(workbook, sheet, 2, widths, 2);
        using var saved = new XLWorkbook(stream);
        var result = saved.Worksheet(1);

        Assert.Equal("bad_name", result.Name);
        Assert.Equal("000001", result.Cell(2, 1).GetString());
        Assert.Equal("平安银行", result.Cell(2, 2).GetString());
        Assert.True(result.Cell(1, 1).Style.Font.Bold);
    }

    [Fact]
    public void DisplayWidth_CountsCjkAsTwoAndUsesLongestLine()
    {
        Assert.Equal(6, ExcelExport.DisplayWidth("中文三"));
        Assert.Equal(4, ExcelExport.DisplayWidth("abc\ndefg"));
    }
}
