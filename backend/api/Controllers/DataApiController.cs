using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuantFold.Api.Data;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Controllers;

/// <summary>
/// Public, read-only data API. 通用入口 /api/data/{key}/records 覆盖所有数据集（含理杏仁）。
/// 每个 Tushare 积分接口另有独立 Controller + 专属静态路由，但共享本类的读取基类逻辑。
/// </summary>
[ApiController]
[Route("api")]
[AllowAnonymous]
public sealed class DataApiController : DataApiControllerBase
{
    public DataApiController(AppDbContext db, ILogger<DataApiController> logger) : base(db, logger)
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
}
