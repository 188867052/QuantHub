using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Models;
using QuantHub.Api.Mapping;
using QuantHub.Api.Middleware;
using QuantHub.Api.Monitoring;
using QuantHub.Api.Security;
using QuantHub.Api.Services;
using QuantHub.Api.Services.Sync;
using QuantHub.Api.Services.Sync.Jobs;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

public partial class Program
{
    /// <summary>集中注册所有服务，按职责分组，便于维护。</summary>
    private static void ConfigureServices(WebApplicationBuilder builder)
    {
        AddCoreServices(builder);
        AddRateLimiting(builder);
        AddAuthentication(builder);
        AddAuthorizationPolicies(builder);
        AddHttpClients(builder);
        AddSyncJobs(builder);
    }

    private static void AddCoreServices(WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Default"),
                sql => sql.EnableRetryOnFailure()));
        builder.Services.AddScoped<IPasswordHasher<SiteUser>, PasswordHasher<SiteUser>>();
        builder.Services.AddScoped<TokenService>();
        // SSO 会话校验短缓存，避免每个请求都跨服务调用；5 秒后自动失效。
        builder.Services.AddHttpClient();
        builder.Services.AddHttpClient<SsoClient>();
        builder.Services.AddScoped<SsoSessionValidator>();
        builder.Services.AddSingleton<TokenCipher>();
        builder.Services.AddScoped<TokenTestService>();
        // 登录失败退避（账号维度）与 RateLimiter（IP 维度）互补；缓存条目有上限，避免被随机邮箱撑爆内存。
        builder.Services.AddMemoryCache(options => options.SizeLimit = 10_000);
        builder.Services.AddSingleton<LoginThrottle>();
        // QH-48：Redis 读缓存（数据 API 查询结果）。未配置连接串时退化为进程内内存缓存，Redis 异常时直查数据库。
        builder.Services.Configure<CacheOptions>(builder.Configuration.GetSection(CacheOptions.SectionName));
        builder.Services.AddSingleton<IAppCache>(provider => new RedisAppCache(
            provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<CacheOptions>>().Value,
            provider.GetRequiredService<ILogger<RedisAppCache>>()));

        builder.Services.AddControllers().AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
            .ConfigureApiBehaviorOptions(options =>
                options.InvalidModelStateResponseFactory = _ =>
                    new BadRequestObjectResult(new { message = "请求参数有误，请检查后重试。" }));
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        // 实体到 DTO 的映射集中配置在 ApiMappingProfile。
        builder.Services.AddAutoMapper(cfg => cfg.AddProfile<ApiMappingProfile>());

        // 压缩静态资源与接口响应，CSS/JS 体积约降到原来的 1/5。
        builder.Services.AddResponseCompression(options => options.EnableForHttps = true);
        builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
                .AllowAnyHeader()
                .AllowAnyMethod()));
    }

    /// <summary>
    /// 按 TCP 对端 IP 分区的限流：登录 / 注册防爆破，数据接口防整库抓取。
    /// 服务端可验证的探测请求（见 ProbeRequest）不进限流，避免一键测试页被自己的限流打断。
    /// </summary>
    private static void AddRateLimiting(WebApplicationBuilder builder)
    {
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
                await context.HttpContext.Response.WriteAsync(
                    """{"message":"请求过于频繁，请稍后再试。"}""", cancellationToken);
            };

            options.AddPolicy(RateLimitPolicies.Login, http => RateLimitPartition.GetFixedWindowLimiter(
                ClientIp.Of(http),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = RateLimitPolicies.LoginPermitPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

            options.AddPolicy(RateLimitPolicies.Register, http => RateLimitPartition.GetFixedWindowLimiter(
                ClientIp.Of(http),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = RateLimitPolicies.RegisterPermitPerTenMinutes,
                    Window = TimeSpan.FromMinutes(10),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

            options.AddPolicy(RateLimitPolicies.DataApi, http => ProbeRequest.IsProbe(http)
                ? RateLimitPartition.GetNoLimiter("probe")
                : RateLimitPartition.GetFixedWindowLimiter(
                    ClientIp.Of(http),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = RateLimitPolicies.DataApiPermitPerMinute,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            options.AddPolicy(RateLimitPolicies.TrialRequest, http => RateLimitPartition.GetFixedWindowLimiter(
                ClientIp.Of(http),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = RateLimitPolicies.TrialRequestPermitPerTenMinutes,
                    Window = TimeSpan.FromMinutes(10),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
        });
    }

    private static void AddAuthentication(WebApplicationBuilder builder)
    {
        var jwtKey = builder.Configuration["Jwt:Key"]!;

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
                options.Events = new JwtBearerEvents
                {
                    // A password change alters the hash, so tokens issued with the old stamp stop working immediately.
                    OnTokenValidated = async context =>
                    {
                        var principal = context.Principal;
                        var idValue = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                        var stamp = principal?.FindFirstValue(TokenService.PasswordStampClaim);
                        if (!int.TryParse(idValue, out var userId) || string.IsNullOrEmpty(stamp))
                        {
                            context.Fail("Invalid token.");
                            return;
                        }

                        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                        var currentHash = await db.Users.AsNoTracking()
                            .Where(user => user.Id == userId)
                            .Select(user => user.PasswordHash)
                            .SingleOrDefaultAsync();
                        if (currentHash is null
                            || !string.Equals(TokenService.PasswordStamp(currentHash), stamp, StringComparison.Ordinal))
                        {
                            context.Fail("Password has changed; please sign in again.");
                            return;
                        }

                        // SSO-issued tokens also require an active SSO session: logging out anywhere revokes it.
                        var ssoSession = principal?.FindFirstValue(TokenService.SsoSessionClaim);
                        if (!string.IsNullOrWhiteSpace(ssoSession))
                        {
                            var validator = context.HttpContext.RequestServices.GetRequiredService<SsoSessionValidator>();
                            if (!await validator.IsActiveAsync(ssoSession, context.HttpContext.RequestAborted))
                                context.Fail("SSO session has ended; please sign in again.");
                        }
                    }
                };
            });
    }

    private static void AddAuthorizationPolicies(WebApplicationBuilder builder)
    {
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton<SystemMetricsService>();
        builder.Services.AddHostedService(provider => provider.GetRequiredService<SystemMetricsService>());
        // API 日志改为后台批量落库，避免每个请求同步等待数据库写入。
        builder.Services.AddSingleton<ApiLogWriter>();
        builder.Services.AddHostedService(provider => provider.GetRequiredService<ApiLogWriter>());
        builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
    }

    private static void AddHttpClients(WebApplicationBuilder builder)
    {
        // Tushare / Lixinger 接口进程级调用限流（默认 2 次/秒，后台 Token 管理可配置）
        builder.Services.AddSingleton<ApiRateLimiter>();

        // Tushare data sync
        builder.Services.Configure<TushareOptions>(builder.Configuration.GetSection(TushareOptions.SectionName));
        builder.Services.AddHttpClient<TushareClient>();

        // 理杏仁接口要求请求头 Accept-Encoding: gzip，自动解压并自动附带该请求头。
        builder.Services.AddHttpClient<LixingerClient>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(LixingerClient.DefaultTimeoutSeconds);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new System.Net.Http.HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            });

        // Manual reachability checks for Baidu Netdisk share links (admin console).
        builder.Services.AddHttpClient(NetdiskLinkChecker.ClientName, client =>
            {
                client.Timeout = TimeSpan.FromSeconds(20);
                client.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AllowAutoRedirect = true,
                MaxAutomaticRedirections = 10,
                UseCookies = false
            });
    }

    private static void AddSyncJobs(WebApplicationBuilder builder)
    {
        // Tushare 数据同步任务
        builder.Services.AddSingleton<ISyncJob, StockBasicSyncJob>();
        builder.Services.AddSingleton<ISyncJob, StockPremarketSyncJob>();
        builder.Services.AddSingleton<ISyncJob, TradeCalSyncJob>();
        builder.Services.AddSingleton<ISyncJob, StockStSyncJob>();
        builder.Services.AddSingleton<ISyncJob, StRiskStockSyncJob>();
        builder.Services.AddSingleton<ISyncJob, HsgtStockSyncJob>();
        builder.Services.AddSingleton<ISyncJob, NameChangeSyncJob>();
        builder.Services.AddSingleton<ISyncJob, StockCompanySyncJob>();
        builder.Services.AddSingleton<ISyncJob, StockManagerSyncJob>();
        builder.Services.AddSingleton<ISyncJob, StockRewardSyncJob>();
        builder.Services.AddSingleton<ISyncJob, BseMappingSyncJob>();
        builder.Services.AddSingleton<ISyncJob, NewShareSyncJob>();
        builder.Services.AddSingleton<ISyncJob, BakBasicSyncJob>();

        // 理杏仁数据同步任务
        builder.Services.AddSingleton<ISyncJob, LixingerCompanySyncJob>();
        builder.Services.AddSingleton<ISyncJob, LixingerUsIndexSyncJob>();
        builder.Services.AddSingleton<ISyncJob, LixingerUsIndexTrackingFundSyncJob>();

        // 理杏仁「公司接口」：每个接口注册一个带不同配置的通用 Job 实例。
        foreach (var spec in LixingerCompanyApiCatalog.All)
        {
            var captured = spec;
            builder.Services.AddSingleton<ISyncJob>(sp => new LixingerCompanyApiSyncJob(
                captured,
                sp.GetRequiredService<LixingerClient>(),
                sp.GetRequiredService<ILogger<LixingerCompanyApiSyncJob>>()));
        }

        // Tushare「积分接口」：每个接口注册一个带不同配置的通用 Job 实例。
        // 已有独立表/Job 的 12 个基础接口跳过，避免重复任务。
        foreach (var spec in TushareApiCatalog.All.Where(s => !s.AlreadyExists))
        {
            var captured = spec;
            builder.Services.AddSingleton<ISyncJob>(sp => new TushareApiSyncJob(
                captured,
                sp.GetRequiredService<TushareClient>(),
                sp.GetRequiredService<ILogger<TushareApiSyncJob>>()));
        }

        // Python-implemented sync task (Tushare daily, doc_id=27).
        builder.Services.AddSingleton<PythonSyncJobRunner>();
        builder.Services.AddSingleton<ISyncJob, DailyQuoteSyncJob>();

        builder.Services.AddSingleton<SyncJobRegistry>();
        // 数据监控页行数：从 SQL Server 系统目录读取，启动/同步成功后由该服务刷新。
        builder.Services.AddSingleton<TableStatsService>();
        builder.Services.AddScoped<SystemVariableService>();
        builder.Services.AddSingleton<TushareCallRecorder>();
        builder.Services.AddSingleton<SyncRunCancellationRegistry>();
        builder.Services.AddScoped<SyncRunService>();
        builder.Services.AddScoped<OfferPricingService>();
        builder.Services.AddHostedService<SyncSchedulerHostedService>();
    }
}
