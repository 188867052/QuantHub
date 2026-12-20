using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QuantFold.Api.Services.Sync;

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
/// Every HTTP request is reported to <see cref="TushareCallRecorder"/> because Tushare
/// meters per-minute / per-day call quotas.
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
    private readonly TushareCallRecorder _recorder;
    private readonly ILogger<TushareClient> _logger;
    private readonly ApiRateLimiter _rateLimiter;

    public TushareClient(
        HttpClient http,
        TushareCallRecorder recorder,
        ILogger<TushareClient> logger,
        ApiRateLimiter rateLimiter)
    {
        _http = http;
        _recorder = recorder;
        _logger = logger;
        _rateLimiter = rateLimiter;
    }

    /// <summary>Fetch every page for an API and return the combined rows.</summary>
    public async Task<TushareResult> QueryAllAsync(
        string apiName,
        IDictionary<string, object?>? extraParams,
        TushareConnection connection,
        CancellationToken ct = default,
        string? source = null)
    {
        if (string.IsNullOrWhiteSpace(connection.Token))
            throw new InvalidOperationException("Tushare token 未配置。请在管理后台「系统变量」页面设置 Tushare.Token（或配置服务器环境变量 Tushare__Token）后重试。");
        if (string.IsNullOrWhiteSpace(connection.BaseUrl))
            throw new InvalidOperationException("Tushare 接口地址未配置。请在管理后台「系统变量」页面设置 Tushare.BaseUrl 后重试。");

        var endpoint = connection.BaseUrl.TrimEnd('/') + "/";
        var timeoutSeconds = connection.TimeoutSeconds > 0 ? connection.TimeoutSeconds : 60;

        var @params = new Dictionary<string, object?>(StringComparer.Ordinal);
        if (extraParams != null)
            foreach (var kv in extraParams)
                if (!string.IsNullOrEmpty(Convert.ToString(kv.Value)))
                    @params[kv.Key] = kv.Value;
        @params["limit"] = connection.PageLimit;
        @params["offset"] = 0;

        var allItems = new List<object?[]>();
        string[] fields = Array.Empty<string>();
        var total = 0;
        var page = 0;

        while (true)
        {
            page++;
            var body = new { api_name = apiName, token = connection.Token, @params };
            TushareResponse parsed;
            var watch = Stopwatch.StartNew();

            // Records a failed request and returns the exception to throw.
            async Task<InvalidOperationException> FailAsync(string message)
            {
                watch.Stop();
                await _recorder.RecordAsync(apiName, false, 0, watch.ElapsedMilliseconds, message, source, CancellationToken.None);
                return new InvalidOperationException(message);
            }

            try
            {
                // 进程级限速：把并发同步任务对 Tushare 的请求压到配置速率以内。
                await _rateLimiter.AcquireAsync(ApiRateLimiter.Tushare, connection.RequestsPerSecond, ct);
                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
                using var resp = await _http.PostAsJsonAsync(endpoint, body, JsonOpts, timeoutCts.Token);
                resp.EnsureSuccessStatusCode();
                parsed = await resp.Content.ReadFromJsonAsync<TushareResponse>(JsonOpts, timeoutCts.Token)
                    ?? throw new InvalidOperationException("Tushare 返回为空。");
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                throw await FailAsync($"Tushare 请求超时（{timeoutSeconds}s），接口地址：{endpoint}");
            }
            catch (HttpRequestException ex)
            {
                throw await FailAsync($"无法连接 Tushare 接口 {endpoint}：{ex.Message}");
            }

            if (parsed.Code != 0)
            {
                var msg = parsed.Message ?? parsed.Msg ?? $"code={parsed.Code}";
                throw await FailAsync($"Tushare 接口 {apiName} 返回错误（code={parsed.Code}）：{msg}");
            }
            if (parsed.Data == null)
                throw await FailAsync("Tushare 返回 data 为空。");

            fields = parsed.Data.Fields ?? Array.Empty<string>();
            var items = parsed.Data.Items ?? Array.Empty<object?[]>();
            total = parsed.Data.Count;
            allItems.AddRange(items);

            watch.Stop();
            await _recorder.RecordAsync(apiName, true, items.Length, watch.ElapsedMilliseconds, null, source, CancellationToken.None);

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
