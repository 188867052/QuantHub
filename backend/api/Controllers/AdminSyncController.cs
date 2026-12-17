using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using QuantFold.Api.Security;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/admin/sync")]
[RequirePermission("sync.manage")]
public sealed class AdminSyncController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly SyncRunService _sync;
    private readonly SyncJobRegistry _registry;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AdminSyncController> _logger;

    public AdminSyncController(AppDbContext db, SyncRunService sync, SyncJobRegistry registry,
        IServiceScopeFactory scopeFactory, ILogger<AdminSyncController> logger)
    {
        _db = db;
        _sync = sync;
        _registry = registry;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    // ---------- Jobs ----------

    [HttpGet("jobs")]
    public async Task<ActionResult<IReadOnlyList<SyncJobDto>>> GetJobs(CancellationToken ct)
    {
        var jobs = await _db.SyncJobs.AsNoTracking().OrderBy(j => j.JobKey).ToListAsync(ct);
        if (jobs.Count == 0) return Ok(Array.Empty<SyncJobDto>());

        var jobIds = jobs.Select(j => j.Id).ToArray();
        var runningIds = await _db.SyncRuns.AsNoTracking()
            .Where(r => jobIds.Contains(r.JobId) && r.Status == SyncRunStatus.Running)
            .Select(r => r.JobId)
            .Distinct()
            .ToListAsync(ct);

        var dtos = jobs.Select(j => new SyncJobDto(
            j.Id, j.JobKey, j.DisplayName, j.ApiName, j.IsEnabled, j.DailyRunAt,
            j.NextRunAtUtc, j.LastStatus, j.LastStartedAtUtc, j.LastFinishedAtUtc,
            j.LastRowsAffected, j.LastErrorMessage, runningIds.Contains(j.Id),
            _registry.Get(j.JobKey)?.Runtime ?? "dotnet")).ToList();

        return Ok(dtos);
    }

    [HttpPost("jobs/{jobKey}/run")]
    public async Task<IActionResult> RunNow(string jobKey, CancellationToken ct)
    {
        long runId;
        try
        {
            runId = await _sync.StartRunAsync(jobKey, SyncTriggerKind.Manual, ct);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }

        RunInBackground(runId);
        return Ok(new { runId });
    }

    [HttpPost("jobs/{jobKey}/toggle")]
    public async Task<IActionResult> ToggleJob(string jobKey, CancellationToken ct)
    {
        var job = await _db.SyncJobs.FirstOrDefaultAsync(j => j.JobKey == jobKey, ct);
        if (job == null) return NotFound(new { message = "任务不存在。" });

        job.IsEnabled = !job.IsEnabled;
        job.UpdatedAtUtc = DateTime.UtcNow;
        if (job.IsEnabled && job.NextRunAtUtc == null)
            job.NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc(job.DailyRunAt, DateTime.UtcNow);
        await _db.SaveChangesAsync(ct);
        return Ok(new { jobKey, isEnabled = job.IsEnabled });
    }

    [HttpPost("jobs/{jobKey}/schedule")]
    public async Task<IActionResult> SetSchedule(string jobKey, [FromBody] SetScheduleRequest req, CancellationToken ct)
    {
        var job = await _db.SyncJobs.FirstOrDefaultAsync(j => j.JobKey == jobKey, ct);
        if (job == null) return NotFound(new { message = "任务不存在。" });

        if (string.IsNullOrWhiteSpace(req.DailyRunAt)
            || !TimeSpan.TryParse(req.DailyRunAt, out var ts)
            || ts < TimeSpan.Zero || ts >= TimeSpan.FromDays(1))
            return BadRequest(new { message = "时间格式应为 HH:mm（24 小时制，UTC）。" });

        job.DailyRunAt = req.DailyRunAt;
        job.NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc(job.DailyRunAt, DateTime.UtcNow);
        job.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return Ok(new { jobKey, dailyRunAt = job.DailyRunAt, nextRunAtUtc = job.NextRunAtUtc });
    }

    // ---------- Runs ----------

    [HttpGet("runs")]
    public async Task<ActionResult<PagedResponse<SyncRunDto>>> GetRuns(
        [FromQuery] string? jobKey = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : Math.Min(pageSize, 100);

        var query = _db.SyncRuns.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(jobKey))
        {
            var job = await _db.SyncJobs.AsNoTracking().FirstOrDefaultAsync(j => j.JobKey == jobKey, ct);
            if (job == null) return Ok(new PagedResponse<SyncRunDto>(Array.Empty<SyncRunDto>(), 0, page, pageSize));
            query = query.Where(r => r.JobId == job.Id);
        }

        var total = await query.CountAsync(ct);
        var runs = await query
            .OrderByDescending(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(r => r.Job)
            .ToListAsync(ct);

        var items = runs.Select(r => new SyncRunDto(
            r.Id, r.Job?.JobKey, r.Job?.DisplayName, r.StartedAtUtc, r.FinishedAtUtc,
            r.Status.ToString(), r.TriggeredBy.ToString(), r.RowsAffected, r.Attempt,
            r.DurationMs, r.ErrorMessage)).ToList();

        return Ok(new PagedResponse<SyncRunDto>(items, total, page, pageSize));
    }

    [HttpGet("runs/{runId:long}/logs")]
    public async Task<ActionResult<IReadOnlyList<SyncRunLogDto>>> GetRunLogs(long runId, CancellationToken ct)
    {
        var run = await _db.SyncRuns.AsNoTracking().FirstOrDefaultAsync(r => r.Id == runId, ct);
        if (run == null) return NotFound(new { message = "运行记录不存在。" });

        var logs = await _db.SyncRunLogs.AsNoTracking()
            .Where(l => l.RunId == runId)
            .OrderBy(l => l.Id)
            .Select(l => new SyncRunLogDto(l.Id, l.Level, l.Message, l.CreatedAtUtc))
            .ToListAsync(ct);

        return Ok(logs);
    }

    [HttpPost("runs/{runId:long}/retry")]
    public async Task<IActionResult> RetryRun(long runId, CancellationToken ct)
    {
        var run = await _db.SyncRuns.Include(r => r.Job).FirstOrDefaultAsync(r => r.Id == runId, ct);
        if (run == null || run.Job == null) return NotFound(new { message = "运行记录不存在。" });

        long newRunId;
        try
        {
            newRunId = await _sync.StartRunAsync(run.Job.JobKey, SyncTriggerKind.Manual, ct);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }

        RunInBackground(newRunId);
        return Ok(new { runId = newRunId, retriedFrom = runId });
    }

    // ---------- Data preview ----------

    [HttpGet("stock-basic")]
    public async Task<ActionResult<PagedResponse<StockBasicDto>>> GetStockBasic(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 20 : Math.Min(pageSize, 200);
        var filter = (search ?? string.Empty).Trim();

        var query = _db.StockBasics.AsNoTracking().AsQueryable();
        if (filter.Length > 0)
            query = query.Where(s => s.TsCode.Contains(filter) || (s.Name != null && s.Name.Contains(filter))
                || (s.Symbol != null && s.Symbol.Contains(filter)) || (s.Cnspell != null && s.Cnspell.Contains(filter)));

        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(s => s.TsCode)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(s => new StockBasicDto(
                s.TsCode, s.Symbol, s.Name, s.Area, s.Industry, s.Market, s.Exchange,
                s.ListStatus, s.ListDate, s.DelistDate, s.IsHs, s.SyncedAtUtc))
            .ToListAsync(ct);

        return Ok(new PagedResponse<StockBasicDto>(rows, total, page, pageSize));
    }

    // ---------- Statistics (shown above the jobs table) ----------

    /// <summary>Aggregated counts for the admin sync page: jobs, runs and synced dataset rows.</summary>
    [HttpGet("stats")]
    public async Task<ActionResult<SyncStatsDto>> GetStats(CancellationToken ct = default)
    {
        var jobs = await _db.SyncJobs.AsNoTracking().ToDictionaryAsync(j => j.JobKey, ct);
        var jobEnabled = jobs.Values.Count(j => j.IsEnabled);
        var runningJobIds = await _db.SyncRuns.AsNoTracking()
            .Where(r => r.Status == SyncRunStatus.Running)
            .Select(r => r.JobId).Distinct().ToListAsync(ct);
        var runningJobs = jobs.Values.Count(j => runningJobIds.Contains(j.Id));

        var runs = _db.SyncRuns.AsNoTracking();
        var runTotal = await runs.CountAsync(ct);
        var runSuccess = await runs.CountAsync(r => r.Status == SyncRunStatus.Success, ct);
        var runFailed = await runs.CountAsync(r => r.Status == SyncRunStatus.Failed, ct);
        var runRunning = await runs.CountAsync(r => r.Status == SyncRunStatus.Running, ct);
        var manualRuns = await runs.CountAsync(r => r.TriggeredBy == SyncTriggerKind.Manual, ct);
        var totalRowsAffected = await runs.Select(r => (long?)r.RowsAffected).SumAsync(ct) ?? 0L;
        var lastRun = await runs.Include(r => r.Job).OrderByDescending(r => r.Id).FirstOrDefaultAsync(ct);

        var datasets = new List<SyncDatasetCountDto>
        {
            Describe("stock_basic", "股票列表", "StockBasics", "tushare.stock_basic", await _db.StockBasics.CountAsync(ct), jobs),
            Describe("stk_premarket", "每日股本·盘前", "StockPremarkets", "tushare.stk_premarket", await _db.StockPremarkets.CountAsync(ct), jobs),
            Describe("trade_cal", "交易日历", "TradeCals", "tushare.trade_cal", await _db.TradeCals.CountAsync(ct), jobs),
            Describe("stock_st", "ST 股票列表", "StockSts", "tushare.stock_st", await _db.StockSts.CountAsync(ct), jobs),
            Describe("st", "ST 风险警示板股票", "StRiskStocks", "tushare.st", await _db.StRiskStocks.CountAsync(ct), jobs),
            Describe("stock_hsgt", "沪深港通股票列表", "HsgtStocks", "tushare.stock_hsgt", await _db.HsgtStocks.CountAsync(ct), jobs),
            Describe("namechange", "股票曾用名", "NameChanges", "tushare.namechange", await _db.NameChanges.CountAsync(ct), jobs),
            Describe("stock_company", "上市公司基本信息", "StockCompanies", "tushare.stock_company", await _db.StockCompanies.CountAsync(ct), jobs),
            Describe("stk_managers", "上市公司管理层", "StockManagers", "tushare.stk_managers", await _db.StockManagers.CountAsync(ct), jobs),
            Describe("stk_rewards", "管理层薪酬和持股", "StockRewards", "tushare.stk_rewards", await _db.StockRewards.CountAsync(ct), jobs),
            Describe("bse_mapping", "北交所新旧代码对照", "BseMappings", "tushare.bse_mapping", await _db.BseMappings.CountAsync(ct), jobs),
            Describe("new_share", "IPO 新股上市", "NewShares", "tushare.new_share", await _db.NewShares.CountAsync(ct), jobs),
            Describe("bak_basic", "股票历史列表", "BakBasics", "tushare.bak_basic", await _db.BakBasics.CountAsync(ct), jobs),
            Describe("daily", "A股日线行情", "DailyQuotes", "tushare.daily", await _db.DailyQuotes.CountAsync(ct), jobs)
        };

        return Ok(new SyncStatsDto(
            jobs.Count, jobEnabled, jobs.Count - jobEnabled, runningJobs,
            runTotal, runSuccess, runFailed, runRunning, manualRuns, runTotal - manualRuns,
            totalRowsAffected,
            lastRun?.StartedAtUtc, lastRun?.Job?.DisplayName ?? lastRun?.Job?.JobKey, lastRun?.Status.ToString(),
            datasets.Count, datasets.Sum(d => d.Rows), datasets));
    }

    private static SyncDatasetCountDto Describe(
        string key, string displayName, string tableName, string jobKey, int rows,
        IReadOnlyDictionary<string, SyncJob> jobs)
    {
        jobs.TryGetValue(jobKey, out var job);
        return new SyncDatasetCountDto(key, displayName, tableName, jobKey, rows,
            job?.LastStatus, job?.IsEnabled ?? false, job?.LastRowsAffected);
    }

    // ---------- helpers ----------

    private void RunInBackground(long runId)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var svc = scope.ServiceProvider.GetRequiredService<SyncRunService>();
                await svc.ExecuteRunAsync(runId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "后台同步运行 {RunId} 异常结束。", runId);
            }
        });
    }
}

