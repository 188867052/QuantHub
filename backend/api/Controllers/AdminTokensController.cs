using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using QuantFold.Api.Models;
using QuantFold.Api.Security;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/admin/tokens")]
[RequirePermission("system.variables.manage")]
public sealed class AdminTokensController(
    SystemVariableService variables,
    TushareClient tushareClient) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<TokenManagementStatusDto>> Get(CancellationToken ct)
        => Ok(await GetStatusAsync(ct));

    [HttpPut]
    public async Task<ActionResult<TokenManagementStatusDto>> Save(
        [FromBody] SaveTushareTokenRequest request,
        CancellationToken ct)
    {
        if (request.Token?.Length > 4096)
            return BadRequest(new { message = "Token 最长不能超过 4096 个字符。" });

        if (!string.IsNullOrWhiteSpace(request.Token))
        {
            await variables.SetAsync(
                SystemVariableKeys.TushareToken,
                request.Token.Trim(),
                "string",
                "Tushare 接口访问 token",
                isSecret: true,
                ct);
        }

        if (request.ClearExpiry)
        {
            await variables.DeleteAsync(SystemVariableKeys.TushareTokenExpiresAtUtc, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.ExpiresAtUtc))
        {
            if (!DateTimeOffset.TryParse(
                    request.ExpiresAtUtc,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal,
                    out var expiresAt))
                return BadRequest(new { message = "Token 失效时间格式无效。" });

            await variables.SetAsync(
                SystemVariableKeys.TushareTokenExpiresAtUtc,
                expiresAt.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
                "datetime",
                "Tushare Token 预计失效时间（人工维护）",
                isSecret: false,
                ct);
        }

        return Ok(await GetStatusAsync(ct));
    }

    [HttpPost("check")]
    public async Task<ActionResult<TokenCheckResultDto>> Check(CancellationToken ct)
    {
        var connection = await variables.GetTushareConnectionAsync(ct);
        if (string.IsNullOrWhiteSpace(connection.Token))
            return BadRequest(new { message = "尚未配置 Tushare Token。" });

        try
        {
            var beijingToday = DateTimeOffset.UtcNow.AddHours(8).ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            await tushareClient.QueryAllAsync(
                "trade_cal",
                new Dictionary<string, object?>
                {
                    ["exchange"] = "SSE",
                    ["start_date"] = beijingToday,
                    ["end_date"] = beijingToday
                },
                connection,
                ct);

            return Ok(new TokenCheckResultDto(
                "valid",
                "Tushare 测试接口调用成功。",
                DateTimeOffset.UtcNow));
        }
        catch (InvalidOperationException error)
        {
            return Ok(new TokenCheckResultDto(
                "unverified",
                error.Message,
                DateTimeOffset.UtcNow));
        }
    }

    private async Task<TokenManagementStatusDto> GetStatusAsync(CancellationToken ct)
    {
        var connection = await variables.GetTushareConnectionAsync(ct);
        var expiry = await variables.GetAsync(SystemVariableKeys.TushareTokenExpiresAtUtc, ct);
        return new TokenManagementStatusDto(
            connection.BaseUrl,
            SystemVariableService.Mask(connection.Token),
            !string.IsNullOrWhiteSpace(connection.Token),
            expiry?.VariableValue);
    }
}

public sealed record SaveTushareTokenRequest(string? Token, string? ExpiresAtUtc, bool ClearExpiry);

public sealed record TokenManagementStatusDto(
    string BaseUrl,
    string MaskedToken,
    bool TokenConfigured,
    string? ExpiresAtUtc);

public sealed record TokenCheckResultDto(string Status, string Message, DateTimeOffset CheckedAtUtc);
