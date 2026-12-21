using QuantFold.Api.Security;

namespace QuantFold.Api.Middleware;

/// <summary>
/// 每个 /api 请求入站时判定一次“是否为探测请求”，结果放入 HttpContext.Items。
/// 日志、限流与数据接口配额都依赖同一结论，避免各自重复判定（含数据库查询）。
/// </summary>
public sealed class ProbeDetectionMiddleware(RequestDelegate next, IConfiguration configuration)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/api"))
            ProbeRequest.Mark(context, await ProbeRequest.DetectAsync(context, configuration));

        await next(context);
    }
}

public static class ProbeDetectionMiddlewareExtensions
{
    public static IApplicationBuilder UseProbeDetection(this IApplicationBuilder app)
        => app.UseMiddleware<ProbeDetectionMiddleware>();
}
