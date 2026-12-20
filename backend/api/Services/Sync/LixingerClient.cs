using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QuantFold.Api.Services.Sync;

/// <summary>当前生效的理杏仁连接参数。RequestsPerSecond 为调用限流上限，默认 2 次/秒。</summary>
public sealed record LixingerConnection(
    string BaseUrl,
    string Token,
    string Account,
    string Password,
    int TimeoutSeconds,
    int RequestsPerSecond = ApiRateLimiter.DefaultRequestsPerSecond);

/// <summary>理杏仁接口原始响应包络。</summary>
public sealed class LixingerResponse
{
    public int Code { get; set; }
    public string? Message { get; set; }
    public int Total { get; set; }
    public List<JsonElement>? Data { get; set; }
}

/// <summary>cn/company 返回的 A 股公司信息（一行）。</summary>
public sealed record LixingerCompanyRow(
    string StockCode,
    string? Name,
    string? Market,
    string? Exchange,
    string? AreaCode,
    string? FsTableType,
    string? IpoDate,
    bool MutualMarketFlag,
    bool MarginTradingFlag,
    string? MutualMarkets);

public sealed record LixingerQueryResult(int Total, IReadOnlyList<LixingerCompanyRow> Rows);

/// <summary>
/// 理杏仁开放平台 HTTP 客户端。cn/company 为 POST JSON，必填 token + pageIndex，
/// 每页固定 500 行；服务端要求请求头带 Accept-Encoding: gzip，通过
/// AutomaticDecompression 自动处理（HttpClient 工厂已配置）。
/// </summary>
public sealed class LixingerClient
{
    public const string DefaultBaseUrl = "https://open.lixinger.com/api";
    public const int DefaultTimeoutSeconds = 60;
    public const int PageSize = 500;

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;
    private readonly ILogger<LixingerClient> _logger;
    private readonly ApiRateLimiter _rateLimiter;

    public LixingerClient(HttpClient http, ILogger<LixingerClient> logger, ApiRateLimiter rateLimiter)
    {
        _http = http;
        _logger = logger;
        _rateLimiter = rateLimiter;
    }

    /// <summary>拉取单页；pageIndex 从 0 开始。</summary>
    public async Task<LixingerQueryResult> QueryCompanyPageAsync(
        LixingerConnection connection,
        int pageIndex,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(connection.Token))
            throw new InvalidOperationException("理杏仁 Token 未配置。请在管理后台「Token 管理」中填写 Lixinger Token 后重试。");

        var endpoint = connection.BaseUrl.TrimEnd('/') + "/cn/company";
        var body = new Dictionary<string, object?>
        {
            ["token"] = connection.Token,
            ["pageIndex"] = pageIndex
        };
        var timeout = connection.TimeoutSeconds > 0 ? connection.TimeoutSeconds : DefaultTimeoutSeconds;
        var watch = Stopwatch.StartNew();

