using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QuantFold.Api.Controllers;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// 试用申请的端到端回归：直接用 SQLite 跑 Controller.Submit，锁定查询能被 EF 翻译，
/// 以及同邮箱去重语义。历史 bug：LINQ 里直接用 DateTimeOffset.UtcNow 导致 500。
/// </summary>
public class TrialRequestTests
{
    private static async Task<AppDbContext> CreateDbAsync()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"quant-trial-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var connectionString = $"Data Source={Path.Combine(directory, "trial.db")};Pooling=False";
        var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();
        var migrations = Path.Combine(AppContext.BaseDirectory, "Migrations");
        await MigrationRunner.ApplyAsync(connection, migrations);

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connectionString).Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Submit_NewEmail_PersistsPendingRequest()
    {
        await using var db = await CreateDbAsync();
        var controller = new TrialRequestsController(db);

        var result = await controller.Submit(
            new SubmitTrialRequest("demo@quantfold.dev", "团队", "接入数据"), CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1, await db.TrialRequests.CountAsync());
    }

    [Fact]
    public async Task Submit_DuplicatePendingEmail_ReturnsConflict()
    {
        await using var db = await CreateDbAsync();
        var controller = new TrialRequestsController(db);
        var request = new SubmitTrialRequest("demo@quantfold.dev");

        await controller.Submit(request, CancellationToken.None);
        var result = await controller.Submit(request, CancellationToken.None);

        Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal(1, await db.TrialRequests.CountAsync());
    }

    [Fact]
    public async Task AdminClientTokenList_WithTokens_TranslatesOnSqlite()
    {
        await using var db = await CreateDbAsync();
        db.ClientTokens.Add(new ClientToken
        {
            Email = "demo@quantfold.dev",
            TokenHash = new string('a', 64),
            TokenPrefix = "qf_abcdef12",
            IssuedAtUtc = DateTimeOffset.UtcNow,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(30)
        });
        await db.SaveChangesAsync();

        var cipher = new TokenCipher(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = "test-key-for-trial-requests-1234567890" })
            .Build());
        var controller = new AdminClientTokensController(db, cipher, new TokenTestService(db, new ConfigurationBuilder().Build()));
        var result = await controller.GetTokens(null, 1, 20, CancellationToken.None);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetMine_ReturnsOnlyCurrentEmailRequests()
    {
        await using var db = await CreateDbAsync();
        var now = DateTimeOffset.UtcNow;
        db.TrialRequests.AddRange(
            new TrialRequest { Email = "me@example.com", Company = "示例科技", Purpose = "接入行情", Status = "Pending", CreatedAtUtc = now },
            new TrialRequest { Email = "me@example.com", Status = "Approved", ReviewNote = "已开通", ReviewedAtUtc = now, CreatedAtUtc = now.AddMinutes(-10) },
            new TrialRequest { Email = "other@example.com", Status = "Pending", CreatedAtUtc = now });
        await db.SaveChangesAsync();

        var controller = new TrialRequestsController(db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Email, "ME@Example.com")], "Test"))
                }
            }
        };

        var result = await controller.GetMine(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var body = Assert.IsType<MyTrialRequestsResponse>(ok.Value);
        Assert.Equal("me@example.com", body.Email);
        Assert.Equal(2, body.Items.Count);
        Assert.Contains(body.Items, item => item.Status == "Pending" && item.Company == "示例科技" && item.Purpose == "接入行情");
        Assert.Contains(body.Items, item => item.Status == "Approved" && item.ReviewNote == "已开通");
        Assert.DoesNotContain(body.Items, item => item.Status == "Pending" && item.Company == null);
    }

    [Fact]
    public async Task GetMine_WithoutEmailClaim_ReturnsUnauthorized()
    {
        await using var db = await CreateDbAsync();
        var controller = new TrialRequestsController(db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) }
            }
        };

        var result = await controller.GetMine(CancellationToken.None);

        Assert.IsType<UnauthorizedResult>(result.Result);
    }
}
