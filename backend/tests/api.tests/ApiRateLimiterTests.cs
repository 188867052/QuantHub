using System.Diagnostics;
using QuantFold.Api.Services.Sync;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>同步限流器：保证同一数据源的滑动间隔，且不同数据源互不阻塞。</summary>
public class ApiRateLimiterTests
{
    [Theory]
    [InlineData(-5, ApiRateLimiter.DefaultRequestsPerSecond)]
    [InlineData(0, ApiRateLimiter.DefaultRequestsPerSecond)]
    [InlineData(7, 7)]
    [InlineData(1000, ApiRateLimiter.MaxRequestsPerSecond)]
    public void Normalize_ClampsToSupportedRange(int input, int expected)
        => Assert.Equal(expected, ApiRateLimiter.Normalize(input));

    [Fact]
    public async Task AcquireAsync_EnforcesIntervalWithinSameBucket()
    {
        var limiter = new ApiRateLimiter();
        var stopwatch = Stopwatch.StartNew();

        await limiter.AcquireAsync(ApiRateLimiter.Tushare, 50);
        await limiter.AcquireAsync(ApiRateLimiter.Tushare, 50);
        await limiter.AcquireAsync(ApiRateLimiter.Tushare, 50);

        stopwatch.Stop();
        // 50 次/秒 = 20ms 间隔，后两次至少等待 40ms；留出调度余量避免误报。
        Assert.True(stopwatch.ElapsedMilliseconds >= 30,
            $"三次请求仅耗时 {stopwatch.ElapsedMilliseconds}ms，滑动间隔未生效。");
    }

    [Fact]
    public async Task AcquireAsync_DifferentBucketsDoNotBlockEachOther()
    {
        var limiter = new ApiRateLimiter();
        var stopwatch = Stopwatch.StartNew();

        await Task.WhenAll(
            limiter.AcquireAsync(ApiRateLimiter.Tushare, 1),
            limiter.AcquireAsync(ApiRateLimiter.Lixinger, 1),
            limiter.AcquireAsync("other", 1));

        stopwatch.Stop();
        // 每个桶的第一次请求都应立即放行，不能因为别的桶限速而等待 1 秒。
        Assert.True(stopwatch.ElapsedMilliseconds < 500,
            $"不同数据源互相阻塞，耗时 {stopwatch.ElapsedMilliseconds}ms。");
    }

    [Fact]
    public async Task AcquireAsync_HonorsCancellationWhileWaiting()
    {
        var limiter = new ApiRateLimiter();
        await limiter.AcquireAsync("bucket", 1);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => limiter.AcquireAsync("bucket", 1, cts.Token));
    }
}
