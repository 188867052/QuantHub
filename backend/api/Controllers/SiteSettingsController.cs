using Microsoft.AspNetCore.Mvc;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Controllers;

/// <summary>
/// 面向前台的公开配置接口（无需登录），用于按系统变量隐藏/显示购买相关功能。
/// </summary>
[ApiController]
[Route("api/site-settings")]
public sealed class SiteSettingsController(SystemVariableService variables) : ControllerBase
{
    [HttpGet("purchase-enabled")]
    public async Task<ActionResult<SiteSettingsResponse>> GetPurchaseEnabled(CancellationToken ct)
        => Ok(new SiteSettingsResponse(await variables.IsPurchaseEnabledAsync(ct)));
}

public sealed record SiteSettingsResponse(bool Enabled);