        LixingerResponse parsed;
        try
        {
            // 进程级限速：把并发同步任务对理杏仁的请求压到配置速率以内。
            await _rateLimiter.AcquireAsync(ApiRateLimiter.Lixinger, connection.RequestsPerSecond, ct);
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeout));
            using var resp = await _http.PostAsJsonAsync(endpoint, body, JsonOpts, timeoutCts.Token);
            resp.EnsureSuccessStatusCode();
            parsed = await resp.Content.ReadFromJsonAsync<LixingerResponse>(JsonOpts, timeoutCts.Token)
                ?? throw new InvalidOperationException("理杏仁接口返回为空。");
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new InvalidOperationException($"理杏仁请求超时（{timeout}s），接口地址：{endpoint}");
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"无法连接理杏仁接口 {endpoint}：{ex.Message}");
        }

        watch.Stop();
        if (parsed.Code != 1)
            throw new InvalidOperationException(
                $"理杏仁接口返回错误（code={parsed.Code}）：{parsed.Message ?? "未知错误"}");

        var rows = new List<LixingerCompanyRow>();
        foreach (var element in parsed.Data ?? new List<JsonElement>())
            rows.Add(ParseRow(element));

        if (pageIndex == 0)
            _logger.LogInformation("Lixinger cn/company total={Total} firstPage={Rows} elapsed={Ms}ms",
                parsed.Total, rows.Count, watch.ElapsedMilliseconds);

        return new LixingerQueryResult(parsed.Total, rows);
    }

    /// <summary>
    /// 通用 POST 查询：向指定路径发送 JSON body（自动注入 token），返回原始行集合。
    /// 用于 cn/company 之外的美股指数系列接口，各 Job 自行解析字段。
    /// </summary>
    public async Task<(int Total, IReadOnlyList<JsonElement> Rows)> QueryAsync(
        LixingerConnection connection,
        string path,
        IReadOnlyDictionary<string, object?> parameters,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(connection.Token))
            throw new InvalidOperationException("理杏仁 Token 未配置。请在管理后台「Token 管理」中填写 Lixinger Token 后重试。");

        var endpoint = connection.BaseUrl.TrimEnd('/') + "/" + path.TrimStart('/');
        var body = new Dictionary<string, object?>(parameters)
        {
            ["token"] = connection.Token
        };
        var timeout = connection.TimeoutSeconds > 0 ? connection.TimeoutSeconds : DefaultTimeoutSeconds;
        var watch = Stopwatch.StartNew();

        LixingerResponse parsed;
        try
        {
            // 进程级限速：把并发同步任务对理杏仁的请求压到配置速率以内。
            await _rateLimiter.AcquireAsync(ApiRateLimiter.Lixinger, connection.RequestsPerSecond, ct);
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeout));
            using var resp = await _http.PostAsJsonAsync(endpoint, body, JsonOpts, timeoutCts.Token);
            resp.EnsureSuccessStatusCode();
            parsed = await resp.Content.ReadFromJsonAsync<LixingerResponse>(JsonOpts, timeoutCts.Token)
                ?? throw new InvalidOperationException("理杏仁接口返回为空。");
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new InvalidOperationException($"理杏仁请求超时（{timeout}s），接口地址：{endpoint}");
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"无法连接理杏仁接口 {endpoint}：{ex.Message}");
        }

        watch.Stop();
        if (parsed.Code != 1)
            throw new InvalidOperationException(
                $"理杏仁接口 {path} 返回错误（code={parsed.Code}）：{parsed.Message ?? "未知错误"}");

        var rows = parsed.Data ?? new List<JsonElement>();
        _logger.LogInformation("Lixinger {Path} total={Total} rows={Rows} elapsed={Ms}ms",
            path, parsed.Total, rows.Count, watch.ElapsedMilliseconds);
        return (parsed.Total, rows);
    }

    /// <summary>拉取全部页并合并（按 total 与空页判断结束）。</summary>
    public async Task<IReadOnlyList<LixingerCompanyRow>> QueryAllCompaniesAsync(
        LixingerConnection connection,
        Func<int, int, Task>? onPage = null,
        CancellationToken ct = default)
    {
        var all = new List<LixingerCompanyRow>();
        var pageIndex = 0;
        while (true)
        {
            var result = await QueryCompanyPageAsync(connection, pageIndex, ct);
            if (result.Rows.Count == 0) break;
            all.AddRange(result.Rows);
            pageIndex++;
            if (onPage != null) await onPage(pageIndex, result.Rows.Count);
            if (all.Count >= result.Total) break;
        }
        return all;
    }

    private static LixingerCompanyRow ParseRow(JsonElement e)
    {
        string? Str(string name)
            => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        bool Flag(string name)
            => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

        string? mutualMarkets = null;
        if (e.TryGetProperty("mutualMarkets", out var mm) && mm.ValueKind == JsonValueKind.Array)
            mutualMarkets = JsonSerializer.Serialize(mm.EnumerateArray()
                .Where(x => x.ValueKind == JsonValueKind.String)
                .Select(x => x.GetString())
                .Where(x => !string.IsNullOrEmpty(x))
                .ToArray());

        return new LixingerCompanyRow(
            StockCode: Str("stockCode") ?? string.Empty,
            Name: Str("name"),
            Market: Str("market"),
            Exchange: Str("exchange"),
            AreaCode: Str("areaCode"),
            FsTableType: Str("fsTableType"),
            IpoDate: Str("ipoDate"),
            MutualMarketFlag: Flag("mutualMarketFlag"),
            MarginTradingFlag: Flag("marginTradingAndSecuritiesLendingFlag"),
            MutualMarkets: mutualMarkets);
    }
}
