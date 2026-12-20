using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using QuantFold.Api.Security;
using QuantFold.Api.Services;

namespace QuantFold.Api.Controllers;

/// <summary>
/// Admin console CRUD for Baidu Netdisk share links. All filtering/sorting happens in
/// memory (the collection is small), which avoids SQLite's lack of DateTimeOffset
/// comparison support.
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
        [FromQuery] string? offerId = null,
        [FromQuery] string? status = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var (sortField, descending) = NormalizeSort(sortBy, sortDir);
        var now = DateTimeOffset.UtcNow;
        var all = await db.BaiduPanLinks.AsNoTracking().ToListAsync(cancellationToken);
        var offerNames = await LoadOfferNamesAsync(cancellationToken);
        string NameOf(BaiduPanLink link)
            => link.OfferId is not null && offerNames.TryGetValue(link.OfferId, out var offer) ? offer : "未关联商品";

        var query = all.AsEnumerable();
        var term = search.SearchTerm();
        if (term.Length > 0)
            query = query.Where(x =>
                x.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Category.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ShareUrl.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (x.OfferId ?? string.Empty).Contains(term, StringComparison.OrdinalIgnoreCase) ||
                NameOf(x).Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (x.Description ?? string.Empty).Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (x.Remark ?? string.Empty).Contains(term, StringComparison.OrdinalIgnoreCase));

        var categoryFilter = (category ?? string.Empty).Trim();
        if (categoryFilter.Length > 0)
            query = query.Where(x => string.Equals(x.Category, categoryFilter, StringComparison.OrdinalIgnoreCase));

        var offerFilter = (offerId ?? string.Empty).Trim();
        if (offerFilter.Length > 0)
            query = query.Where(x => string.Equals(x.OfferId ?? string.Empty, offerFilter, StringComparison.OrdinalIgnoreCase));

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

        var filtered = ApplyOrder(query.ToList(), sortField, descending, offerNames);
        var items = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => ToResponse(x, now, NameOf(x)))
            .ToArray();

        // 商品维度统计：供筛选下拉使用，一个商品可对应多条链接。
        var offers = all
            .GroupBy(x => x.OfferId ?? string.Empty, StringComparer.OrdinalIgnoreCase)
            .Select(group => new NetdiskOfferStat(
                group.Key.Length == 0 ? null : group.Key,
                group.Key.Length == 0 ? "未关联商品" : NameOf(group.First()),
                group.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.OfferName, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var stats = new NetdiskStatsResponse(
            all.Count,
            all.Count(x => IsAvailable(x, now)),
            all.Count(x => !x.IsEnabled),
            all.Count(x => IsExpired(x, now)),
            all.Sum(x => x.VisitCount),
            all.Count(IsFull),
            all.Count(x => x.IsInvalid),
            offers.Length);

        return Ok(new NetdiskLinkPageResponse(
            items, filtered.Count, page, pageSize, sortField, descending ? "desc" : "asc", stats, offers));
    }

    /// <summary>商品下拉选项：网盘链接管理只需选择商品，不要求商品管理权限。</summary>
    [HttpGet("offer-options")]
    public async Task<ActionResult<NetdiskOfferOption[]>> GetOfferOptions(CancellationToken cancellationToken)
    {
        var offers = await db.Offers.AsNoTracking()
            .OrderBy(x => x.Kind == OfferKind.Package ? 0 : 1)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.Id)
            .Select(x => new NetdiskOfferOption(x.Id, x.Name, x.Category, x.Kind.ToString(), x.IsActive))
            .ToListAsync(cancellationToken);
        return Ok(offers.ToArray());
    }

    private async Task<Dictionary<string, string>> LoadOfferNamesAsync(CancellationToken cancellationToken)
    {
        var rows = await db.Offers.AsNoTracking().Select(x => new { x.Id, x.Name }).ToListAsync(cancellationToken);
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows) result[row.Id] = row.Name;
        return result;
    }

    private static readonly string[] CsvHeaders =
    [
        "链接ID", "商品编号", "商品名称", "标题", "分享链接", "提取码",
        "数据起始年", "数据起始月", "数据结束年", "数据结束月",
        "文件大小", "描述", "备注", "启用", "访问上限", "排序值", "过期时间"
    ];

    /// <summary>导出全部网盘链接为 CSV 文件（UTF-8 BOM，可直接用 Excel 打开编辑后再导入）。</summary>
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var links = await db.BaiduPanLinks.AsNoTracking()
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
        var offerNames = await LoadOfferNamesAsync(cancellationToken);

        // 之前先拼完整 CSV 字符串再 JSON 返回，前端还要再复制一份 Blob；
        // 现在服务端直接写文件流，响应体和浏览器内存都少一份拷贝。
        var stream = new MemoryStream();
        try
        {
            using (var writer = new StreamWriter(stream, new UTF8Encoding(true), 4096, leaveOpen: true))
            {
                writer.WriteLine(string.Join(",", CsvHeaders));
                foreach (var link in links)
                {
                    var offerName = link.OfferId is not null && offerNames.TryGetValue(link.OfferId, out var name) ? name : "";
                    writer.WriteLine(string.Join(",", new[]
                    {
                        Csv(link.Id.ToString(CultureInfo.InvariantCulture)),
                        Csv(link.OfferId ?? ""),
                        Csv(offerName),
                        Csv(link.Title),
                        Csv(link.ShareUrl),
                        Csv(link.ExtractCode ?? ""),
                        Csv(link.CoverageStartYear?.ToString(CultureInfo.InvariantCulture) ?? ""),
                        Csv(link.CoverageStartMonth?.ToString(CultureInfo.InvariantCulture) ?? ""),
                        Csv(link.CoverageEndYear?.ToString(CultureInfo.InvariantCulture) ?? ""),
                        Csv(link.CoverageEndMonth?.ToString(CultureInfo.InvariantCulture) ?? ""),
                        Csv(link.FileSize ?? ""),
                        Csv(link.Description ?? ""),
                        Csv(link.Remark ?? ""),
                        Csv(link.IsEnabled ? "是" : "否"),
                        Csv(link.VisitLimit.ToString(CultureInfo.InvariantCulture)),
                        Csv(link.SortOrder.ToString(CultureInfo.InvariantCulture)),
                        Csv(FormatDate(link.ExpireAtUtc) ?? "")
                    }));
                }
            }
            stream.Position = 0;
        }
        catch
        {
            stream.Dispose();
            throw;
        }

        return File(stream, "text/csv; charset=utf-8", $"网盘链接-{DateTime.Now:yyyyMMdd-HHmm}.csv");
    }

    /// <summary>
    /// 导入 CSV：链接ID 为空表示新增，填写已存在的 ID 表示更新该链接。
    /// 校验规则与手工保存一致，单行失败不影响其它行。
    /// </summary>
    [HttpPost("import")]
    public async Task<ActionResult<NetdiskImportResponse>> Import(
        [FromBody] NetdiskImportRequest? request,
        CancellationToken cancellationToken = default)
    {
        var csv = (request?.Csv ?? string.Empty).TrimStart('\uFEFF');
        if (csv.Trim().Length == 0)
            return BadRequest(new { message = "导入内容为空，请选择导出的 CSV 文件。" });

        var rows = ParseCsv(csv);
        if (rows.Count == 0)
            return BadRequest(new { message = "没有可导入的数据行。" });
        if (rows.Count > 5000)
            return BadRequest(new { message = "单次最多导入 5000 行，请拆分后再试。" });

        var offerIds = await db.Offers.AsNoTracking().Select(x => x.Id).ToListAsync(cancellationToken);
        var knownOffers = new HashSet<string>(offerIds, StringComparer.OrdinalIgnoreCase);
        var offersById = await db.Offers.AsNoTracking().ToListAsync(cancellationToken);
        var offerCategory = offersById.ToDictionary(x => x.Id, x => x.Category, StringComparer.OrdinalIgnoreCase);
        var existing = await db.BaiduPanLinks.ToListAsync(cancellationToken);
        var existingById = existing.ToDictionary(x => x.Id);
        var now = DateTimeOffset.UtcNow;
        var email = User.FindFirstValue(ClaimTypes.Email);

        var created = 0;
        var updated = 0;
        var errors = new List<NetdiskImportError>();

        // 第一行是表头；按列名定位，避免列顺序被编辑后错位。
        var header = rows[0].Select(x => x.Trim()).ToArray();
        int ColumnIndex(params string[] names)
        {
            for (var i = 0; i < header.Length; i++)
                if (names.Contains(header[i], StringComparer.OrdinalIgnoreCase)) return i;
            return -1;
        }
        var idIndex = ColumnIndex("链接ID", "ID", "id");
        var offerIndex = ColumnIndex("商品编号", "商品", "offerId");
        var titleIndex = ColumnIndex("标题", "title");
        var urlIndex = ColumnIndex("分享链接", "链接", "shareUrl");
        if (titleIndex < 0 || urlIndex < 0)
            return BadRequest(new { message = "表头缺少「标题」或「分享链接」列，请使用导出的文件作为模板。" });

        string Cell(string[] row, int index)
            => index >= 0 && index < row.Length ? row[index].Trim() : "";

        for (var i = 1; i < rows.Count; i++)
        {
            var row = rows[i];
            if (row.All(x => x.Trim().Length == 0)) continue;
            var lineNo = i + 1;

            var offerId = Cell(row, offerIndex);
            if (offerId.Length > 0 && !knownOffers.Contains(offerId))
            {
                errors.Add(new NetdiskImportError(lineNo, $"商品编号「{offerId}」不存在。"));
                continue;
            }

            var saveRequest = new SaveNetdiskLinkRequest(
                Cell(row, titleIndex),
                offerId,
                Cell(row, urlIndex),
                Cell(row, ColumnIndex("提取码", "extractCode")),
                Cell(row, ColumnIndex("描述", "description")),
                Cell(row, ColumnIndex("文件大小", "fileSize")),
                ParseEnabled(Cell(row, ColumnIndex("启用", "isEnabled"))),
                ParseInt(Cell(row, ColumnIndex("排序值", "sortOrder"))),
                Cell(row, ColumnIndex("过期时间", "expireAtUtc")),
                ParseInt(Cell(row, ColumnIndex("访问上限", "visitLimit"))),
                Cell(row, ColumnIndex("备注", "remark")),
                ParseNullableInt(Cell(row, ColumnIndex("数据起始年", "coverageStartYear"))),
                ParseNullableInt(Cell(row, ColumnIndex("数据起始月", "coverageStartMonth"))),
                ParseNullableInt(Cell(row, ColumnIndex("数据结束年", "coverageEndYear"))),
                ParseNullableInt(Cell(row, ColumnIndex("数据结束月", "coverageEndMonth"))));

            if (!TryBuild(saveRequest, out var fields, out var rowError))
            {
                errors.Add(new NetdiskImportError(lineNo, rowError));
                continue;
            }

            var category = fields.OfferId.Length > 0 && offerCategory.TryGetValue(fields.OfferId, out var known)
                ? known
                : "未分类";
            var rawId = Cell(row, idIndex);
            BaiduPanLink link;
            if (rawId.Length == 0)
            {
                link = new BaiduPanLink
                {
                    Title = fields.Title,
                    Category = category,
                    ShareUrl = fields.ShareUrl,
                    CreatedAtUtc = now,
                    CreatedByEmail = email,
                    VisitCount = 0
                };
                db.BaiduPanLinks.Add(link);
                created++;
            }
            else if (int.TryParse(rawId, out var linkId) && existingById.TryGetValue(linkId, out var found))
            {
                link = found;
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
                updated++;
            }
            else
            {
                errors.Add(new NetdiskImportError(lineNo, $"链接ID「{rawId}」不存在，留空表示新增。"));
                continue;
            }

            link.Title = fields.Title;
            link.OfferId = fields.OfferId;
            link.Category = category;
            link.ShareUrl = fields.ShareUrl;
            link.ExtractCode = fields.ExtractCode;
            link.Description = fields.Description;
            link.FileSize = fields.FileSize;
            link.CoverageStartYear = fields.CoverageStartYear;
            link.CoverageStartMonth = fields.CoverageStartMonth;
            link.CoverageEndYear = fields.CoverageEndYear;
            link.CoverageEndMonth = fields.CoverageEndMonth;
            link.IsEnabled = fields.IsEnabled;
            link.SortOrder = fields.SortOrder;
            link.ExpireAtUtc = fields.ExpireAtUtc;
            link.Remark = fields.Remark;
            link.VisitLimit = fields.VisitLimit;
            link.UpdatedAtUtc = now;
        }

        await db.SaveChangesAsync(cancellationToken);
        return Ok(new NetdiskImportResponse(created, updated, errors.Count, errors));
    }

    private static string Csv(string value)
    {
        if (value.Length == 0) return "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }

    private static bool ParseEnabled(string value)
        => value.Trim().ToLowerInvariant() switch
        {
            "否" or "n" or "no" or "0" or "false" or "停用" => false,
            _ => true
        };

    private static int ParseInt(string value)
        => int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;

    private static int? ParseNullableInt(string value)
        => int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

    private static List<string[]> ParseCsv(string text)
    {
        var rows = new List<string[]>();
        var row = new List<string>();
        var field = new System.Text.StringBuilder();
        var inQuotes = false;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else inQuotes = false;
                }
                else field.Append(c);
                continue;
            }
            switch (c)
            {
                case '"':
                    inQuotes = true;
                    break;
                case ',':
                    row.Add(field.ToString());
                    field.Clear();
                    break;
                case '\r':
                    break;
                case '\n':
                    row.Add(field.ToString());
                    field.Clear();
                    rows.Add([.. row]);
                    row.Clear();
                    break;
                default:
                    field.Append(c);
                    break;
            }
        }
        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString());
            rows.Add([.. row]);
        }
        return rows;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NetdiskLinkResponse>> GetLink(int id, CancellationToken cancellationToken)
    {
        var link = await db.BaiduPanLinks.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (link is null) return NotFound(new { message = "链接不存在。" });
        var offerNames = await LoadOfferNamesAsync(cancellationToken);
        var offerName = link.OfferId is not null && offerNames.TryGetValue(link.OfferId, out var name) ? name : "未关联商品";
        return Ok(ToResponse(link, DateTimeOffset.UtcNow, offerName));
    }

    [HttpPost]
    public async Task<ActionResult<NetdiskLinkResponse>> CreateLink(
        [FromBody] SaveNetdiskLinkRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (!TryBuild(request, out var fields, out var error))
            return BadRequest(new { message = error });

        var offer = await db.Offers.AsNoTracking().SingleOrDefaultAsync(x => x.Id == fields.OfferId, cancellationToken);
        if (offer is null)
            return BadRequest(new { message = "请选择有效商品。" });

        var now = DateTimeOffset.UtcNow;
        var link = new BaiduPanLink
        {
            Title = fields.Title,
            OfferId = fields.OfferId,
            Category = offer.Category,
            ShareUrl = fields.ShareUrl,
            ExtractCode = fields.ExtractCode,
            Description = fields.Description,
            FileSize = fields.FileSize,
            CoverageStartYear = fields.CoverageStartYear,
            CoverageStartMonth = fields.CoverageStartMonth,
            CoverageEndYear = fields.CoverageEndYear,
            CoverageEndMonth = fields.CoverageEndMonth,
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
        return Ok(ToResponse(link, now, offer.Name));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<NetdiskLinkResponse>> UpdateLink(
        int id,
        [FromBody] SaveNetdiskLinkRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (!TryBuild(request, out var fields, out var error))
            return BadRequest(new { message = error });

        var offer = await db.Offers.AsNoTracking().SingleOrDefaultAsync(x => x.Id == fields.OfferId, cancellationToken);
        if (offer is null)
            return BadRequest(new { message = "请选择有效商品。" });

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
        link.OfferId = fields.OfferId;
        link.Category = offer.Category;
        link.ShareUrl = fields.ShareUrl;
        link.ExtractCode = fields.ExtractCode;
        link.Description = fields.Description;
        link.FileSize = fields.FileSize;
        link.CoverageStartYear = fields.CoverageStartYear;
        link.CoverageStartMonth = fields.CoverageStartMonth;
        link.CoverageEndYear = fields.CoverageEndYear;
        link.CoverageEndMonth = fields.CoverageEndMonth;
        link.IsEnabled = fields.IsEnabled;
        link.SortOrder = fields.SortOrder;
        link.ExpireAtUtc = fields.ExpireAtUtc;
        link.Remark = fields.Remark;
        link.VisitLimit = fields.VisitLimit;
        link.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(link, DateTimeOffset.UtcNow, offer.Name));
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
    /// rejected once the link is disabled, expired or marked invalid; the configured visit
    /// quota is only used for statistics and never blocks opening the link.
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
        return Ok(new NetdiskCheckResponse(link.Id, link.IsInvalid, result.Status.ToString(),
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
                checkedResults[index] = new NetdiskCheckResult(LinkCheckStatus.unknown, TrimForMessage(error.Message), null, null);
            }
            finally
            {
                gate.Release();
            }
        }));

        // Load every affected row in one query, then apply results in memory — avoids N+1 lookups.
        var now = DateTimeOffset.UtcNow;
        var ids = links.Select(link => link.Id).ToArray();
        var tracked = await db.BaiduPanLinks
            .Where(link => ids.Contains(link.Id))
            .ToDictionaryAsync(link => link.Id, cancellationToken);
        var details = new List<NetdiskCheckItemResult>();
        var disabledCount = 0;
        for (var i = 0; i < links.Count; i++)
        {
            var result = checkedResults[i];
            if (result is null) continue;
            if (!tracked.TryGetValue(links[i].Id, out var link)) continue;
            var disabled = ApplyCheckResult(link, result, now);
            if (disabled) disabledCount++;
            details.Add(new NetdiskCheckItemResult(links[i].Id, links[i].Title, result.Status.ToString(), result.Message, disabled));
        }
        await db.SaveChangesAsync(cancellationToken);

        var valid = details.Count(x => x.Status == LinkCheckStatus.valid.ToString());
        var invalid = details.Count(x => x.Status == LinkCheckStatus.invalid.ToString());
        var unknown = details.Count(x => x.Status == LinkCheckStatus.unknown.ToString());
        return Ok(new NetdiskCheckAllResponse(details.Count, valid, invalid, unknown, disabledCount, details));
    }

    /// <summary>Applies a check result to a tracked link. Returns true if the link was auto-disabled.</summary>
    private static bool ApplyCheckResult(BaiduPanLink link, NetdiskCheckResult result, DateTimeOffset now)
    {
        var wasEnabled = link.IsEnabled;
        link.IsInvalid = result.Status == LinkCheckStatus.invalid;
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
        => SortSpec.Normalize(sortBy, sortDir,
            field => field switch
            {
                "title" => "title",
                "category" => "category",
                "offer" => "offer",
                "status" => "status",
                "order" => "order",
                "visits" => "visits",
                "expire" => "expire",
                "check" => "check",
                "created" => "created",
                _ => "time"
            },
            "time", "created", "visits", "expire", "check");

    private static List<BaiduPanLink> ApplyOrder(
        List<BaiduPanLink> rows, string field, bool descending, IReadOnlyDictionary<string, string> offerNames)
    {
        string OfferNameOf(BaiduPanLink link)
            => link.OfferId is not null && offerNames.TryGetValue(link.OfferId, out var name) ? name : "未关联商品";

        IOrderedEnumerable<BaiduPanLink> ordered = field switch
        {
            "title" => descending ? rows.OrderByDescending(x => x.Title, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(x => x.Title, StringComparer.OrdinalIgnoreCase),
            "category" => descending ? rows.OrderByDescending(x => x.Category, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(x => x.Category, StringComparer.OrdinalIgnoreCase),
            "offer" => descending ? rows.OrderByDescending(OfferNameOf, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(OfferNameOf, StringComparer.OrdinalIgnoreCase),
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

        var offerId = (request.OfferId ?? string.Empty).Trim();
        if (offerId.Length is < 1 or > 64)
        {
            error = "请选择该链接对应的商品。";
            return false;
        }

        if (request.CoverageStartYear is not (>= 1980 and <= 2100) || request.CoverageEndYear is not (>= 1980 and <= 2100))
        {
            error = "数据时间范围的年份必填，且须在 1980–2100 之间。";
            return false;
        }
        if (request.CoverageStartMonth is not null and not (>= 1 and <= 12)
            || request.CoverageEndMonth is not null and not (>= 1 and <= 12))
        {
            error = "数据时间范围的月份须在 1–12 之间，或留空。";
            return false;
        }
        var startIndex = request.CoverageStartYear!.Value * 12 + (request.CoverageStartMonth ?? 1);
        var endIndex = request.CoverageEndYear!.Value * 12 + (request.CoverageEndMonth ?? 12);
        if (startIndex > endIndex)
        {
            error = "数据起始时间不能晚于结束时间。";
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
            title, offerId, url, code.Length == 0 ? null : code.ToLowerInvariant(),
            description, fileSize, request.IsEnabled, Math.Clamp(request.SortOrder, -100000, 100000),
            expireAt, request.VisitLimit, remark,
            request.CoverageStartYear, request.CoverageStartMonth,
            request.CoverageEndYear, request.CoverageEndMonth);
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

    private static NetdiskLinkResponse ToResponse(BaiduPanLink link, DateTimeOffset now, string? offerName = null) => new(
        link.Id,
        link.Title,
        link.OfferId,
        offerName,
        link.Category,
        link.ShareUrl,
        BaiduPanLinkFormatter.BuildShareLink(link.ShareUrl, link.ExtractCode),
        link.ExtractCode,
        link.Description,
        link.FileSize,
        link.CoverageStartYear,
        link.CoverageStartMonth,
        link.CoverageEndYear,
        link.CoverageEndMonth,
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
        link.CheckStatus?.ToString(),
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
        string Title, string OfferId, string ShareUrl, string? ExtractCode,
        string? Description, string? FileSize, bool IsEnabled, int SortOrder,
        DateTimeOffset? ExpireAtUtc, int VisitLimit, string? Remark,
        int? CoverageStartYear, int? CoverageStartMonth, int? CoverageEndYear, int? CoverageEndMonth);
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
    string? OfferId,
    string? ShareUrl,
    string? ExtractCode,
    string? Description,
    string? FileSize,
    bool IsEnabled,
    int SortOrder,
    string? ExpireAtUtc,
    int VisitLimit,
    string? Remark,
    int? CoverageStartYear = null,
    int? CoverageStartMonth = null,
    int? CoverageEndYear = null,
    int? CoverageEndMonth = null);

public sealed record ToggleNetdiskLinkRequest(bool? IsEnabled);

public sealed record NetdiskLinkResponse(
    int Id, string Title, string? OfferId, string? OfferName, string Category,
    string ShareUrl, string ShareLink,
    string? ExtractCode, string? Description, string? FileSize,
    int? CoverageStartYear, int? CoverageStartMonth, int? CoverageEndYear, int? CoverageEndMonth,
    bool IsEnabled,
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

/// <summary>商品维度的链接数量统计，供后台筛选下拉使用。</summary>
public sealed record NetdiskOfferStat(string? OfferId, string OfferName, int Count);

/// <summary>可选商品（下拉选项）。</summary>
public sealed record NetdiskOfferOption(string Id, string Name, string Category, string Kind, bool IsActive);

public sealed record NetdiskImportRequest(string? Csv);

public sealed record NetdiskImportError(int Row, string Message);

public sealed record NetdiskImportResponse(
    int Created, int Updated, int Failed, IReadOnlyList<NetdiskImportError> Errors);

public sealed record NetdiskStatsResponse(
    int Total, int Enabled, int Disabled, int Expired, int TotalVisits, int FullCount,
    int InvalidCount, int OfferCount);

public sealed record NetdiskLinkPageResponse(
    IReadOnlyList<NetdiskLinkResponse> Items,
    int Total,
    int Page,
    int PageSize,
    string SortBy,
    string SortDir,
    NetdiskStatsResponse Stats,
    IReadOnlyList<NetdiskOfferStat> Offers);
