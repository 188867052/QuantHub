using Microsoft.AspNetCore.Http;
using QuantFold.Api.Infrastructure;
using Xunit;

namespace QuantFold.Api.Tests;

/// <summary>
/// Locks the client API token contract: qf_ prefix + 64 hex chars, hash-only storage,
/// and extraction from query / header / Bearer in that order.
/// </summary>
public class ClientTokenServiceTests
{
    [Fact]
    public void Generate_ProducesTokenWithPrefixAndMatchingHash()
    {
        var (plain, hash, prefix) = ClientTokenService.Generate();

        Assert.StartsWith(ClientTokenService.Prefix, plain);
        Assert.Equal(ClientTokenService.Prefix.Length + 64, plain.Length);
        Assert.Equal(64, hash.Length);
        Assert.Equal(ClientTokenService.Hash(plain), hash);
        Assert.Equal(ClientTokenService.Prefix + plain[ClientTokenService.Prefix.Length..][..8], prefix);
        Assert.NotEqual(plain, hash);
    }

    [Fact]
    public void Generate_ProducesUniqueTokens()
    {
        var (first, _, _) = ClientTokenService.Generate();
        var (second, _, _) = ClientTokenService.Generate();
        Assert.NotEqual(first, second);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("qf_short", false)]
    [InlineData("eyJhbGciOi.jwt.payload", false)]
    public void IsClientToken_RejectsNonClientTokens(string? value, bool expected)
    {
        Assert.Equal(expected, ClientTokenService.IsClientToken(value));
    }

    [Fact]
    public void IsClientToken_AcceptsGeneratedToken()
    {
        var (plain, _, _) = ClientTokenService.Generate();
        Assert.True(ClientTokenService.IsClientToken(plain));
    }

    [Fact]
    public void Extract_PrefersQueryThenHeaderThenBearer()
    {
        var (queryToken, _, _) = ClientTokenService.Generate();
        var (headerToken, _, _) = ClientTokenService.Generate();
        var (bearerToken, _, _) = ClientTokenService.Generate();

        var context = new DefaultHttpContext();
        context.Request.QueryString = new QueryString($"?api_key={queryToken}");
        context.Request.Headers["X-API-Key"] = headerToken;
        context.Request.Headers.Authorization = $"Bearer {bearerToken}";
        Assert.Equal(queryToken, ClientTokenService.Extract(context));

        context.Request.QueryString = QueryString.Empty;
        Assert.Equal(headerToken, ClientTokenService.Extract(context));

        context.Request.Headers.Remove("X-API-Key");
        Assert.Equal(bearerToken, ClientTokenService.Extract(context));

        // 登录 JWT 不是客户 token，不应被误识别。
        context.Request.Headers.Authorization = "Bearer eyJhbGciOi.jwt.payload";
        Assert.Null(ClientTokenService.Extract(context));
    }
}
