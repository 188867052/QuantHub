using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QuantHub.Api.Controllers;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Models;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// 锁定 token 自测：格式/存在/启用/过期/配额各分支，客户只能测自己的 token，
/// 管理员可测任意 token，且测试不消耗配额、不记录调用日志。
/// </summary>
public class TokenTestServiceTests
{
    private static readonly string Plain = "qf_" + new string('a', 64);
    private static string NodeHash => ClientTokenService.Hash(Plain);

    private static IConfiguration CreateConfig(int dailyLimit = 5000)
        => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-jwt-key-for-token-test-1234567890",
                ["DataApi:ClientDailyLimit"] = dailyLimit.ToString()
            })
            .Build();

    private static async Task<AppDbContext> CreateDbAsync(TestDatabase database)
    {
        await using var connection = database.OpenConnection();
        var migrations = Path.Combine(AppContext.BaseDirectory, "Migrations");
        await MigrationRunner.ApplyAsync(connection, migrations);
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(database.ConnectionString).Options;
        return new AppDbContext(options);
    }

    private static async Task<ClientToken> AddTokenAsync(AppDbContext db, string email, bool enabled = true, int days = 30)
    {
        var now = DateTimeOffset.UtcNow;
        var token = new ClientToken
        {
            Email = email, TokenHash = NodeHash, TokenPrefix = "qf_abc12345",
            IssuedAtUtc = now, ExpiresAtUtc = now.AddDays(days), IsEnabled = enabled
        };
        db.ClientTokens.Add(token);
        await db.SaveChangesAsync();
        return token;
    }

    [Fact]
    public async Task Test_ValidToken_ReturnsValidWithQuota()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        await AddTokenAsync(db, "me@example.com");
        var service = new TokenTestService(db, CreateConfig());

        var result = await service.TestAsync(Plain, null, CancellationToken.None);

        Assert.True(result.Valid);
        Assert.Equal("me@example.com", result.Email);
        Assert.Equal(5000, result.DailyLimit);
        Assert.Equal(5000, result.RemainingToday);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("eyJhbGciOi.jwt.payload")]
    public async Task Test_BadFormat_Invalid(string? plain)
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        var service = new TokenTestService(db, CreateConfig());
        var result = await service.TestAsync(plain, null, CancellationToken.None);
        Assert.False(result.Valid);
        Assert.Contains("格式", result.Message);
    }

    [Fact]
    public async Task Test_NotFound_Invalid()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        var service = new TokenTestService(db, CreateConfig());
        var result = await service.TestAsync(Plain, null, CancellationToken.None);
        Assert.False(result.Valid);
        Assert.Contains("不存在", result.Message);
    }

    [Fact]
    public async Task Test_Disabled_Invalid()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        await AddTokenAsync(db, "me@example.com", enabled: false);
        var service = new TokenTestService(db, CreateConfig());
        var result = await service.TestAsync(Plain, null, CancellationToken.None);
        Assert.False(result.Valid);
        Assert.Contains("停用", result.Message);
    }

    [Fact]
    public async Task Test_Expired_Invalid()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        await AddTokenAsync(db, "me@example.com", days: -1);
        var service = new TokenTestService(db, CreateConfig());
        var result = await service.TestAsync(Plain, null, CancellationToken.None);
        Assert.False(result.Valid);
        Assert.Contains("过期", result.Message);
    }

    [Fact]
    public async Task Test_OwnerMismatch_Rejected()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        await AddTokenAsync(db, "owner@example.com");
        var service = new TokenTestService(db, CreateConfig());
        var result = await service.TestAsync(Plain, "other@example.com", CancellationToken.None);
        Assert.False(result.Valid);
        Assert.Contains("不属于", result.Message);
    }

    [Fact]
    public async Task Test_QuotaExhausted_Invalid()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        await AddTokenAsync(db, "me@example.com");
        db.DataApiCallLogs.Add(new DataApiCallLog
        {
            ApiKey = "test", CalledAtUtc = DateTimeOffset.UtcNow,
            CalledAtUnixMs = BeijingTime.TodayStartMs + 1000, StatusCode = 200, UserEmail = "me@example.com"
        });
        await db.SaveChangesAsync();
        // daily limit = 1，今日已用 1 次 → 额度耗尽
        var service = new TokenTestService(db, CreateConfig(dailyLimit: 1));
        var result = await service.TestAsync(Plain, null, CancellationToken.None);
        Assert.False(result.Valid);
        Assert.Equal(1, result.TodayCalls);
        Assert.Contains("额度已用完", result.Message);
    }

    [Fact]
    public async Task Test_DoesNotConsumeQuotaOrLog()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        var token = await AddTokenAsync(db, "me@example.com");
        var service = new TokenTestService(db, CreateConfig());

        await service.TestAsync(Plain, null, CancellationToken.None);

        Assert.Equal(0, await db.DataApiCallLogs.CountAsync());
        Assert.Equal(0, token.CallCount);
    }

    private static void SetUser(ControllerBase controller, string email)
    {
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Email, email)], "test");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    [Fact]
    public async Task MyTokensTest_UsesLoginEmailAsOwner()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        await AddTokenAsync(db, "me@example.com");
        var cipher = new TokenCipher(CreateConfig());
        var service = new TokenTestService(db, CreateConfig());
        var controller = new MyTokensController(db, cipher, service);
        SetUser(controller, "ME@example.com");

        var result = await controller.TestMine(new TestMyTokenRequest(Plain), CancellationToken.None);
        var testResult = Assert.IsType<OkObjectResult>(result.Result).Value as TokenTestResult;
        Assert.NotNull(testResult);
        Assert.True(testResult.Valid);
    }

    [Fact]
    public async Task AdminTest_WithId_DecryptsAndTests()
    {
        using var database = SqlServerTestDb.Create();
        await using var db = await CreateDbAsync(database);
        var cipher = new TokenCipher(CreateConfig());
        var token = await AddTokenAsync(db, "me@example.com");
        token.TokenCipher = cipher.Encrypt(Plain);
        await db.SaveChangesAsync();
        var tester = new TokenTestService(db, CreateConfig());
        var controller = new AdminClientTokensController(db, cipher, tester);

        var result = await controller.TestToken(new TestTokenRequest(null, token.Id), CancellationToken.None);
        var testResult = Assert.IsType<OkObjectResult>(result.Result).Value as TokenTestResult;
        Assert.NotNull(testResult);
        Assert.True(testResult.Valid);
    }
}
