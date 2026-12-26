using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;

namespace QuantHub.Api.Controllers;

/// <summary>
/// QH-51：QuantHub 的 MCP（Model Context Protocol）端点。
/// Streamable HTTP：POST /api/mcp，JSON-RPC 2.0；首期提供与公开数据接口一致的只读工具
/// （数据集列表 / 详情 / 样本记录 / 股票基础信息检索）。
/// </summary>
[ApiController]
[Route("api/mcp")]
[AllowAnonymous]
public sealed class McpController(AppDbContext db) : ControllerBase
{
    private const string ProtocolVersion = "2024-11-05";
    private static readonly JsonSerializerOptions JsonOut = new(JsonSerializerDefaults.Web);

    private static readonly object[] Tools =
    [
        Tool("list_datasets", "分页查询 QuantHub 数据集目录（可按关键词或市场过滤）。", new
        {
            q = Prop("string", "关键词（名称/描述/Slug）"),
            market = Prop("string", "市场，如 A股 / 港股 / 美股"),
            page = Prop("integer", "页码，默认 1"),
            pageSize = Prop("integer", "每页条数 1~100，默认 12"),
        }),
        Tool("get_dataset", "按 slug 读取单个数据集详情（含字段列表 Fields）。", new
        {
            slug = Prop("string", "数据集 slug，如 cn-daily"),
        }, "slug"),
        Tool("list_market_records", "读取某个数据集的样本行情记录（按交易日倒序，最多 100 条）。", new
        {
            slug = Prop("string", "数据集 slug"),
            symbol = Prop("string", "证券代码（可选，模糊匹配）"),
            limit = Prop("integer", "返回条数 1~100，默认 20"),
        }, "slug"),
        Tool("search_stocks", "按关键词或行业检索股票基础信息（代码 / 名称 / 行业 / 上市日期）。", new
        {
            keyword = Prop("string", "关键词（代码或名称，可选）"),
            industry = Prop("string", "行业（可选，精确匹配）"),
            limit = Prop("integer", "返回条数 1~100，默认 20"),
        }),
    ];

    private static object Prop(string type, string description) => new { type, description };

