using System.ComponentModel.DataAnnotations;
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

        var hasActiveToken = await db.ClientTokens.AsNoTracking()
            .AnyAsync(item => item.Email == email && item.IsEnabled
                && item.ExpiresAtUtc > DateTimeOffset.UtcNow, cancellationToken);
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
}

public sealed record SubmitTrialRequest(
    [Required, EmailAddress, MaxLength(320)] string Email,
    [MaxLength(200)] string? Company = null,
    [MaxLength(1000)] string? Purpose = null);
