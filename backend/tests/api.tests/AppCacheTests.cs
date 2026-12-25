using Microsoft.Extensions.Logging.Abstractions;
using QuantHub.Api.Infrastructure;
using Xunit;

namespace QuantHub.Api.Tests;

/// <summary>
/// QH-48：读缓存抽象的基础行为——未配置 Redis 时退化为进程内内存缓存，
/// 命中不重复执行 factory；版本号递增后整组失效；关闭开关时完全旁路。
/// </summary>
public class AppCacheTests
{
    private static RedisAppCache CreateCache(bool enabled = true) => new(
        new CacheOptions { Enabled = enabled, ConnectionString = string.Empty, KeyPrefix = "test:" },
        NullLogger<RedisAppCache>.Instance);

    [Fact]
    public async Task GetOrCreate_SameKey_SecondCallServedFromMemory()
    {
        using var cache = CreateCache();
        var calls = 0;
        Task<string> Factory(CancellationToken _)
        {
            calls++;
            return Task.FromResult("v" + calls);
        }

        var first = await cache.GetOrCreateAsync(CacheScopes.Data, "k1", TimeSpan.FromSeconds(30), Factory);
        var second = await cache.GetOrCreateAsync(CacheScopes.Data, "k1", TimeSpan.FromSeconds(30), Factory);

        Assert.Equal("v1", first);
        Assert.Equal("v1", second);
        Assert.Equal(1, calls);
        Assert.False(cache.IsDistributed);
    }

    [Fact]
    public async Task BumpScopes_InvalidatesAllKeysInScope()
    {
        using var cache = CreateCache();
        var calls = 0;
        Task<string[]> Factory(CancellationToken _)
        {
            calls++;
            return Task.FromResult(new[] { "row" + calls });
        }

        var first = await cache.GetOrCreateAsync(CacheScopes.Data, "k1", TimeSpan.FromSeconds(30), Factory);
        await cache.BumpScopesAsync(new[] { CacheScopes.Data });
        var second = await cache.GetOrCreateAsync(CacheScopes.Data, "k1", TimeSpan.FromSeconds(30), Factory);

        Assert.Equal(new[] { "row1" }, first);
        Assert.Equal(new[] { "row2" }, second);
        Assert.Equal(2, calls);
        Assert.Equal("1", await cache.GetVersionAsync(CacheScopes.Data));
    }

    [Fact]
    public async Task Disabled_BypassesCache()
    {
        using var cache = CreateCache(enabled: false);
        var calls = 0;
        Task<string> Factory(CancellationToken _)
        {
            calls++;
            return Task.FromResult("v" + calls);
        }

        var first = await cache.GetOrCreateAsync(CacheScopes.Data, "k1", TimeSpan.FromSeconds(30), Factory);
        var second = await cache.GetOrCreateAsync(CacheScopes.Data, "k1", TimeSpan.FromSeconds(30), Factory);

        Assert.Equal("v1", first);
        Assert.Equal("v2", second);
        Assert.Equal(2, calls);
        Assert.Equal("0", await cache.GetVersionAsync(CacheScopes.Data));
    }
}
