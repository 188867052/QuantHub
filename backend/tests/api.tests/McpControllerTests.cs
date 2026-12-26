using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using QuantHub.Api.Controllers;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>QH-51：QuantHub MCP 协议层（握手、工具列表、通知、错误处理）单元测试。</summary>
public class McpControllerTests
{
    private static JsonElement Json(string raw) => JsonDocument.Parse(raw).RootElement.Clone();

    private static JsonElement ToJson(IActionResult result)
    {
        var ok = Assert.IsType<OkObjectResult>(result);
        return JsonSerializer.SerializeToElement(ok.Value);
    }

    [Fact]
    public async Task Initialize_ReturnsProtocolCapabilitiesAndServerInfo()
    {
        var controller = new McpController(null!);
        var body = ToJson(await controller.Post(Json("""{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2024-11-05"}}"""), CancellationToken.None));
        Assert.Equal("2.0", body.GetProperty("jsonrpc").GetString());
        Assert.Equal(1, body.GetProperty("id").GetInt64());
        var result = body.GetProperty("result");
        Assert.Equal("2024-11-05", result.GetProperty("protocolVersion").GetString());
        Assert.False(result.GetProperty("capabilities").GetProperty("tools").GetProperty("listChanged").GetBoolean());
        Assert.Equal("quant-hub", result.GetProperty("serverInfo").GetProperty("name").GetString());
    }

    [Fact]
    public async Task ToolsList_ReturnsFourReadOnlyTools()
    {
        var controller = new McpController(null!);
        var body = ToJson(await controller.Post(Json("""{"jsonrpc":"2.0","id":"t","method":"tools/list"}"""), CancellationToken.None));
        Assert.Equal("t", body.GetProperty("id").GetString());
        var names = body.GetProperty("result").GetProperty("tools").EnumerateArray()
            .Select(t => t.GetProperty("name").GetString()!).ToArray();
        Assert.Equal(["list_datasets", "get_dataset", "list_market_records", "search_stocks"], names);
        var first = body.GetProperty("result").GetProperty("tools")[0];
        Assert.Equal("object", first.GetProperty("inputSchema").GetProperty("type").GetString());
    }

    [Fact]
    public async Task Notification_Returns202WithoutBody()
    {
        var controller = new McpController(null!);
        var result = await controller.Post(Json("""{"jsonrpc":"2.0","method":"notifications/initialized"}"""), CancellationToken.None);
        var status = Assert.IsType<StatusCodeResult>(result);
        Assert.Equal(202, status.StatusCode);
    }

    [Fact]
    public async Task UnknownMethod_ReturnsMethodNotFoundError()
    {
        var controller = new McpController(null!);
        var body = ToJson(await controller.Post(Json("""{"jsonrpc":"2.0","id":7,"method":"resources/list"}"""), CancellationToken.None));
        var error = body.GetProperty("error");
        Assert.Equal(-32601, error.GetProperty("code").GetInt32());
        Assert.Contains("resources/list", error.GetProperty("message").GetString());
    }

    [Fact]
    public async Task UnknownTool_ReturnsIsErrorText()
    {
        var controller = new McpController(null!);
        var body = ToJson(await controller.Post(Json("""{"jsonrpc":"2.0","id":3,"method":"tools/call","params":{"name":"nope","arguments":{}}}"""), CancellationToken.None));
        var result = body.GetProperty("result");
        Assert.True(result.GetProperty("isError").GetBoolean());
        Assert.Contains("未知工具", result.GetProperty("content")[0].GetProperty("text").GetString());
    }
}
