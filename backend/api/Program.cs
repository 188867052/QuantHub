using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuantFold.Api.Data;
using QuantFold.Api.Middleware;
using QuantFold.Api.Models;
using QuantFold.Api.Monitoring;
using QuantFold.Api.Security;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using QuantFold.Api.Services;
using QuantFold.Api.Services.Sync;
using QuantFold.Api.Services.Sync.Jobs;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var publishedWebRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            WebRootPath = Directory.Exists(publishedWebRoot) ? publishedWebRoot : null
        });

        var jwtKey = builder.Configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Configure Jwt:Key before starting the API.");
        if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
            throw new InvalidOperationException("Jwt:Key must be at least 32 bytes.");

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
        builder.Services.AddScoped<IPasswordHasher<SiteUser>, PasswordHasher<SiteUser>>();
        builder.Services.AddScoped<TokenService>();
        builder.Services.AddControllers().AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
            .ConfigureApiBehaviorOptions(options =>
                options.InvalidModelStateResponseFactory = _ =>
                    new BadRequestObjectResult(new { message = "请求参数有误，请检查后重试。" }));
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        // 压缩静态资源与接口响应，CSS/JS 体积约降到原来的 1/5。
        builder.Services.AddResponseCompression(options => options.EnableForHttps = true);
        builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
                .AllowAnyHeader()
                .AllowAnyMethod()));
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
                            context.Fail("Password has changed; please sign in again.");
                    }
                };
            });
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton<SystemMetricsService>();
        builder.Services.AddHostedService(provider => provider.GetRequiredService<SystemMetricsService>());
        builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        // Tushare data sync
        builder.Services.Configure<TushareOptions>(builder.Configuration.GetSection(TushareOptions.SectionName));
        builder.Services.AddHttpClient<TushareClient>();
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
        // Python-implemented sync task (Tushare daily, doc_id=27).
        builder.Services.AddSingleton<PythonSyncJobRunner>();
        builder.Services.AddSingleton<ISyncJob, DailyQuoteSyncJob>();
        builder.Services.AddSingleton<SyncJobRegistry>();
        builder.Services.AddScoped<SystemVariableService>();
        builder.Services.AddSingleton<TushareCallRecorder>();
        builder.Services.AddScoped<SyncRunService>();
        builder.Services.AddScoped<OfferPricingService>();
        builder.Services.AddHostedService<SyncSchedulerHostedService>();

        var app = builder.Build();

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
        app.UseApiLogging();
        app.MapGet("/api/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
        app.MapControllers();
        // index.html 引用的是带哈希的资源，必须每次回源校验，避免升级后仍指向旧文件名。
        app.MapFallbackToFile("index.html", new StaticFileOptions
        {
            OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "no-cache"
        });

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await MigrationRunner.ApplyAsync(
                db.Database.GetDbConnection(),
                Path.Combine(AppContext.BaseDirectory, "Migrations"));
            await AdminBootstrapper.ProvisionAsync(db, builder.Configuration["Bootstrap:AdminEmail"]);

            var syncRegistry = scope.ServiceProvider.GetRequiredService<SyncJobRegistry>();
            await SyncJobSeeder.SeedAsync(db, syncRegistry);
        }

        app.Run();
    }
}