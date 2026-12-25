using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Services.Sync;

namespace QuantHub.Api.Controllers;

/// <summary>
/// Public, read-only data API. 唯一动态入口 /api/data/{key}/records 覆盖全部数据集
/// （基础表 + Tushare 积分接口 + 理杏仁接口）。key 由 catalog 白名单校验，命中即按
/// 数据集元数据走通用表或独立 JSON 表读取；未知 key 返回 404。
/// 匿名可用，但受按 IP 的限流与很低的匿名每日配额约束（见 DataApiControllerBase）。
/// </summary>
[ApiController]
[Route("api")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitPolicies.DataApi)]
public sealed class DataApiController : DataApiControllerBase
{
    public DataApiController(
        AppDbContext db, ILogger<DataApiController> logger, IConfiguration configuration, IAppCache? cache = null)
        : base(db, logger, configuration, cache)
    {
    }

    /// <summary>Every dataset API, with its parameters and response fields.</summary>
    [HttpGet("docs/apis")]
    public ActionResult<IReadOnlyList<DataApiDocResponse>> GetApis()
        => Ok(TushareDatasetCatalog.All
            .OrderBy(d => d.DatasetKey, StringComparer.Ordinal)
            .Select(ToDoc)
            .ToArray());

    /// <summary>Try it out: read up to 200 rows from any catalog-defined dataset table.</summary>
    [HttpGet("data/{key}/records")]
    public async Task<ActionResult<DataApiResult>> GetRecords(
        string key,
        [FromQuery] string? limit = null,
        CancellationToken cancellationToken = default)
        => await ExecuteAsync(key, limit, HttpContext, cancellationToken);

    /// <summary>Export the same query result to Excel, with the same quota and rate limit as records.</summary>
    [HttpGet("data/{key}/export")]
    public async Task<IActionResult> Export(
        string key,
        [FromQuery] string? limit = null,
        CancellationToken cancellationToken = default)
        => await ExportAsync(key, limit, HttpContext, cancellationToken);
}