    private static object Tool(string name, string description, object properties, params string[] required) => new
    {
        name,
        description,
        inputSchema = new { type = "object", properties, required },
    };

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] JsonElement payload, CancellationToken cancellationToken)
    {
        if (payload.ValueKind != JsonValueKind.Object)
            return Ok(Error(null, -32600, "Invalid Request"));

        var method = payload.TryGetProperty("method", out var m) && m.ValueKind == JsonValueKind.String ? m.GetString() : null;
        JsonElement? id = payload.TryGetProperty("id", out var idEl) ? idEl.Clone() : null;
        var hasId = id.HasValue && id.Value.ValueKind != JsonValueKind.Null;
        if (string.IsNullOrEmpty(method))
            return Ok(Error(id, -32600, "Invalid Request"));

        // 通知（notifications/initialized 等）无需响应
        if (!hasId && method.StartsWith("notifications/", StringComparison.Ordinal))
            return StatusCode(StatusCodes.Status202Accepted);

        if (method == "initialize")
        {
            var requested = payload.TryGetProperty("params", out var p) && p.ValueKind == JsonValueKind.Object
                && p.TryGetProperty("protocolVersion", out var pv) && pv.ValueKind == JsonValueKind.String
                ? pv.GetString()
                : null;
            return Ok(Result(id, new
            {
                protocolVersion = string.IsNullOrWhiteSpace(requested) ? ProtocolVersion : requested,
                capabilities = new { tools = new { listChanged = false } },
                serverInfo = new { name = "quant-hub", version = "1.0.0" },
            }));
        }
        if (method == "ping")
            return Ok(Result(id, new { }));
        if (method == "tools/list")
            return Ok(Result(id, new { tools = Tools }));

        if (method == "tools/call")
        {
            var parameters = payload.TryGetProperty("params", out var cp) && cp.ValueKind == JsonValueKind.Object ? cp : default;
            return Ok(await CallToolAsync(id, parameters, cancellationToken));
        }

        return Ok(Error(id, -32601, $"Method not found: {method}"));
    }

    private async Task<object> CallToolAsync(JsonElement? id, JsonElement parameters, CancellationToken cancellationToken)
    {
        var name = parameters.ValueKind == JsonValueKind.Object && parameters.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String
            ? n.GetString()
            : null;
        var args = parameters.ValueKind == JsonValueKind.Object && parameters.TryGetProperty("arguments", out var a) && a.ValueKind == JsonValueKind.Object
            ? a
            : default;
        try
        {
            object data = name switch
            {
                "list_datasets" => await ListDatasetsAsync(args, cancellationToken),
                "get_dataset" => await GetDatasetAsync(args, cancellationToken),
                "list_market_records" => await ListMarketRecordsAsync(args, cancellationToken),
                "search_stocks" => await SearchStocksAsync(args, cancellationToken),
                _ => throw new ArgumentException($"未知工具：{name}"),
            };
            return Result(id, new { content = new[] { new { type = "text", text = JsonSerializer.Serialize(data, JsonOut) } } });
        }
        catch (ArgumentException ex)
        {
            return Result(id, new
            {
                content = new[] { new { type = "text", text = ex.Message } },
                isError = true,
            });
        }
    }

    private async Task<object> ListDatasetsAsync(JsonElement args, CancellationToken ct)
    {
        var (page, pageSize) = Paging.Normalize(IntArg(args, "page", 1), IntArg(args, "pageSize", 12), 100);
        var query = db.DataSets.AsNoTracking();
        var q = StringArg(args, "q");
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => x.Name.Contains(q) || x.Description.Contains(q) || x.Slug.Contains(q));
        var market = StringArg(args, "market");
        if (!string.IsNullOrWhiteSpace(market))
            query = query.Where(x => x.Market == market);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Market).ThenBy(x => x.Name)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new DataSetDto(x.Slug, x.Name, x.Market, x.Frequency, x.Description,
                x.CoverageStart, x.UpdatedOn, x.RecordCount, x.FieldsJson))
            .ToListAsync(ct);
        return new { items, total, page, pageSize };
    }

    private async Task<object> GetDatasetAsync(JsonElement args, CancellationToken ct)
    {
        var slug = RequireString(args, "slug");
        var dataSet = await db.DataSets.AsNoTracking().Where(x => x.Slug == slug)
            .Select(x => new DataSetDto(x.Slug, x.Name, x.Market, x.Frequency, x.Description,
                x.CoverageStart, x.UpdatedOn, x.RecordCount, x.FieldsJson))
            .SingleOrDefaultAsync(ct);
        return dataSet ?? throw new ArgumentException($"没有找到该数据集：{slug}");
    }

    private async Task<object> ListMarketRecordsAsync(JsonElement args, CancellationToken ct)
    {
        var slug = RequireString(args, "slug");
        if (!await db.DataSets.AnyAsync(x => x.Slug == slug, ct))
            throw new ArgumentException($"没有找到该数据集：{slug}");
        var limit = Math.Clamp(IntArg(args, "limit", 20), 1, 100);
        var query = db.MarketRecords.AsNoTracking().Where(x => x.DataSetSlug == slug);
        var symbol = StringArg(args, "symbol");
        if (!string.IsNullOrWhiteSpace(symbol))
            query = query.Where(x => x.Symbol.Contains(symbol));
        var items = await query.OrderByDescending(x => x.TradeDate).ThenBy(x => x.Symbol)
            .Take(limit)
            .Select(x => new MarketRecordDto(x.TradeDate, x.Symbol, x.Open, x.High, x.Low, x.Close, x.Volume, x.Amount))
            .ToListAsync(ct);
        return new { slug, count = items.Count, items };
    }

    private async Task<object> SearchStocksAsync(JsonElement args, CancellationToken ct)
    {
        var limit = Math.Clamp(IntArg(args, "limit", 20), 1, 100);
        var query = db.StockBasics.AsNoTracking().AsQueryable();
        var keyword = StringArg(args, "keyword");
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x => (x.TsCode != null && x.TsCode.Contains(keyword))
                || (x.Name != null && x.Name.Contains(keyword))
                || (x.Symbol != null && x.Symbol.Contains(keyword)));
        var industry = StringArg(args, "industry");
        if (!string.IsNullOrWhiteSpace(industry))
            query = query.Where(x => x.Industry == industry);
        var items = await query.OrderBy(x => x.TsCode).Take(limit)
            .Select(x => new { x.TsCode, x.Symbol, x.Name, x.Area, x.Industry, x.Market, x.ListDate })
            .ToListAsync(ct);
        return new { count = items.Count, items };
    }

    private static string? StringArg(JsonElement args, string name)
        => args.ValueKind == JsonValueKind.Object && args.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString()
            : null;

    private static string RequireString(JsonElement args, string name)
    {
        var value = StringArg(args, name)?.Trim();
        if (string.IsNullOrEmpty(value)) throw new ArgumentException($"参数 {name} 不能为空。");
        return value;
    }

    private static int IntArg(JsonElement args, string name, int fallback)
        => args.ValueKind == JsonValueKind.Object && args.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n)
            ? n
            : fallback;

    private static object Result(JsonElement? id, object result)
        => new Dictionary<string, object?> { ["jsonrpc"] = "2.0", ["id"] = IdValue(id), ["result"] = result };

    private static object Error(JsonElement? id, int code, string message)
        => new Dictionary<string, object?> { ["jsonrpc"] = "2.0", ["id"] = IdValue(id), ["error"] = new { code, message } };

    private static object? IdValue(JsonElement? id)
        => id.HasValue ? (id.Value.ValueKind switch { JsonValueKind.Number => id.Value.GetInt64(), JsonValueKind.String => id.Value.GetString(), _ => null }) : null;
}
