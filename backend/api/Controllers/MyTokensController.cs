using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;

namespace QuantFold.Api.Controllers;

/// <summary>会员中心「我的账户」用：登录客户查看自己名下的 API token（含可复制的完整明文）。</summary>
[ApiController]
[Authorize]
[Route("api/my-tokens")]
public sealed class MyTokensController(AppDbContext db, TokenCipher cipher, TokenTestService tester) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MyTokensResponse>> GetMine(CancellationToken ct)
    {
        var email = User.FindFirstValue(ClaimTypes.Email)?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        var tokens = await db.ClientTokens.AsNoTracking()
            .Where(item => item.Email == email)
            .OrderByDescending(item => item.Id)
            .Select(item => new
            {
                item.Id,
                item.TokenPrefix,
                item.TokenCipher,
                item.IssuedAtUtc,
                item.ExpiresAtUtc,
                item.IsEnabled,
                item.CallCount,
                item.LastCalledAtUtc
            })
            .ToListAsync(ct);

        var now = DateTimeOffset.UtcNow;
        var items = tokens.Select(item => new MyTokenDto(
            item.Id,
            item.TokenPrefix,
            // 密文仅解密展示；历史 token 没有密文时明文为 null，前端提示重新申请。
            cipher.Decrypt(item.TokenCipher),
            item.IssuedAtUtc,
            item.ExpiresAtUtc,
            item.IsEnabled,
            item.IsEnabled && item.ExpiresAtUtc > now,
            item.CallCount,
            item.LastCalledAtUtc)).ToList();

        return Ok(new MyTokensResponse(email, items));
    }

    /// <summary>客户测试自己的 token：只在 token 属于当前登录邮箱时才承认，避免测到他人 token。</summary>
    [HttpPost("test")]
    public async Task<ActionResult<TokenTestResult>> TestMine(TestMyTokenRequest request, CancellationToken ct)
    {
        var email = User.FindFirstValue(ClaimTypes.Email)?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(email)) return Unauthorized();
        return Ok(await tester.TestAsync(request.Token, email, ct));
    }
}

public sealed record TestMyTokenRequest(string? Token = null);

public sealed record MyTokenDto(
    int Id,
    string TokenPrefix,
    string? Token,
    DateTimeOffset IssuedAtUtc,
    DateTimeOffset ExpiresAtUtc,
    bool IsEnabled,
    bool IsActive,
    long CallCount,
    DateTimeOffset? LastCalledAtUtc);

public sealed record MyTokensResponse(string Email, IReadOnlyList<MyTokenDto> Items);
