using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;

namespace QuantFold.Api.Services;

/// <summary>
/// Validates that the SSO session behind an SSO-issued token is still active.
/// Revoking the session logs the user out of every connected system; local password tokens
/// have no sso_sid claim and are unaffected.
/// </summary>
public sealed class SsoSessionValidator(
    IHttpClientFactory httpFactory,
    IConfiguration configuration,
    IMemoryCache cache,
    ILogger<SsoSessionValidator> logger)
{
    private const string CachePrefix = "sso-session:";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(5);

    public async Task<bool> IsActiveAsync(string sessionHash, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(sessionHash))
            return false;

        var key = CachePrefix + sessionHash;
        if (cache.TryGetValue(key, out bool cached))
            return cached;

        bool active;
        try
        {
            var server = configuration["Sso:ServerUrl"]?.TrimEnd('/') ?? "http://localhost:5083";
            var clientId = configuration["Sso:ClientId"] ?? "quant";
            var secret = configuration["Sso:ClientSecret"] ?? string.Empty;
            using var response = await httpFactory.CreateClient().PostAsJsonAsync(
                $"{server}/api/sso/sessions/check",
                new { clientId, clientSecret = secret, sessionHash },
                cancellationToken);
            var result = response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<SessionCheckDto>(cancellationToken)
                : null;
            active = result?.Active ?? false;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "SSO session check failed; rejecting SSO-issued token.");
            active = false;
        }

        cache.Set(key, active, new MemoryCacheEntryOptions
        {
            Size = 1,
            AbsoluteExpirationRelativeToNow = CacheTtl
        });
        return active;
    }

    private sealed record SessionCheckDto(bool Active);
}
