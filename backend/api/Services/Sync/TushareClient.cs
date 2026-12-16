using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace QdcData.Api.Services.Sync;

/// <summary>Raw Tushare HTTP envelope.</summary>
public sealed class TushareResponse
{
    public int Code { get; set; }
    public string? Message { get; set; }
    public string? Msg { get; set; }
    public TushareData? Data { get; set; }
}

public sealed class TushareData
{
    public string[]? Fields { get; set; }
    public object?[][]? Items { get; set; }
    public bool HasMore { get; set; }
    public int Count { get; set; }
}

public sealed record TushareResult(string[] Fields, List<object?[]> Items, int TotalCount);

/// <summary>
/// Thin client over the Tushare HTTP API. Posts {api_name, token, params}, follows
/// the has_more / offset pagination contract, and aggregates all pages into one result.
/// </summary>
public sealed class TushareClient
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;
    private readonly TushareOptions _opts;
    private readonly ILogger<TushareClient> _logger;

    public TushareClient(HttpClient http, IOptions<TushareOptions> opts, ILogger<TushareClient> logger)
    {
        _http = http;
        _opts = opts.Value;
        _logger = logger;
        _http.Timeout = TimeSpan.FromSeconds(Math.Max(1, _opts.TimeoutSeconds));
        if (!string.IsNullOrWhiteSpace(_opts.BaseUrl))
            _http.BaseAddress = new Uri(_opts.BaseUrl.TrimEnd('/') + "/");
    }

    /// <summary>Fetch every page for an API and return the combined rows.</summary>
    public async Task<TushareResult> QueryAllAsync(
        string apiName,
        IDictionary<string, object?>? extraParams,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_opts.Token))
            throw new InvalidOperationException("Tushare token 未配置。请在服务器环境变量 Tushare__Token（/etc/qdcdata/qdcdata.env）中设置后重试。");

        var @params = new Dictionary<string, object?>(StringComparer.Ordinal);
        if (extraParams != null)
            foreach (var kv in extraParams)
                if (!string.IsNullOrEmpty(Convert.ToString(kv.Value)))
                    @params[kv.Key] = kv.Value;
        @params["limit"] = _opts.PageLimit;
        @params["offset"] = 0;

        var allItems = new List<object?[]>();
        string[] fields = Array.Empty<string>();
        var total = 0;
        var page = 0;

        while (true)
        {
            page++;
            var body = new { api_name = apiName, token = _opts.Token, @params };
            using var resp = await _http.PostAsJsonAsync(string.Empty, body, JsonOpts, ct);
            resp.EnsureSuccessStatusCode();
            var parsed = await resp.Content.ReadFromJsonAsync<TushareResponse>(JsonOpts, ct)
                ?? throw new InvalidOperationException("Tushare 返回为空。");

            if (parsed.Code != 0)
            {
                var msg = parsed.Message ?? parsed.Msg ?? $"code={parsed.Code}";
                throw new InvalidOperationException($"Tushare 接口 {apiName} 返回错误（code={parsed.Code}）：{msg}");
            }
            if (parsed.Data == null)
                throw new InvalidOperationException("Tushare 返回 data 为空。");

            fields = parsed.Data.Fields ?? Array.Empty<string>();
            var items = parsed.Data.Items ?? Array.Empty<object?[]>();
            total = parsed.Data.Count;
            allItems.AddRange(items);

            _logger.LogInformation(
                "Tushare {Api} page {Page}: {Rows} rows (has_more={More}, reported_total={Total})",
                apiName, page, items.Length, parsed.Data.HasMore, total);

            if (!parsed.Data.HasMore || items.Length == 0) break;
            @params["offset"] = (int)@params["offset"]! + items.Length;
            await Task.Delay(200, ct);
        }

        return new TushareResult(fields, allItems, total);
    }

    /// <summary>Build a field-name -> column-index lookup for a result row.</summary>
    public static Dictionary<string, int> IndexFields(string[] fields)
    {
        var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < fields.Length; i++)
            if (!string.IsNullOrEmpty(fields[i]))
                dict[fields[i]] = i;
        return dict;
    }

    /// <summary>Read a cell from a row by field name; null-safe and JsonElement-aware.</summary>
    public static string? GetCell(object?[]? row, Dictionary<string, int> index, string field)
    {
        if (row == null || !index.TryGetValue(field, out var i) || i < 0 || i >= row.Length)
            return null;
        return CellToString(row[i]);
    }

    public static string? CellToString(object? value)
    {
        if (value == null) return null;
        if (value is JsonElement el)
        {
            return el.ValueKind switch
            {
                JsonValueKind.Null or JsonValueKind.Undefined => null,
                JsonValueKind.String => el.GetString(),
                _ => el.GetRawText()
            };
        }
        return Convert.ToString(value);
    }
}
