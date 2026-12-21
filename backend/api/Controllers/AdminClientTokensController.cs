using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

/// <summary>客户 token 后台：审批试用申请、管理 token 启停、查看调用统计与到期时间。</summary>
[ApiController]
[Route("api/admin/client-tokens")]
[RequirePermission("client-tokens.manage")]
public sealed class AdminClientTokensController(AppDbContext db, TokenCipher cipher, TokenTestService tester) : ControllerBase
{
    private static readonly TimeSpan TrialDuration = TimeSpan.FromDays(30);

    /// <summary>试用申请列表，可按状态筛选。</summary>
    [HttpGet("requests")]
    public async Task<ActionResult<TrialRequestPageDto>> GetRequests(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var query = db.TrialRequests.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
        {
            var filter = status.Trim();
            query = query.Where(item => item.Status == filter);
        }

        var total = await query.LongCountAsync(ct);
        page = Paging.ClampPage(page, (int)total, pageSize);
        var items = await query
            .OrderByDescending(item => item.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(item => new TrialRequestDto(
                item.Id, item.Email, item.Company, item.Purpose, item.Status,
                item.ReviewedAtUtc, item.ReviewNote, item.TokenId, item.CreatedAtUtc))
            .ToListAsync(ct);
        return Ok(new TrialRequestPageDto(items, total, page, pageSize));
    }

    /// <summary>审批通过：签发一个 30 天 token，明文仅本次返回。</summary>
    [HttpPost("requests/{id:int}/approve")]
    public async Task<IActionResult> Approve(int id, ApproveTrialRequest request, CancellationToken ct)
    {
        var trial = await db.TrialRequests.FindAsync([id], ct);
        if (trial is null) return NotFound(new { message = "申请不存在。" });
        if (!string.Equals(trial.Status, "Pending", StringComparison.Ordinal))
            return Conflict(new { message = "该申请已处理。" });

        var (plain, hash, prefix) = ClientTokenService.Generate();
        var now = DateTimeOffset.UtcNow;
        var token = new ClientToken
        {
            Email = trial.Email,
            TokenHash = hash,
            TokenPrefix = prefix,
            TokenCipher = cipher.Encrypt(plain),
            TrialRequestId = trial.Id,
            IssuedAtUtc = now,
            ExpiresAtUtc = now.Add(TrialDuration),
            IsEnabled = true
        };
        db.ClientTokens.Add(token);
        await db.SaveChangesAsync(ct);

        trial.Status = "Approved";
        trial.ReviewedAtUtc = now;
        trial.ReviewNote = request.Note?.Trim().Truncate(500);
        trial.TokenId = token.Id;
        await db.SaveChangesAsync(ct);

        return Ok(new IssuedTokenDto(token.Id, trial.Email, plain, token.ExpiresAtUtc));
    }

    /// <summary>审批拒绝。</summary>
    [HttpPost("requests/{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, RejectTrialRequest request, CancellationToken ct)
    {
        var trial = await db.TrialRequests.FindAsync([id], ct);
        if (trial is null) return NotFound(new { message = "申请不存在。" });
        if (!string.Equals(trial.Status, "Pending", StringComparison.Ordinal))
            return Conflict(new { message = "该申请已处理。" });

        trial.Status = "Rejected";
        trial.ReviewedAtUtc = DateTimeOffset.UtcNow;
        trial.ReviewNote = request.Note?.Trim().Truncate(500);
        await db.SaveChangesAsync(ct);
        return Ok(new { message = "已拒绝申请。" });
    }

    /// <summary>客户 token 列表：含调用次数、最近调用与到期时间。</summary>
    [HttpGet]
    public async Task<ActionResult<ClientTokenPageDto>> GetTokens(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var query = db.ClientTokens.AsNoTracking().AsQueryable();
        var filter = search.SearchTerm();
        if (filter.Length > 0)
            query = query.Where(item => item.Email.Contains(filter));

        var total = await query.LongCountAsync(ct);
        page = Paging.ClampPage(page, (int)total, pageSize);
        var now = DateTimeOffset.UtcNow;
        var rows = await query
            .OrderByDescending(item => item.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(item => new
            {
                item.Id, item.Email, item.TokenPrefix, item.TokenCipher, item.IssuedAtUtc,
                item.ExpiresAtUtc, item.IsEnabled, item.CallCount, item.LastCalledAtUtc, item.RevokedAtUtc
            })
            .ToListAsync(ct);
        // 管理员可见完整明文：解密密文（历史无密文时为 null，前端回退到前缀展示）。
        var items = rows.Select(item => new ClientTokenDto(
            item.Id, item.Email, item.TokenPrefix, cipher.Decrypt(item.TokenCipher),
            item.IssuedAtUtc, item.ExpiresAtUtc, item.IsEnabled, item.CallCount,
            item.LastCalledAtUtc, item.RevokedAtUtc,
            item.IsEnabled && item.ExpiresAtUtc > now)).ToList();
        return Ok(new ClientTokenPageDto(items, total, page, pageSize));
    }

    /// <summary>管理员测试任意 token：可直接给明文，或给 token id（服务端解密后测试）。</summary>
    [HttpPost("test")]
    public async Task<ActionResult<TokenTestResult>> TestToken(TestTokenRequest request, CancellationToken ct)
    {
        var plain = request.Token;
        if (string.IsNullOrWhiteSpace(plain) && request.Id is int id)
        {
            var row = await db.ClientTokens.AsNoTracking()
                .Where(item => item.Id == id)
                .Select(item => item.TokenCipher)
                .FirstOrDefaultAsync(ct);
            plain = cipher.Decrypt(row);
        }
        if (string.IsNullOrWhiteSpace(plain))
            return Ok(new TokenTestResult(false, "无法取得 token 明文（历史 token 未保存明文，请直接输入完整 token 测试）。", null));
        return Ok(await tester.TestAsync(plain, null, ct));
    }

    /// <summary>启用/停用 token。停用后鉴权立即失效。</summary>
    [HttpPut("{id:int}/enabled")]
    public async Task<IActionResult> SetEnabled(int id, SetTokenEnabledRequest request, CancellationToken ct)
    {
        var token = await db.ClientTokens.FindAsync([id], ct);
        if (token is null) return NotFound(new { message = "Token 不存在。" });
        token.IsEnabled = request.Enabled;
        if (!request.Enabled) token.RevokedAtUtc = DateTimeOffset.UtcNow;
        else token.RevokedAtUtc = null;
        await db.SaveChangesAsync(ct);
        return Ok(new { message = request.Enabled ? "已启用 token。" : "已停用 token。" });
    }

    /// <summary>按客户汇总调用统计（今日/累计/失败/最近调用），数据来自 DataApiCallLogs。</summary>
    [HttpGet("usage")]
    public async Task<ActionResult<ClientUsagePageDto>> GetUsage(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var todayStartMs = BeijingTime.TodayStartMs;
        var grouped = await db.DataApiCallLogs.AsNoTracking()
            .Where(item => item.UserEmail != null)
            .GroupBy(item => item.UserEmail!)
            .Select(group => new
            {
                Email = group.Key,
                TodayCalls = group.LongCount(item => item.CalledAtUnixMs >= todayStartMs),
                TotalCalls = group.LongCount(),
                RejectedToday = group.LongCount(item => item.CalledAtUnixMs >= todayStartMs && item.StatusCode == 429),
                LastCalledAtMs = group.Max(item => item.CalledAtUnixMs)
            })
            .ToListAsync(ct);

        var filter = search.SearchTerm();
        var rows = grouped
            .Where(item => filter.Length == 0 || item.Email.Contains(filter, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(item => item.TodayCalls)
            .ToList();
        var total = rows.Count;
        page = Paging.ClampPage(page, total, pageSize);
        var items = rows.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(item => new ClientUsageDto(
                item.Email, item.TodayCalls, item.TotalCalls, item.RejectedToday,
                DateTimeOffset.FromUnixTimeMilliseconds(item.LastCalledAtMs)))
            .ToList();
        return Ok(new ClientUsagePageDto(items, total, page, pageSize));
    }
}

public sealed record ApproveTrialRequest(string? Note = null);
public sealed record RejectTrialRequest(string? Note = null);
public sealed record SetTokenEnabledRequest(bool Enabled);

public sealed record TrialRequestDto(
    int Id, string Email, string? Company, string? Purpose, string Status,
    DateTimeOffset? ReviewedAtUtc, string? ReviewNote, int? TokenId, DateTimeOffset CreatedAtUtc);

public sealed record TestTokenRequest(string? Token = null, int? Id = null);

public sealed record TrialRequestPageDto(
    IReadOnlyList<TrialRequestDto> Items, long Total, int Page, int PageSize);

public sealed record IssuedTokenDto(
    int Id, string Email, string Token, DateTimeOffset ExpiresAtUtc);

public sealed record ClientTokenDto(
    int Id, string Email, string TokenPrefix, string? Token, DateTimeOffset IssuedAtUtc, DateTimeOffset ExpiresAtUtc,
    bool IsEnabled, long CallCount, DateTimeOffset? LastCalledAtUtc, DateTimeOffset? RevokedAtUtc, bool IsActive);

public sealed record ClientTokenPageDto(
    IReadOnlyList<ClientTokenDto> Items, long Total, int Page, int PageSize);

public sealed record ClientUsageDto(
    string Email, long TodayCalls, long TotalCalls, long RejectedToday, DateTimeOffset LastCalledAtUtc);

public sealed record ClientUsagePageDto(
    IReadOnlyList<ClientUsageDto> Items, long Total, int Page, int PageSize);
