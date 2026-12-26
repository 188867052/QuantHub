using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Models;
using QuantHub.Api.Security;
using QuantHub.Api.Services.Sync;

using SharedKit.Security;
namespace QuantHub.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    AppDbContext db,
    IPasswordHasher<SiteUser> passwordHasher,
    TokenService tokens,
    SystemVariableService variables,
    LoginThrottle loginThrottle) : ControllerBase
{
    private const string DemoAccountEmail = "demo@quantfold.dev";

    [HttpPost("register")]
    [EnableRateLimiting(RateLimitPolicies.Register)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email, cancellationToken))
            return Conflict(new { message = "该邮箱已注册。" });

        var user = new SiteUser { Email = email, PasswordHash = string.Empty, CreatedAtUtc = DateTime.UtcNow };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "该邮箱已注册。" });
        }

        db.UserRoles.Add(new UserRole { UserId = user.Id, RoleKey = "user" });
        await db.SaveChangesAsync(cancellationToken);

        // 注意：注册流程不能触发管理员引导，否则任何人只要先注册 Bootstrap:AdminEmail 就能拿到 admin。
        // 引导只在启动时对“已存在”的账户执行，见 AdminBootstrapper.ProvisionAsync。

        return Ok(new AuthResponse(tokens.Create(user), user.Email));
    }

    [HttpPost("login")]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (string.Equals(email, DemoAccountEmail, StringComparison.OrdinalIgnoreCase)
            && !await variables.IsDemoAccountOneClickLoginEnabledAsync(cancellationToken))
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "演示账户一键登录已关闭。" });

        // 账号维度退避：连续失败后锁定一段时间，避免 PBKDF2 重计算被当成 CPU DoS。
        if (!loginThrottle.TryAcquire(email, out var retryAfter))
        {
            Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
            return StatusCode(StatusCodes.Status429TooManyRequests, new { message = "登录失败次数过多，请稍后再试。" });
        }

        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken);
        if (user is null || !passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password))
        {
            loginThrottle.RegisterFailure(email);
            return Unauthorized(new { message = "邮箱或密码不正确。" });
        }

        loginThrottle.RegisterSuccess(email);
        return Ok(new AuthResponse(tokens.Create(user), user.Email));
    }

    [HttpGet("demo-login-enabled")]
    public async Task<ActionResult<DemoLoginAvailabilityResponse>> GetDemoLoginAvailability(
        CancellationToken cancellationToken)
        => Ok(new DemoLoginAvailabilityResponse(
            await variables.IsDemoAccountOneClickLoginEnabledAsync(cancellationToken)));

    [Authorize]
    [HttpPut("password")]
    public async Task<ActionResult<AuthResponse>> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var user = await db.Users.SingleOrDefaultAsync(account => account.Id == userId, cancellationToken);
        if (user is null)
            return Unauthorized();

        if (!passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword))
            return BadRequest(new { message = "当前密码不正确。" });
        if (!string.Equals(request.NewPassword, request.ConfirmPassword, StringComparison.Ordinal))
            return BadRequest(new { message = "两次输入的新密码不一致。" });
        if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.NewPassword))
            return BadRequest(new { message = "新密码不能与当前密码相同。" });

        user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
        await db.SaveChangesAsync(cancellationToken);

        // Issue a fresh token: the password stamp changes, so every previously issued token becomes invalid.
        return Ok(new AuthResponse(tokens.Create(user), user.Email));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<CurrentUserResponse>> GetCurrentUser(CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var user = await db.Users.AsNoTracking()
            .SingleOrDefaultAsync(account => account.Id == userId, cancellationToken);
        if (user is null)
            return Unauthorized();

        var roles = await db.UserRoles.AsNoTracking()
            .Where(item => item.UserId == userId)
            .Select(item => item.RoleKey)
            .OrderBy(key => key)
            .ToListAsync(cancellationToken);
        var permissions = await (
            from userRole in db.UserRoles.AsNoTracking()
            join rolePermission in db.RolePermissions.AsNoTracking()
                on userRole.RoleKey equals rolePermission.RoleKey
            where userRole.UserId == userId
            select rolePermission.PermissionKey).Distinct().OrderBy(key => key).ToListAsync(cancellationToken);
        return Ok(new CurrentUserResponse(user.Email, roles, permissions));
    }
}

public sealed record RegisterRequest(
    [Required, EmailAddress, MaxLength(320)] string Email,
    [Required, MinLength(10), MaxLength(128)] string Password);

public sealed record LoginRequest(
    [Required, EmailAddress, MaxLength(320)] string Email,
    [Required, MinLength(1), MaxLength(128)] string Password);

public sealed record ChangePasswordRequest(
    [Required, MinLength(1), MaxLength(128)] string CurrentPassword,
    [Required, MinLength(10), MaxLength(128)] string NewPassword,
    [Required, MinLength(10), MaxLength(128)] string ConfirmPassword);

public sealed record AuthResponse(string AccessToken, string Email);

public sealed record DemoLoginAvailabilityResponse(bool Enabled);

/// <summary>Current account roles and effective permissions.</summary>
public sealed record CurrentUserResponse(
    string Email,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);
