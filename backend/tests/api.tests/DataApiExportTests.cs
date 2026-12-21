using ClosedXML.Excel;
using QuantFold.Api.Controllers;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// Locks the Excel export of the docs "try it" result: API field names become the header,
/// every returned row is written, and cell values stay text so stock-code leading zeros survive.
/// </summary>
public class DataApiExportTests
{
    private static DataApiResultData Data(string[] fields, object?[][] items) =>
        new(fields, items, items.Length, items.Length, false);

    [Fact]
    public void BuildExcelStream_WritesHeaderAndAllRows()
    {
        var data = Data(
            ["ts_code", "name"],
            [["000001", "平安银行"], ["600000", "浦发银行"]]);

        using var stream = DataApiControllerBase.BuildExcelStream("stock_basic", data);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet(1);

        Assert.Equal("stock_basic", sheet.Name);
        Assert.Equal("ts_code", sheet.Cell(1, 1).GetString());
        Assert.Equal("name", sheet.Cell(1, 2).GetString());
        Assert.Equal("000001", sheet.Cell(2, 1).GetString());
        Assert.Equal("浦发银行", sheet.Cell(3, 2).GetString());
    }

    [Fact]
    public void BuildExcelStream_PreservesLeadingZerosAsText()
    {
        var data = Data(["ts_code"], [["000001"]]);

        using var stream = DataApiControllerBase.BuildExcelStream("bse_mapping", data);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet(1);
        var cell = sheet.Cell(2, 1);

        // 若按数字写入，GetString() 会变成 "1"；保持文本才能读到完整前导零。
        Assert.Equal("000001", cell.GetString());
    }

    [Fact]
    public void BuildExcelStream_NullCellsBecomeEmptyString()
    {
        var data = Data(["a", "b"], [[null, "x"]]);

        using var stream = DataApiControllerBase.BuildExcelStream("t", data);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet(1);

        Assert.Equal(string.Empty, sheet.Cell(2, 1).GetString());
        Assert.Equal("x", sheet.Cell(2, 2).GetString());
    }

    [Fact]
    public void BuildExcelStream_EmptyData_StillWritesHeader()
    {
        var data = Data(["a", "b"], []);

        using var stream = DataApiControllerBase.BuildExcelStream("empty", data);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet(1);

        Assert.Equal("a", sheet.Cell(1, 1).GetString());
        Assert.Equal("b", sheet.Cell(1, 2).GetString());
        Assert.Equal(string.Empty, sheet.Cell(2, 1).GetString());
    }

    [Fact]
    public void SafeSheetName_SanitizesAndTruncates()
    {
        var data = Data(["a"], [["v"]]);

        using var stream = DataApiControllerBase.BuildExcelStream("bad/name:with?chars", data);
        using var workbook = new XLWorkbook(stream);
        var name = workbook.Worksheet(1).Name;

        Assert.DoesNotContain('/', name);
        Assert.DoesNotContain(':', name);
        Assert.DoesNotContain('?', name);
        Assert.True(name.Length <= 31);
    }
}
