using QuantFold.Api.Middleware;

public partial class Program
{
    /// <summary>配置 HTTP 请求管线与端点映射，顺序敏感。</summary>
    private static void ConfigurePipeline(WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseResponseCompression();
        app.UseCors();
        app.UseDefaultFiles();
        app.UseStaticFiles(new StaticFileOptions
        {
            // /assets 下的文件名带内容哈希，可长期缓存；其余静态文件保持协商缓存。
            OnPrepareResponse = context => context.Context.Response.Headers.CacheControl =
                context.Context.Request.Path.StartsWithSegments("/assets")
                    ? "public, max-age=31536000, immutable"
                    : "no-cache"
        });
        app.UseAuthentication();
        app.UseAuthorization();
        // 探测请求只判定一次（内部 token / 本机 / 管理员会话），日志与限流共用该结论。
        app.UseProbeDetection();
        app.UseRateLimiter();
        app.UseApiLogging();

        app.MapGet("/api/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
        app.MapControllers();
        // index.html 引用的是带哈希的资源，必须每次回源校验，避免升级后仍指向旧文件名。
        app.MapFallbackToFile("index.html", new StaticFileOptions
        {
            OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "no-cache"
        });
    }
}
