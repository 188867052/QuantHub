using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;

namespace QuantHub.Api.Security;

/// <summary>
/// quant-hub 的权限来源：按用户角色实时查询 UserRoles / RolePermissions 表，
/// 供共享组件 <c>SharedKit.AspNetCore.Rbac</c> 的 PermissionAuthorizationHandler 使用。
/// </summary>
public sealed class QuantHubPermissionStore(AppDbContext db)
    : SharedKit.AspNetCore.Rbac.IPermissionStore
{
    public async Task<bool> HasPermissionAsync(
        ClaimsPrincipal user,
        string permissionKey,
        CancellationToken cancellationToken = default)
    {
        if (!int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return false;

        return await (
            from userRole in db.UserRoles.AsNoTracking()
            join rolePermission in db.RolePermissions.AsNoTracking()
                on userRole.RoleKey equals rolePermission.RoleKey
            where userRole.UserId == userId && rolePermission.PermissionKey == permissionKey
            select userRole.UserId).AnyAsync(cancellationToken);
    }
}
