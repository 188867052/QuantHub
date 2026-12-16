using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using QdcData.Api.Data;
using QdcData.Api.Monitoring;
using QdcData.Api.Models;
using QdcData.Api.Security;

namespace QdcData.Api.Controllers;

/// <summary>Live host resource metrics and SQLite file sizes for the admin dashboard.</summary>
[ApiController]
[Route("api/admin/system")]
public sealed class AdminSystemController(
    SystemMetricsService metrics,
    AppDbContext db,
    IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    [RequirePermission("system.monitor")]
    public ActionResult<SystemStatusResponse> GetStatus()
    {
        var snapshot = metrics.GetSnapshot();
        var provider = configuration["Database:Provider"] ?? "Sqlite";
        var database = metrics.BuildDatabaseMetrics(provider, db);

        return Ok(new SystemStatusResponse(
            snapshot.CollectedAtUtc,
            OperatingSystem.IsLinux() ? "Linux" : OperatingSystem.IsWindows() ? "Windows" : "Other",
            $"{RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})",
            Math.Round(metrics.UptimeSeconds, 1),
            SystemMetricsService.SampleIntervalSeconds,
            snapshot.Cpu,
            snapshot.Memory,
            snapshot.Network,
            database,
            snapshot.History));
    }
}
