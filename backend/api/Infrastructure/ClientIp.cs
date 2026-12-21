using System.Net;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// 服务端可信的客户端地址：只取 TCP 对端 IP。X-Forwarded-For 由客户端任意填写，
/// 不能用于限流、配额这类安全判断（本服务直接监听端口，不经过反向代理）。
/// </summary>
public static class ClientIp
{
    public static string Of(HttpContext http)
    {
        var address = http.Connection.RemoteIpAddress;
        if (address is null)
            return "unknown";

        if (address.IsIPv4MappedToIPv6)
            address = address.MapToIPv4();

        return address.ToString();
    }
}
