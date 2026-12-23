using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;

namespace QuantFold.Api.Controllers;

/// <summary>公开的试用申请入口：匿名可提交，服务端按邮箱去重（存在待审批或有效 token 时拒绝重复提交）。</summary>
[ApiController]
[Route("api/trial-requests")]
public sealed class TrialRequestsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting(RateLimitPolicies.TrialRequest)]
    public async Task<IActionResult> Submit(SubmitTrialRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (!new EmailAddressAttribute().IsValid(email))
            return BadRequest(new { message = "邮箱格式不正确。" });

        // 去重：已有待审批申请，或已有未过期且启用的 token，均不重复受理。
        var hasPending = await db.TrialRequests.AsNoTracking()
            .AnyAsync(item => item.Email == email && item.Status == "Pending", cancellationToken);
        if (hasPending)
            return Conflict(new { message = "该邮箱已有待审批的申请，请耐心等待。" });

        // SQLite 把 DateTimeOffset 存成 TEXT，EF provider 无法在 SQL 谓词里翻译时间比较。
        // 每个邮箱的 token 很少，只投影到期时间到内存再比较，避免翻译失败导致 500。
        var now = DateTimeOffset.UtcNow;
        var activeExpiries = await db.ClientTokens.AsNoTracking()
            .Where(item => item.Email == email && item.IsEnabled)
            .Select(item => item.ExpiresAtUtc)
            .ToListAsync(cancellationToken);
        var hasActiveToken = activeExpiries.Any(expiry => expiry > now);
        if (hasActiveToken)
            return Conflict(new { message = "该邮箱已有有效的 API token，无需重复申请。" });

        db.TrialRequests.Add(new TrialRequest
        {
            Email = email,
            Company = request.Company?.Trim().Truncate(200),
            Purpose = request.Purpose?.Trim().Truncate(1000),
            Status = "Pending",
            CreatedAtUtc = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { message = "申请已提交，待管理员审批。" });
    }

    /// <summary>会员中心「我的账户」用：查看当前登录邮箱提交的试用申请及审批状态。</summary>
    [Authorize]
    [HttpGet("mine")]
    public async Task<ActionResult<MyTrialRequestsResponse>> GetMine(CancellationToken cancellationToken)
    {
        var email = User.FindFirstValue(ClaimTypes.Email)?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        var items = await db.TrialRequests.AsNoTracking()
            .Where(item => item.Email == email)
            .OrderByDescending(item => item.Id)
            .Select(item => new MyTrialRequestDto(
                item.Id, item.Company, item.Purpose, item.Status,
                item.ReviewNote, item.CreatedAtUtc, item.ReviewedAtUtc, item.TokenId))
            .ToListAsync(cancellationToken);
        return Ok(new MyTrialRequestsResponse(email, items));
    }
}

public sealed record SubmitTrialRequest(
    [Required, EmailAddress, MaxLength(320)] string Email,
    [MaxLength(200)] string? Company = null,
    [MaxLength(1000)] string? Purpose = null);

public sealed record MyTrialRequestDto(
    int Id,
    string? Company,
    string? Purpose,
    string Status,
    string? ReviewNote,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ReviewedAtUtc,
    int? TokenId);

public sealed record MyTrialRequestsResponse(string Email, IReadOnlyList<MyTrialRequestDto> Items);
