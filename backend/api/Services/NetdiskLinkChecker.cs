using QuantFold.Api.Controllers;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services;

/// <summary>Result of a manual reachability check against a Baidu Netdisk share page.</summary>
public sealed record NetdiskCheckResult(
    LinkCheckStatus Status,
    string Message,
    int? HttpStatus,
    string? FinalUrl);

/// <summary>
/// Opens a share link from the server and classifies it as valid / invalid / unknown.
/// Baidu returns HTTP 404 with a "页面不存在" page for cancelled or non-existent shares,
/// and redirects to /share/init ("请输入提取码") for live shares that require an extraction code.
/// Anything ambiguous (anti-bot pages, 5xx, timeouts) is reported as unknown rather than
/// silently marking a link as broken.
/// </summary>
public static class NetdiskLinkChecker
{
    public const string ClientName = "netdisk-check";

    private const string UserAgent =
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

    // Phrases Baidu puts on the error page when a share is cancelled, expired or missing.
    private static readonly string[] InvalidPhrases =
    [
        "页面不存在", "你所访问的页面", "链接不存在", "分享的文件已经被取消", "分享文件已取消",
        "该分享已失效", "链接已失效", "分享已过期", "分享已取消", "文件已失效", "啊哦，链接错误", "链接错误"
    ];

    // Anti-bot / captcha pages are not evidence of a broken link.
    private static readonly string[] CaptchaPhrases = ["百度安全验证", "安全验证", "请完成验证", "访问验证"];

    private static readonly string[] ValidPhrases = ["请输入提取码", "提取文件", "分享文件", "文件列表", "百度网盘"];

    public static async Task<NetdiskCheckResult> CheckAsync(
        IHttpClientFactory factory, string shareUrl, string? extractCode, CancellationToken cancellationToken)
    {
        var client = factory.CreateClient(ClientName);
        var url = BaiduPanLinkFormatter.BuildShareLink(shareUrl, extractCode);
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd(UserAgent);
        request.Headers.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");

        try
        {
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellationToken);
            var status = (int)response.StatusCode;
            var finalUrl = response.RequestMessage?.RequestUri?.ToString();
            var html = await response.Content.ReadAsStringAsync(cancellationToken);
            if (html.Length > 400_000) html = html[..400_000];

            var invalidPhrase = InvalidPhrases.FirstOrDefault(p => html.Contains(p, StringComparison.OrdinalIgnoreCase));
            if (status is 404 or 410 || invalidPhrase is not null)
                return new NetdiskCheckResult(LinkCheckStatus.invalid,
                    invalidPhrase is not null ? $"链接已失效：{invalidPhrase}" : $"链接已失效（HTTP {status}）",
                    status, finalUrl);

            if (CaptchaPhrases.Any(p => html.Contains(p, StringComparison.OrdinalIgnoreCase)) || status is 403 or 429)
                return new NetdiskCheckResult(LinkCheckStatus.unknown, $"触发百度访问验证（HTTP {status}），无法自动判定，请手动打开确认", status, finalUrl);

            if (status >= 500)
                return new NetdiskCheckResult(LinkCheckStatus.unknown, $"百度网盘暂时不可用（HTTP {status}），请稍后重试", status, finalUrl);

            if (status == 200 && (finalUrl?.Contains("/share/init", StringComparison.OrdinalIgnoreCase) == true
                    || html.Contains("请输入提取码", StringComparison.OrdinalIgnoreCase)))
                return new NetdiskCheckResult(LinkCheckStatus.valid,
                    string.IsNullOrWhiteSpace(extractCode) ? "链接可打开" : $"链接可打开（需要提取码 {extractCode}）",
                    status, finalUrl);

            if (status == 200 && ValidPhrases.Any(p => html.Contains(p, StringComparison.OrdinalIgnoreCase)))
                return new NetdiskCheckResult(LinkCheckStatus.valid, "链接可打开", status, finalUrl);

            return new NetdiskCheckResult(LinkCheckStatus.unknown, $"无法确定链接状态（HTTP {status}），请手动打开确认", status, finalUrl);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new NetdiskCheckResult(LinkCheckStatus.unknown, "检测超时，百度网盘未在限定时间内响应", null, null);
        }
        catch (HttpRequestException error)
        {
            return new NetdiskCheckResult(LinkCheckStatus.unknown, $"检测请求失败：{Trim(error.Message)}", null, null);
        }
    }

    private static string Trim(string text)
    {
        var clean = text.ReplaceLineEndings(" ").Trim();
        return clean.Length > 120 ? clean[..120] : clean;
    }
}