public sealed record SyncJobDto(
    int Id, string JobKey, string DisplayName, string ApiName, bool IsEnabled,
    string DailyRunAt, DateTime? NextRunAtUtc, string? LastStatus,
    DateTime? LastStartedAtUtc, DateTime? LastFinishedAtUtc, int? LastRowsAffected,
    string? LastErrorMessage, bool IsRunning, string Runtime);

public sealed record SyncRunDto(
    long Id, string? JobKey, string? JobDisplayName, DateTime StartedAtUtc,
    DateTime? FinishedAtUtc, string Status, string TriggeredBy, int RowsAffected,
    int Attempt, long DurationMs, string? ErrorMessage);

public sealed record SyncRunLogDto(long Id, string Level, string Message, DateTime CreatedAtUtc);

public sealed record SetScheduleRequest(string DailyRunAt);

public sealed record SyncDatasetCountDto(
    string Key, string DisplayName, string TableName, string JobKey, long Rows,
    string? LastStatus, bool IsEnabled, int? LastRowsAffected);

public sealed record SyncStatsDto(
    int JobTotal, int JobEnabled, int JobDisabled, int JobRunning,
    long RunTotal, long RunSuccess, long RunFailed, long RunRunning,
    long ManualRuns, long ScheduledRuns, long TotalRowsAffected,
    DateTime? LastRunAtUtc, string? LastRunJob, string? LastRunStatus,
    int DatasetCount, long DatasetTotalRows,
    IReadOnlyList<SyncDatasetCountDto> Datasets);

public sealed record StockBasicDto(
    string TsCode, string? Symbol, string? Name, string? Area, string? Industry,
    string? Market, string? Exchange, string? ListStatus, string? ListDate,
    string? DelistDate, string? IsHs, DateTime SyncedAtUtc);
