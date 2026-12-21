using System.Text;
using QuantFold.Api.Infrastructure;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>Locks the shared CSV writer: UTF-8 BOM, CRLF rows and RFC-style escaping.</summary>
public class CsvExportTests
{
    [Fact]
    public void BuildStream_WritesBomHeaderAndRows()
    {
        using var stream = CsvExport.BuildStream(["a", "b"], [["1", "x"], ["2", "y"]]);
        var bytes = stream.ToArray();

        Assert.Equal(0xEF, bytes[0]);
        Assert.Equal(0xBB, bytes[1]);
        Assert.Equal(0xBF, bytes[2]);
        Assert.Equal("a,b\r\n1,x\r\n2,y\r\n", Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3));
    }

    [Fact]
    public void Escape_QuotesCommaQuoteAndNewline()
    {
        Assert.Equal("plain", CsvExport.Escape("plain"));
        Assert.Equal("", CsvExport.Escape(""));
        Assert.Equal("\"a,b\"", CsvExport.Escape("a,b"));
        Assert.Equal("\"a\"\"b\"", CsvExport.Escape("a\"b"));
        Assert.Equal("\"a\nb\"", CsvExport.Escape("a\nb"));
    }
}
