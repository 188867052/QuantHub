using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using QuantHub.Api.Controllers;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Security;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// 锁定 /api/data/{key}/export 控制器路径：必须返回可打开的 xlsx 文件流，
/// 而不是 ExecuteAsync 的 Ok(DataApiResult) JSON；错误分支仍需原样透传。
/// </summary>
public class DataApiExportControllerTests
{
    private static async Task<(DataApiController Controller, string Database)> CreateControllerAsync()
    {
        var database = SqlServerTestDb.CreateDatabase();
        await using var connection = new SqlConnection(SqlServerTestDb.ConnectionString(database));
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(SqlServerTestDb.ConnectionString(database))
            .Options;
        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        await using var create = connection.CreateCommand();
        create.CommandText = """
            CREATE TABLE [dbo].[adj_factor] (
                [RowKey] nvarchar(450) NOT NULL PRIMARY KEY,
                [StockCode] nvarchar(100) NULL,
                [DataDate] nvarchar(50) NULL,
                [adj_factor] float NULL,
                [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
                [SyncedAtUtc] nvarchar(64) NOT NULL
            );
            INSERT INTO [dbo].[adj_factor] ([RowKey], [StockCode], [DataDate], [adj_factor], [SyncedAtUtc])
            VALUES (N'000001.SZ|20260924', N'000001.SZ', N'20260924', 142.0699, N'2026-09-24');
            """;
        await create.ExecuteNonQueryAsync();

        var http = new DefaultHttpContext();
        ProbeRequest.Mark(http, true); // 跳过配额与调用记录，隔离导出行为。
        return (new DataApiController(
            db,
            NullLogger<DataApiController>.Instance,
            new ConfigurationBuilder().Build())
        {
            ControllerContext = new ControllerContext { HttpContext = http }
        }, database);
    }

    [Fact]
    public async Task Export_ValidDataset_ReturnsReadableXlsxStream()
    {
        var (controller, database) = await CreateControllerAsync();
        try
        {
            var action = await controller.Export("adj_factor", "20", CancellationToken.None);

            var file = Assert.IsType<FileStreamResult>(action);
            Assert.Equal(ExcelExport.ContentType, file.ContentType);
            Assert.EndsWith(".xlsx", file.FileDownloadName);
            Assert.Equal("1", controller.Response.Headers["X-Export-Rows"].ToString());

            using var buffer = new MemoryStream();
            await file.FileStream.CopyToAsync(buffer);
            var bytes = buffer.ToArray();
            Assert.Equal(new byte[] { 0x50, 0x4B, 0x03, 0x04 }, bytes[..4]); // ZIP/xlsx magic, not JSON.

            buffer.Position = 0;
            using var workbook = new XLWorkbook(buffer);
            var sheet = workbook.Worksheet(1);
            Assert.Equal("ts_code", sheet.Cell(1, 1).GetString());
            Assert.Equal("trade_date", sheet.Cell(1, 2).GetString());
            Assert.Equal("adj_factor", sheet.Cell(1, 3).GetString());
            Assert.Equal("000001.SZ", sheet.Cell(2, 1).GetString());
            Assert.Equal("20260924", sheet.Cell(2, 2).GetString());
            Assert.Equal("142.0699", sheet.Cell(2, 3).GetString());
        }
        finally
        {
            SqlServerTestDb.DropDatabase(database);
        }
    }

    [Fact]
    public async Task Export_UnknownDataset_StillPassesThroughNotFound()
    {
        var (controller, database) = await CreateControllerAsync();
        try
        {
            var action = await controller.Export("no_such_dataset", null, CancellationToken.None);
            Assert.IsType<NotFoundObjectResult>(action);
        }
        finally
        {
            SqlServerTestDb.DropDatabase(database);
        }
    }
}
