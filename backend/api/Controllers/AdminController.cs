using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/admin")]
public sealed class AdminController(AppDbContext db) : ControllerBase
{
    [HttpGet("permissions")]
    [RequirePermission("roles.manage")]
    public async Task<ActionResult<IReadOnlyList<PermissionResponse>>> GetPermissions(CancellationToken cancellationToken)
    {
        var permissions = await db.Permissions.AsNoTracking()
            .OrderBy(permission => permission.PermissionKey)
            .Select(permission => new PermissionResponse(
                permission.PermissionKey,
                permission.DisplayName,
                permission.Description))
            .ToListAsync(cancellationToken);
        return Ok(permissions);
    }

    [HttpGet("roles")]
    [RequirePermission("roles.manage")]
    public async Task<ActionResult<IReadOnlyList<RoleResponse>>> GetRoles(CancellationToken cancellationToken)
    {
        var roles = await db.Roles.AsNoTracking()
            .OrderBy(role => role.RoleKey)
            .ToListAsync(cancellationToken);
        var rolePermissions = await db.RolePermissions.AsNoTracking()
            .OrderBy(item => item.PermissionKey)
            .ToListAsync(cancellationToken);
        var responses = roles.Select(role => new RoleResponse(
            role.RoleKey,
            role.DisplayName,
            role.Description,
            rolePermissions.Where(item => item.RoleKey == role.RoleKey)
                .Select(item => item.PermissionKey)
                .ToArray())).ToArray();
        return Ok(responses);
    }

    [HttpPost("roles")]
    [RequirePermission("roles.manage")]
    public async Task<ActionResult<RoleResponse>> CreateRole(
        CreateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var roleKey = request.RoleKey.Trim().ToLowerInvariant();
        if (await db.Roles.AnyAsync(role => role.RoleKey == roleKey, cancellationToken))
            return Conflict(new { message = "该角色标识已存在。" });

        var role = new AccessRole
        {
            RoleKey = roleKey,
            DisplayName = request.DisplayName.Trim(),
            Description = request.Description.Trim()
        };
        db.Roles.Add(role);
        await db.SaveChangesAsync(cancellationToken);
        var response = new RoleResponse(role.RoleKey, role.DisplayName, role.Description, []);
        return Created("/api/admin/roles", response);
    }

    [HttpPut("roles/{roleKey}/permissions")]
    [RequirePermission("roles.manage")]
    public async Task<ActionResult<RoleResponse>> SetRolePermissions(
        string roleKey,
        SetRolePermissionsRequest request,
        CancellationToken cancellationToken)
    {
        var role = await db.Roles.SingleOrDefaultAsync(item => item.RoleKey == roleKey, cancellationToken);
        if (role is null)
            return NotFound();

        var permissionKeys = request.PermissionKeys
            .Select(key => key.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var knownKeys = await db.Permissions
            .Where(permission => permissionKeys.Contains(permission.PermissionKey))
            .Select(permission => permission.PermissionKey)
            .ToListAsync(cancellationToken);
        if (knownKeys.Count != permissionKeys.Length)
            return BadRequest(new { message = "权限列表中包含无效权限。" });

        if (!permissionKeys.Contains("roles.manage", StringComparer.Ordinal) &&
            await WouldRemoveLastAdministratorFromRoleAsync(roleKey, cancellationToken))
        {
            return Conflict(new { message = "至少需要保留一名角色管理者，不能移除此权限。" });
        }

        await db.RolePermissions
            .Where(item => item.RoleKey == roleKey)
            .ExecuteDeleteAsync(cancellationToken);
        db.RolePermissions.AddRange(permissionKeys.Select(key => new RolePermission
        {
            RoleKey = roleKey,
            PermissionKey = key
        }));
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new RoleResponse(role.RoleKey, role.DisplayName, role.Description, permissionKeys));
    }

    [HttpGet("users")]
    [RequirePermission("users.manage")]
    public async Task<ActionResult<PagedResponse<UserAccessResponse>>> GetUsers(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : Math.Min(pageSize, 100);
        var searchFilter = (search ?? string.Empty).Trim();

        var query = db.Users.AsNoTracking();
        if (searchFilter.Length > 0)
            query = query.Where(user => user.Email.Contains(searchFilter));

        var total = await query.CountAsync(cancellationToken);
        var users = await query
            .OrderBy(user => user.Email)
            .Select(user => new { user.Id, user.Email })
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var userIds = users.Select(user => user.Id).ToArray();
        var assignments = userIds.Length == 0
            ? new List<UserRole>()
            : await db.UserRoles.AsNoTracking()
                .Where(assignment => userIds.Contains(assignment.UserId))
                .ToListAsync(cancellationToken);

        var items = users.Select(user => new UserAccessResponse(
            user.Id,
            user.Email,
            assignments.Where(assignment => assignment.UserId == user.Id)
                .Select(assignment => assignment.RoleKey)
                .OrderBy(roleKey => roleKey)
                .ToArray())).ToArray();

        return Ok(new PagedResponse<UserAccessResponse>(items, total, page, pageSize));
    }

