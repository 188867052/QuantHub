using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QuantHub.Api.Controllers;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Models;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// 锁定 token 明文可逆展示：加密往返正确、密文可跨实例（同密钥）解密、历史空密文安全返回 null；
/// 以及「我的账户」接口只返回登录邮箱本人的 token 且带解密明文。
/// </summary>
public class TokenCipherTests
{
    private static IConfiguration CreateConfig(string key = "test-jwt-key-for-token-cipher-derivation-1234567890")
        => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = key })
            .Build();

    private static TokenCipher CreateCipher(string key = "test-jwt-key-for-token-cipher-derivation-1234567890")
        => new TokenCipher(CreateConfig(key));

    [Fact]
    public void EncryptDecrypt_RoundTripsAndUsesRandomNonce()
    {
        var cipher = CreateCipher();
        var plain = "qf_" + new string('a', 64);

        var c1 = cipher.Encrypt(plain);
        var c2 = cipher.Encrypt(plain);

        Assert.NotEqual(plain, c1);
        Assert.NotEqual(c1, c2); // 随机 nonce：同样的明文两次加密结果不同
        Assert.Equal(plain, cipher.Decrypt(c1));
        Assert.Equal(plain, cipher.Decrypt(c2));
    }

    [Fact]
    public void Decrypt_WithSameKeyDifferentInstance_Works()
    {
        var plain = "qf_" + new string('b', 64);
        var cipherText = CreateCipher().Encrypt(plain);

        Assert.Equal(plain, CreateCipher().Decrypt(cipherText));
    }

    [Fact]
    public void Decrypt_NullOrGarbage_ReturnsNull()
    {
        var cipher = CreateCipher();
        Assert.Null(cipher.Decrypt(null));
        Assert.Null(cipher.Decrypt(""));
        Assert.Null(cipher.Decrypt("not-base64!!!"));
    }

    private static async Task<AppDbContext> CreateDbAsync()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"quant-mytokens-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var connectionString = $"Data Source={Path.Combine(directory, "t.db")};Pooling=False";
        var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();
        var migrations = Path.Combine(AppContext.BaseDirectory, "Migrations");
        await MigrationRunner.ApplyAsync(connection, migrations);
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connectionString).Options;
        return new AppDbContext(options);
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
    public async Task GetMine_ReturnsOnlyOwnTokensWithDecryptedPlain()
    {
        await using var db = await CreateDbAsync();
        var cipher = CreateCipher();
        var now = DateTimeOffset.UtcNow;
        var ownPlain = "qf_" + new string('c', 64);
        db.ClientTokens.AddRange(
            new ClientToken
            {
                Email = "me@example.com", TokenHash = new string('1', 64), TokenPrefix = "qf_cccccccc",
                TokenCipher = cipher.Encrypt(ownPlain), IssuedAtUtc = now, ExpiresAtUtc = now.AddDays(30)
            },
            new ClientToken
            {
                Email = "other@example.com", TokenHash = new string('2', 64), TokenPrefix = "qf_dddddddd",
                TokenCipher = cipher.Encrypt("qf_" + new string('d', 64)), IssuedAtUtc = now, ExpiresAtUtc = now.AddDays(30)
            });
        await db.SaveChangesAsync();

        var controller = new MyTokensController(db, cipher, new TokenTestService(db, CreateConfig()));
        SetUser(controller, "ME@example.com"); // 大小写不敏感

        var result = await controller.GetMine(CancellationToken.None);
        var response = Assert.IsType<OkObjectResult>(result.Result).Value as MyTokensResponse;
        Assert.NotNull(response);
        var token = Assert.Single(response.Items);
        Assert.Equal(ownPlain, token.Token);
        Assert.True(token.IsActive);
    }

    [Fact]
    public async Task GetMine_LegacyTokenWithoutCipher_HasNullPlainButStillListed()
    {
        await using var db = await CreateDbAsync();
        var cipher = CreateCipher();
        var now = DateTimeOffset.UtcNow;
        db.ClientTokens.Add(new ClientToken
        {
            Email = "me@example.com", TokenHash = new string('3', 64), TokenPrefix = "qf_eeeeeeee",
            TokenCipher = null, IssuedAtUtc = now, ExpiresAtUtc = now.AddDays(30)
        });
        await db.SaveChangesAsync();

        var controller = new MyTokensController(db, cipher, new TokenTestService(db, CreateConfig()));
        SetUser(controller, "me@example.com");
        var result = await controller.GetMine(CancellationToken.None);
        var response = Assert.IsType<OkObjectResult>(result.Result).Value as MyTokensResponse;
        Assert.NotNull(response);
        var token = Assert.Single(response.Items);
        Assert.Null(token.Token);
    }
}
