using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;

namespace QuantFold.Api.Security;

/// <summary>
/// 探测请求（一键测试 / 性能校准）判定：命中后跳过配额、调用记录与 ApiLog。
/// 判定必须服务端可验证，客户端无法只靠请求头伪造：
/// 1) 内部 token：X-Probe-Token 与配置 Probe:Token 一致；
/// 2) 本机来源：带 X-Probe-Request 且 TCP 对端是回环地址；
/// 3) 管理员会话：带 X-Probe-Request 且已登录并具备日志/监控权限。
/// </summary>
public static class ProbeRequest
{
    private const string MarkerHeader = "X-Probe-Request";
    private const string TokenHeader = "X-Probe-Token";
    private const string TokenConfigKey = "Probe:Token";
    private const string ItemKey = "QuantFold.ProbeRequest";

    private static readonly string[] AdminPermissions = ["logs.manage", "system.monitor"];

    /// <summary>请求入站时判定一次，结果写入 HttpContext.Items，供日志 / 限流 / 配额共用。</summary>
    public static async Task<bool> DetectAsync(HttpContext http, IConfiguration configuration)
    {
        if (HasValidToken(http, configuration))
            return true;

        if (!http.Request.Headers.ContainsKey(MarkerHeader))
            return false;

        return IsLoopback(http.Connection.RemoteIpAddress) || await HasAdminPermissionAsync(http);
    }

    public static bool IsProbe(HttpContext http)
        => http.Items.TryGetValue(ItemKey, out var value) && value is true;

    public static void Mark(HttpContext http, bool isProbe) => http.Items[ItemKey] = isProbe;

    private static bool HasValidToken(HttpContext http, IConfiguration configuration)
    {
        var expected = configuration[TokenConfigKey];
        if (string.IsNullOrWhiteSpace(expected))
            return false;

        var provided = http.Request.Headers[TokenHeader].ToString();
        if (provided.Length == 0)
            return false;

        var actualBytes = Encoding.UTF8.GetBytes(provided);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        return actualBytes.Length == expectedBytes.Length
            && CryptographicOperations.FixedTimeEquals(actualBytes, expectedBytes);
    }

    private static bool IsLoopback(IPAddress? address)
    {
        if (address is null)
            return false;
        if (address.IsIPv4MappedToIPv6)
            address = address.MapToIPv4();
        return IPAddress.IsLoopback(address);
    }

    private static async Task<bool> HasAdminPermissionAsync(HttpContext http)
    {
        if (http.User.Identity?.IsAuthenticated != true)
            return false;
        if (!int.TryParse(http.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return false;

        var db = http.RequestServices.GetService<AppDbContext>();
        if (db is null)
            return false;

        return await (
            from userRole in db.UserRoles.AsNoTracking()
            join rolePermission in db.RolePermissions.AsNoTracking()
                on userRole.RoleKey equals rolePermission.RoleKey
            where userRole.UserId == userId && AdminPermissions.Contains(rolePermission.PermissionKey)
            select userRole.UserId).AnyAsync();
    }
}