    [HttpPut("users/{userId:int}/roles")]
    [RequirePermission("users.manage")]
    public async Task<IActionResult> SetUserRoles(
        int userId,
        SetUserRolesRequest request,
        CancellationToken cancellationToken)
    {
        if (!await db.Users.AnyAsync(user => user.Id == userId, cancellationToken))
            return NotFound();

        var roleKeys = request.RoleKeys
            .Select(key => key.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var knownRoleKeys = await db.Roles
            .Where(role => roleKeys.Contains(role.RoleKey))
            .Select(role => role.RoleKey)
            .ToListAsync(cancellationToken);
        if (knownRoleKeys.Count != roleKeys.Length)
            return BadRequest(new { message = "角色列表中包含无效角色。" });

        var adminRoleKeys = await db.RolePermissions.AsNoTracking()
            .Where(item => item.PermissionKey == "roles.manage")
            .Select(item => item.RoleKey)
            .ToListAsync(cancellationToken);
        var currentAssignments = await db.UserRoles.AsNoTracking().ToListAsync(cancellationToken);
        var administratorIds = currentAssignments
            .Where(assignment => adminRoleKeys.Contains(assignment.RoleKey))
            .Select(assignment => assignment.UserId)
            .Distinct()
            .ToHashSet();
        if (adminRoleKeys.Any(roleKeys.Contains))
            administratorIds.Add(userId);
        else
            administratorIds.Remove(userId);
        if (administratorIds.Count == 0)
            return Conflict(new { message = "至少需要为一名用户保留角色管理权限。" });

        await db.UserRoles
            .Where(assignment => assignment.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);
        db.UserRoles.AddRange(roleKeys.Select(key => new UserRole { UserId = userId, RoleKey = key }));
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task<bool> WouldRemoveLastAdministratorFromRoleAsync(
        string roleKey,
        CancellationToken cancellationToken)
    {
        var usersWithRole = await db.UserRoles.AsNoTracking()
            .Where(assignment => assignment.RoleKey == roleKey)
            .Select(assignment => assignment.UserId)
            .ToListAsync(cancellationToken);
        if (usersWithRole.Count == 0)
            return false;

        var adminRoleKeys = await db.RolePermissions.AsNoTracking()
            .Where(item => item.PermissionKey == "roles.manage")
            .Select(item => item.RoleKey)
            .Where(key => key != roleKey)
            .ToArrayAsync(cancellationToken);
        var totalAdminCount = await db.UserRoles.AsNoTracking()
            .Where(assignment => adminRoleKeys.Contains(assignment.RoleKey))
            .Select(assignment => assignment.UserId)
            .Distinct()
            .CountAsync(cancellationToken);

        return totalAdminCount == 0;
    }
}

/// <summary>Role and its assigned permission keys.</summary>
public sealed record RoleResponse(
    string RoleKey,
    string DisplayName,
    string Description,
    IReadOnlyList<string> PermissionKeys);

/// <summary>Permission that can be assigned to a role.</summary>
public sealed record PermissionResponse(string PermissionKey, string DisplayName, string Description);

/// <summary>Payload for creating a role.</summary>
public sealed record CreateRoleRequest
{
    [Required, RegularExpression("^[a-z][a-z0-9-]{1,63}$")]
    public required string RoleKey { get; init; }

    [Required, MaxLength(120)]
    public required string DisplayName { get; init; }

    [Required, MaxLength(500)]
    public required string Description { get; init; }
}

/// <summary>Payload for replacing a role's permission assignments.</summary>
public sealed record SetRolePermissionsRequest
{
    public required IReadOnlyList<string> PermissionKeys { get; init; }
}

/// <summary>User account with its assigned roles.</summary>
public sealed record UserAccessResponse(int Id, string Email, IReadOnlyList<string> RoleKeys);

/// <summary>Paginated list result with total count and current page metadata.</summary>
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);

/// <summary>Payload for replacing a user's role assignments.</summary>
public sealed record SetUserRolesRequest
{
    public required IReadOnlyList<string> RoleKeys { get; init; }
}
