using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using QuantFold.Api.Security;
using QuantFold.Api.Services;

namespace QuantFold.Api.Controllers;

/// <summary>
/// Admin console CRUD for Baidu Netdisk share links. All filtering/sorting happens in
/// memory (the collection is small), which keeps behaviour identical on SQLite and SQL Server
/// and avoids SQLite's lack of DateTimeOffset comparison support.
/// </summary>
[ApiController]
[Route("api/admin/netdisk-links")]
[RequirePermission("netdisk.manage")]
public sealed class AdminNetdiskLinksController(AppDbContext db, IHttpClientFactory httpClientFactory) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<NetdiskLinkPageResponse>> GetLinks(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? category = null,
        [FromQuery] string? status = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (sortField, descending) = NormalizeSort(sortBy, sortDir);
        var now = DateTimeOffset.UtcNow;
        var all = await db.BaiduPanLinks.AsNoTracking().ToListAsync(cancellationToken);

        var query = all.AsEnumerable();
        var term = (search ?? string.Empty).Trim();
        if (term.Length > 0)
            query = query.Where(x =>
                x.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Category.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ShareUrl.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (x.Description ?? string.Empty).Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (x.Remark ?? string.Empty).Contains(term, StringComparison.OrdinalIgnoreCase));

        var categoryFilter = (category ?? string.Empty).Trim();
        if (categoryFilter.Length > 0)
            query = query.Where(x => string.Equals(x.Category, categoryFilter, StringComparison.OrdinalIgnoreCase));

        switch ((status ?? string.Empty).Trim().ToLowerInvariant())
        {
            case "enabled":
                query = query.Where(x => IsAvailable(x, now));
                break;
            case "disabled":
                query = query.Where(x => !x.IsEnabled);
                break;
            case "expired":
                query = query.Where(x => IsExpired(x, now));
                break;
            case "full":
                query = query.Where(IsFull);
                break;
            case "invalid":
                query = query.Where(x => x.IsInvalid);
                break;
        }

        var filtered = ApplyOrder(query.ToList(), sortField, descending);
        var items = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => ToResponse(x, now))
            .ToArray();

        var categories = all.GroupBy(x => x.Category, StringComparer.OrdinalIgnoreCase)
            .Select(group => new NetdiskCategoryStat(group.Key, group.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Category, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var stats = new NetdiskStatsResponse(
            all.Count,
            all.Count(x => IsAvailable(x, now)),
            all.Count(x => !x.IsEnabled),
            all.Count(x => IsExpired(x, now)),
            all.Sum(x => x.VisitCount),
            all.Count(IsFull),
            all.Count(x => x.IsInvalid),
            categories.Length);

        return Ok(new NetdiskLinkPageResponse(
            items, filtered.Count, page, pageSize, sortField, descending ? "desc" : "asc", stats, categories));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NetdiskLinkResponse>> GetLink(int id, CancellationToken cancellationToken)
    {
        var link = await db.BaiduPanLinks.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        return link is null ? NotFound(new { message = "链接不存在。" }) : Ok(ToResponse(link, DateTimeOffset.UtcNow));
    }

    [HttpPost]
    public async Task<ActionResult<NetdiskLinkResponse>> CreateLink(
        [FromBody] SaveNetdiskLinkRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (!TryBuild(request, out var fields, out var error))
            return BadRequest(new { message = error });

        var now = DateTimeOffset.UtcNow;
        var link = new BaiduPanLink
        {
            Title = fields.Title,
            Category = fields.Category,
            ShareUrl = fields.ShareUrl,
            ExtractCode = fields.ExtractCode,
            Description = fields.Description,
            FileSize = fields.FileSize,
            IsEnabled = fields.IsEnabled,
            SortOrder = fields.SortOrder,
            ExpireAtUtc = fields.ExpireAtUtc,
            Remark = fields.Remark,
            VisitLimit = fields.VisitLimit,
            VisitCount = 0,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            CreatedByEmail = User.FindFirstValue(ClaimTypes.Email)
        };
        db.BaiduPanLinks.Add(link);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(link, now));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<NetdiskLinkResponse>> UpdateLink(
        int id,
        [FromBody] SaveNetdiskLinkRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (!TryBuild(request, out var fields, out var error))
            return BadRequest(new { message = error });

        var link = await db.BaiduPanLinks.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (link is null)
            return NotFound(new { message = "链接不存在。" });

        // A stored check result only applies to the exact URL/code it was obtained for.
        var linkChanged = !string.Equals(link.ShareUrl, fields.ShareUrl, StringComparison.Ordinal)
            || !string.Equals(link.ExtractCode ?? string.Empty, fields.ExtractCode ?? string.Empty, StringComparison.Ordinal);
        if (linkChanged)
        {
            link.IsInvalid = false;
            link.CheckStatus = null;
            link.CheckMessage = null;
            link.CheckHttpStatus = null;
            link.LastCheckedAtUtc = null;
        }

        link.Title = fields.Title;
        link.Category = fields.Category;
        link.ShareUrl = fields.ShareUrl;
        link.ExtractCode = fields.ExtractCode;
        link.Description = fields.Description;
        link.FileSize = fields.FileSize;
        link.IsEnabled = fields.IsEnabled;
        link.SortOrder = fields.SortOrder;
        link.ExpireAtUtc = fields.ExpireAtUtc;
        link.Remark = fields.Remark;
        link.VisitLimit = fields.VisitLimit;
        link.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(link, DateTimeOffset.UtcNow));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteLink(int id, CancellationToken cancellationToken = default)
    {
        var link = await db.BaiduPanLinks.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (link is null)
            return NotFound(new { message = "链接不存在。" });
        db.BaiduPanLinks.Remove(link);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    /// <summary>Switches a link on/off. When the body is omitted the current state is toggled.</summary>
    [HttpPost("{id:int}/toggle")]
    public async Task<ActionResult<NetdiskLinkResponse>> ToggleLink(
        int id,
        [FromBody] ToggleNetdiskLinkRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        var link = await db.BaiduPanLinks.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (link is null)
            return NotFound(new { message = "链接不存在。" });
        link.IsEnabled = request?.IsEnabled ?? !link.IsEnabled;
        link.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(link, DateTimeOffset.UtcNow));
    }

    /// <summary>Returns just the share link and (when present) its extraction code. No counters involved.</summary>
    [HttpPost("{id:int}/copy")]
    public async Task<ActionResult<NetdiskCopyResponse>> CopyLink(int id, CancellationToken cancellationToken = default)
    {
        var link = await db.BaiduPanLinks.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (link is null)
            return NotFound(new { message = "链接不存在。" });

        var shareLink = BaiduPanLinkFormatter.BuildShareLink(link.ShareUrl, link.ExtractCode);
        var text = string.IsNullOrWhiteSpace(link.ExtractCode)
            ? shareLink
            : $"{shareLink}\n提取码: {link.ExtractCode}";
        return Ok(new NetdiskCopyResponse(link.Id, shareLink, link.ExtractCode, text));
    }

    /// <summary>
    /// Records one visit (opening the share link) and returns the URL to open. Visits are
    /// rejected once the link is disabled, expired or its configured visit quota is reached.
    /// </summary>
    [HttpPost("{id:int}/visit")]
    public async Task<ActionResult<NetdiskVisitResponse>> VisitLink(int id, CancellationToken cancellationToken = default)
    {
        var link = await db.BaiduPanLinks.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (link is null)
            return NotFound(new { message = "链接不存在。" });
        var now = DateTimeOffset.UtcNow;
        if (!link.IsEnabled)
            return BadRequest(new { message = "该链接已停用，无法访问。" });
        if (link.IsInvalid)
            return BadRequest(new { message = "该链接检测结果为已失效，请先重新检测确认后再访问。" });
        if (IsExpired(link, now))
            return BadRequest(new { message = "该链接已过期，无法访问。" });
        if (IsFull(link))
            return BadRequest(new { message = "该链接已达到访问人数上限，无法访问。" });

        link.VisitCount++;
        link.LastVisitedAtUtc = now;
        await db.SaveChangesAsync(cancellationToken);

        var shareLink = BaiduPanLinkFormatter.BuildShareLink(link.ShareUrl, link.ExtractCode);
        return Ok(new NetdiskVisitResponse(link.Id, shareLink, link.ExtractCode,
            link.VisitCount, link.VisitLimit, IsFull(link)));
    }

    /// <summary>
    /// Manually checks whether the share link can still be opened on Baidu's side and stores
    /// the result (IsInvalid / CheckStatus / CheckMessage / LastCheckedAtUtc). Never counted as a visit.
    /// </summary>
    [HttpPost("{id:int}/check")]
    public async Task<ActionResult<NetdiskCheckResponse>> CheckLink(int id, CancellationToken cancellationToken = default)
    {
        var link = await db.BaiduPanLinks.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (link is null)
            return NotFound(new { message = "链接不存在。" });

        var result = await NetdiskLinkChecker.CheckAsync(
            httpClientFactory, link.ShareUrl, link.ExtractCode, cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var disabled = ApplyCheckResult(link, result, now);
        await db.SaveChangesAsync(cancellationToken);

        var message = result.Message.Length > 500 ? result.Message[..500] : result.Message;
        return Ok(new NetdiskCheckResponse(link.Id, link.IsInvalid, result.Status,
            message, result.HttpStatus, result.FinalUrl, FormatDate(now), IsAvailable(link, now), disabled));
    }

    /// <summary>
    /// Checks every share link (including already-invalid ones, which may have recovered) with
    /// bounded concurrency, stores each result, and auto-disables links detected as invalid.
    /// Never counts as a visit. Returns a summary plus per-link details.
    /// </summary>
    [HttpPost("check-all")]
    public async Task<ActionResult<NetdiskCheckAllResponse>> CheckAllLinks(CancellationToken cancellationToken = default)
    {
        var links = await db.BaiduPanLinks.AsNoTracking()
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
        if (links.Count == 0)
            return Ok(new NetdiskCheckAllResponse(0, 0, 0, 0, 0, []));

        // Bounded concurrency: avoid hammering Baidu and keep server resources predictable.
        using var gate = new SemaphoreSlim(4, 4);
        var checkedResults = new NetdiskCheckResult[links.Count];
        await Task.WhenAll(links.Select(async (link, index) =>
        {
            await gate.WaitAsync(cancellationToken);
            try
            {
                checkedResults[index] = await NetdiskLinkChecker.CheckAsync(
                    httpClientFactory, link.ShareUrl, link.ExtractCode, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception error)
            {
                checkedResults[index] = new NetdiskCheckResult("unknown", TrimForMessage(error.Message), null, null);
            }
            finally
            {
                gate.Release();
            }
        }));

        // Apply all results to tracked entities in one pass.
        var now = DateTimeOffset.UtcNow;
        var details = new List<NetdiskCheckItemResult>();
        var disabledCount = 0;
        for (var i = 0; i < links.Count; i++)
        {
            var result = checkedResults[i];
            if (result is null) continue;
            var tracked = await db.BaiduPanLinks.SingleOrDefaultAsync(x => x.Id == links[i].Id, cancellationToken);
            if (tracked is null) continue;
            var disabled = ApplyCheckResult(tracked, result, now);
            if (disabled) disabledCount++;
            details.Add(new NetdiskCheckItemResult(links[i].Id, links[i].Title, result.Status, result.Message, disabled));
        }
        await db.SaveChangesAsync(cancellationToken);

        var valid = details.Count(x => x.Status == "valid");
        var invalid = details.Count(x => x.Status == "invalid");
        var unknown = details.Count(x => x.Status == "unknown");
        return Ok(new NetdiskCheckAllResponse(details.Count, valid, invalid, unknown, disabledCount, details));
    }

    /// <summary>Applies a check result to a tracked link. Returns true if the link was auto-disabled.</summary>
    private static bool ApplyCheckResult(BaiduPanLink link, NetdiskCheckResult result, DateTimeOffset now)
    {
        var wasEnabled = link.IsEnabled;
        link.IsInvalid = result.Status == "invalid";
        link.CheckStatus = result.Status;
        link.CheckMessage = result.Message.Length > 500 ? result.Message[..500] : result.Message;
        link.CheckHttpStatus = result.HttpStatus;
        link.LastCheckedAtUtc = now;
        // Auto-disable links detected as invalid so visitors never hit a dead share.
        if (link.IsInvalid && link.IsEnabled)
        {
            link.IsEnabled = false;
            link.UpdatedAtUtc = now;
            return wasEnabled;
        }
        return false;
    }

    private static string TrimForMessage(string text)
    {
        var clean = text.ReplaceLineEndings(" ").Trim();
        return clean.Length > 200 ? clean[..200] : clean;
    }

    private static (string Field, bool Descending) NormalizeSort(string? sortBy, string? sortDir)
    {
        var field = (sortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "title" => "title",
            "category" => "category",
            "status" => "status",
            "order" => "order",
            "visits" => "visits",
            "expire" => "expire",
            "check" => "check",
            "created" => "created",
            "time" or "" => "time",
            _ => "time"
        };
        var descending = (sortDir ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "asc" => false,
            "desc" => true,
            _ => field is "time" or "created" or "visits" or "expire" or "check"
        };
        return (field, descending);
    }

    private static List<BaiduPanLink> ApplyOrder(List<BaiduPanLink> rows, string field, bool descending)
    {
        IOrderedEnumerable<BaiduPanLink> ordered = field switch
        {
            "title" => descending ? rows.OrderByDescending(x => x.Title, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(x => x.Title, StringComparer.OrdinalIgnoreCase),
            "category" => descending ? rows.OrderByDescending(x => x.Category, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(x => x.Category, StringComparer.OrdinalIgnoreCase),
            "status" => descending ? rows.OrderByDescending(x => x.IsEnabled) : rows.OrderBy(x => x.IsEnabled),
            "order" => descending ? rows.OrderByDescending(x => x.SortOrder) : rows.OrderBy(x => x.SortOrder),
            "visits" => descending ? rows.OrderByDescending(x => x.VisitCount) : rows.OrderBy(x => x.VisitCount),
            "expire" => descending ? rows.OrderByDescending(x => x.ExpireAtUtc ?? DateTimeOffset.MaxValue) : rows.OrderBy(x => x.ExpireAtUtc ?? DateTimeOffset.MaxValue),
            "check" => descending ? rows.OrderByDescending(x => x.LastCheckedAtUtc ?? DateTimeOffset.MinValue) : rows.OrderBy(x => x.LastCheckedAtUtc ?? DateTimeOffset.MinValue),
            "created" => descending ? rows.OrderByDescending(x => x.CreatedAtUtc) : rows.OrderBy(x => x.CreatedAtUtc),
            _ => descending ? rows.OrderByDescending(x => x.UpdatedAtUtc) : rows.OrderBy(x => x.UpdatedAtUtc)
        };
        return (descending ? ordered.ThenByDescending(x => x.Id) : ordered.ThenBy(x => x.Id)).ToList();
    }

    private static bool IsExpired(BaiduPanLink link, DateTimeOffset now)
        => link.ExpireAtUtc.HasValue && link.ExpireAtUtc.Value <= now;

    private static bool IsFull(BaiduPanLink link)
        => link.VisitLimit > 0 && link.VisitCount >= link.VisitLimit;

    private static bool IsAvailable(BaiduPanLink link, DateTimeOffset now)
        => link.IsEnabled && !link.IsInvalid && !IsExpired(link, now) && !IsFull(link);

    private static bool TryBuild(SaveNetdiskLinkRequest? request, out LinkFields fields, out string error)
    {
        fields = default;
        error = string.Empty;
        if (request is null)
        {
            error = "请求参数有误，请检查后重试。";
            return false;
        }

        var title = (request.Title ?? string.Empty).Trim();
        if (title.Length is < 1 or > 200)
        {
            error = "标题不能为空且最长 200 个字符。";
            return false;
        }

        if (!BaiduPanLinkFormatter.TryNormalize(request.ShareUrl, out var url, out var embeddedCode, out error))
            return false;

        var code = (request.ExtractCode ?? string.Empty).Trim();
        if (code.Length == 0) code = embeddedCode ?? string.Empty;
        if (code.Length > 16 || (code.Length > 0 && !code.All(char.IsAsciiLetterOrDigit)))
        {
            error = "提取码只能是 16 位以内的字母或数字。";
            return false;
        }

        var category = (request.Category ?? string.Empty).Trim();
        if (category.Length == 0) category = "未分类";
        if (category.Length > 64)
        {
            error = "分类最长 64 个字符。";
            return false;
        }

        var description = TrimTo(request.Description, 1000, "描述", out error);
        if (error.Length > 0) return false;
        var remark = TrimTo(request.Remark, 1000, "备注", out error);
        if (error.Length > 0) return false;
        var fileSize = TrimTo(request.FileSize, 64, "文件大小", out error);
        if (error.Length > 0) return false;

        if (request.VisitLimit is < 0 or > 1000000)
        {
            error = "访问人数上限须在 0–1000000 之间，0 表示不限制。";
            return false;
        }

        DateTimeOffset? expireAt = null;
        var rawExpire = (request.ExpireAtUtc ?? string.Empty).Trim();
        if (rawExpire.Length > 0)
        {
            if (!DateTimeOffset.TryParse(rawExpire, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
            {
                error = "过期时间格式不正确，请使用 ISO 日期时间。";
                return false;
            }
            expireAt = parsed.ToUniversalTime();
        }

        fields = new LinkFields(
            title, category, url, code.Length == 0 ? null : code.ToLowerInvariant(),
            description, fileSize, request.IsEnabled, Math.Clamp(request.SortOrder, -100000, 100000),
            expireAt, request.VisitLimit, remark);
        return true;
    }

    private static string? TrimTo(string? value, int max, string label, out string error)
    {
        error = string.Empty;
        var text = (value ?? string.Empty).Trim();
        if (text.Length > max)
        {
            error = $"{label}最长 {max} 个字符。";
            return null;
        }
        return text.Length == 0 ? null : text;
    }

    private static NetdiskLinkResponse ToResponse(BaiduPanLink link, DateTimeOffset now) => new(
        link.Id,
        link.Title,
        link.Category,
        link.ShareUrl,
        BaiduPanLinkFormatter.BuildShareLink(link.ShareUrl, link.ExtractCode),
        link.ExtractCode,
        link.Description,
        link.FileSize,
        link.IsEnabled,
        IsExpired(link, now),
        IsFull(link),
        IsAvailable(link, now),
        link.SortOrder,
        FormatDate(link.ExpireAtUtc),
        link.VisitLimit,
        link.VisitCount,
        FormatDate(link.LastVisitedAtUtc),
        link.IsInvalid,
        link.CheckStatus,
        link.CheckMessage,
        link.CheckHttpStatus,
        FormatDate(link.LastCheckedAtUtc),
        link.Remark,
        FormatDate(link.CreatedAtUtc),
        FormatDate(link.UpdatedAtUtc),
        link.CreatedByEmail);

    private static string? FormatDate(DateTimeOffset? value)
        => value?.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);

    private readonly record struct LinkFields(
        string Title, string Category, string ShareUrl, string? ExtractCode,
        string? Description, string? FileSize, bool IsEnabled, int SortOrder,
        DateTimeOffset? ExpireAtUtc, int VisitLimit, string? Remark);
}

/// <summary>Parses and normalizes pan.baidu.com share links and appends the extraction code.</summary>
internal static class BaiduPanLinkFormatter
{
    public static bool TryNormalize(string? raw, out string normalized, out string? embeddedCode, out string error)
    {
        normalized = string.Empty;
        embeddedCode = null;
        error = string.Empty;
        var text = (raw ?? string.Empty).Trim();
        if (text.Length == 0)
        {
            error = "分享链接不能为空。";
            return false;
        }
        if (text.Length > 1000)
        {
            error = "分享链接最长 1000 个字符。";
            return false;
        }
        if (!text.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            && !text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            text = "https://" + text;
        if (!Uri.TryCreate(text, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            error = "分享链接格式不正确。";
            return false;
        }

        var host = uri.Host.TrimEnd('.').ToLowerInvariant();
        if (!AllowedHosts().Contains(host, StringComparer.OrdinalIgnoreCase))
        {
            error = "只支持 pan.baidu.com / yun.baidu.com 的分享链接。";
            return false;
        }
        var path = uri.AbsolutePath;
        var hasSurl = uri.Query.Contains("surl=", StringComparison.OrdinalIgnoreCase);
        if (!path.Contains("/s/", StringComparison.OrdinalIgnoreCase)
            && !path.Contains("/share/", StringComparison.OrdinalIgnoreCase)
            && !hasSurl)
        {
            error = "链接格式不正确，应为 https://pan.baidu.com/s/xxxx 形式。";
            return false;
        }

        var kept = new List<string>();
        foreach (var part in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = part.IndexOf('=');
            var key = (separator < 0 ? part : part[..separator]).ToLowerInvariant();
            var value = separator < 0 ? string.Empty : part[(separator + 1)..];
            if (key is "pwd" or "password" or "passcode")
            {
                var decoded = Uri.UnescapeDataString(value.Replace("+", " ")).Trim();
                if (decoded.Length is > 0 and <= 16) embeddedCode = decoded;
                continue;
            }
            kept.Add(part);
        }

        var canonical = uri.GetLeftPart(UriPartial.Path);
        if (kept.Count > 0) canonical += "?" + string.Join("&", kept);
        normalized = canonical;
        if (embeddedCode is not null && !embeddedCode.All(char.IsAsciiLetterOrDigit))
        {
            error = "链接中的提取码只能包含字母或数字。";
            return false;
        }
        return true;
    }

    public static string BuildShareLink(string shareUrl, string? extractCode)
    {
        if (string.IsNullOrWhiteSpace(extractCode)) return shareUrl;
        var separator = shareUrl.Contains('?') ? "&" : "?";
        return $"{shareUrl}{separator}pwd={Uri.EscapeDataString(extractCode)}";
    }

    private static IEnumerable<string> AllowedHosts() => ["pan.baidu.com", "yun.baidu.com"];
}

public sealed record SaveNetdiskLinkRequest(
    string? Title,
    string? Category,
    string? ShareUrl,
    string? ExtractCode,
    string? Description,
    string? FileSize,
    bool IsEnabled,
    int SortOrder,
    string? ExpireAtUtc,
    int VisitLimit,
    string? Remark);

public sealed record ToggleNetdiskLinkRequest(bool? IsEnabled);

public sealed record NetdiskLinkResponse(
    int Id, string Title, string Category, string ShareUrl, string ShareLink,
    string? ExtractCode, string? Description, string? FileSize, bool IsEnabled,
    bool IsExpired, bool IsFull, bool IsAvailable, int SortOrder, string? ExpireAtUtc,
    int VisitLimit, int VisitCount, string? LastVisitedAtUtc,
    bool IsInvalid, string? CheckStatus, string? CheckMessage, int? CheckHttpStatus,
    string? LastCheckedAtUtc, string? Remark,
    string? CreatedAtUtc, string? UpdatedAtUtc, string? CreatedByEmail);

public sealed record NetdiskCopyResponse(
    int Id, string ShareLink, string? ExtractCode, string Text);

public sealed record NetdiskVisitResponse(
    int Id, string ShareLink, string? ExtractCode, int VisitCount, int VisitLimit, bool IsFull);

public sealed record NetdiskCheckResponse(
    int Id, bool IsInvalid, string CheckStatus, string CheckMessage,
    int? HttpStatus, string? FinalUrl, string? CheckedAtUtc, bool IsAvailable, bool Disabled = false);

public sealed record NetdiskCheckItemResult(
    int Id, string Title, string Status, string Message, bool Disabled);

public sealed record NetdiskCheckAllResponse(
    int Total, int Valid, int Invalid, int Unknown, int Disabled,
    IReadOnlyList<NetdiskCheckItemResult> Results);

public sealed record NetdiskCategoryStat(string Category, int Count);

public sealed record NetdiskStatsResponse(
    int Total, int Enabled, int Disabled, int Expired, int TotalVisits, int FullCount,
    int InvalidCount, int CategoryCount);

public sealed record NetdiskLinkPageResponse(
    IReadOnlyList<NetdiskLinkResponse> Items,
    int Total,
    int Page,
    int PageSize,
    string SortBy,
    string SortDir,
    NetdiskStatsResponse Stats,
    IReadOnlyList<NetdiskCategoryStat> Categories);
