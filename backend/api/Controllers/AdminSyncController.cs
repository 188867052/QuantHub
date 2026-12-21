using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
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
    private readonly IMapper _mapper;

    public AdminSyncController(AppDbContext db, SyncRunService sync, SyncJobRegistry registry,
        IServiceScopeFactory scopeFactory, ILogger<AdminSyncController> logger, IMapper mapper)
    {
        _db = db;
        _sync = sync;
        _registry = registry;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _mapper = mapper;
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

    /// <summary>立即停止该任务正在执行的运行（.NET 任务在当前步骤结束时终止，Python 任务直接终止子进程）。</summary>
    [HttpPost("jobs/{jobKey}/stop")]
    public async Task<IActionResult> StopJob(string jobKey, CancellationToken ct)
    {
        var job = await _db.SyncJobs.AsNoTracking().FirstOrDefaultAsync(j => j.JobKey == jobKey, ct);
        if (job == null) return NotFound(new { message = "任务不存在。" });

        var runId = await _db.SyncRuns.AsNoTracking()
            .Where(r => r.JobId == job.Id && r.Status == SyncRunStatus.Running)
            .OrderByDescending(r => r.Id)
            .Select(r => (long?)r.Id)
            .FirstOrDefaultAsync(ct);
        if (runId == null)
            return Conflict(new { message = "该任务当前没有正在运行的记录。" });

        if (!_sync.RequestStop(runId.Value))
            return Conflict(new { message = "未找到可停止的运行进程，可能刚刚结束，请刷新后重试。" });

        return Ok(new { jobKey, runId, message = "已发送停止指令，运行将尽快终止。" });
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

    /// <summary>
    /// 批量把指定任务设置为启用/禁用（直接设置目标状态，不做翻转）。
    /// 用于「一键启用/禁用全部或当前页任务」；启用时会为未排期的任务补算下次运行时间。
    /// </summary>
    [HttpPost("jobs/bulk-enabled")]
    public async Task<IActionResult> BulkSetEnabled([FromBody] BulkSetEnabledRequest req, CancellationToken ct)
    {
        var keys = (req.JobKeys ?? [])
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        if (keys.Length == 0)
            return BadRequest(new { message = "未指定任务。" });
        if (keys.Length > 1000)
            return BadRequest(new { message = "单次操作的任务数量过多。" });

        var jobs = await _db.SyncJobs.Where(j => keys.Contains(j.JobKey)).ToListAsync(ct);
        var now = DateTime.UtcNow;
        var changed = 0;
        foreach (var job in jobs)
        {
            if (job.IsEnabled == req.IsEnabled) continue;
            job.IsEnabled = req.IsEnabled;
            job.UpdatedAtUtc = now;
            if (job.IsEnabled && job.NextRunAtUtc == null)
                job.NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc(job.DailyRunAt, now);
            changed++;
        }
        if (changed > 0) await _db.SaveChangesAsync(ct);
        return Ok(new { requested = keys.Length, matched = jobs.Count, changed, isEnabled = req.IsEnabled });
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
    public async Task<ActionResult<PagedResult<SyncRunDto>>> GetRuns(
        [FromQuery] string? jobKey = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize, 100);

        var query = _db.SyncRuns.AsNoTracking().Include(r => r.Job).AsQueryable();
        if (!string.IsNullOrWhiteSpace(jobKey))
        {
            var job = await _db.SyncJobs.AsNoTracking().FirstOrDefaultAsync(j => j.JobKey == jobKey, ct);
            if (job == null) return Ok(new PagedResult<SyncRunDto>(Array.Empty<SyncRunDto>(), 0, page, pageSize));
            query = query.Where(r => r.JobId == job.Id);
        }

        // 搜索匹配任务名称 / 任务标识 / 错误信息，方便定位失败记录。
        var keyword = search.SearchTerm();
        if (keyword.Length > 0)
            query = query.Where(r =>
                (r.Job != null && (r.Job.DisplayName.Contains(keyword) || r.Job.JobKey.Contains(keyword)))
                || (r.ErrorMessage != null && r.ErrorMessage.Contains(keyword)));

        // 列排序：白名单归一化，默认按开始时间倒序；空值由数据库按默认规则排序。
        var (sortField, sortDescending) = SortSpec.Normalize(sortBy, sortDir, value => value switch
        {
            "job" => "job",
            "trigger" => "trigger",
            "status" => "status",
            "attempt" => "attempt",
            "duration" => "duration",
            "rows" => "rows",
            _ => "time"
        }, "time", "duration", "rows");
        if (sortField == "job")
            query = sortDescending ? query.OrderByDescending(r => r.Job!.DisplayName) : query.OrderBy(r => r.Job!.DisplayName);
        else if (sortField == "trigger")
            query = sortDescending ? query.OrderByDescending(r => r.TriggeredBy) : query.OrderBy(r => r.TriggeredBy);
        else if (sortField == "status")
            query = sortDescending ? query.OrderByDescending(r => r.Status) : query.OrderBy(r => r.Status);
        else if (sortField == "attempt")
            query = sortDescending ? query.OrderByDescending(r => r.Attempt) : query.OrderBy(r => r.Attempt);
        else if (sortField == "duration")
            query = sortDescending ? query.OrderByDescending(r => r.DurationMs) : query.OrderBy(r => r.DurationMs);
        else if (sortField == "rows")
            query = sortDescending ? query.OrderByDescending(r => r.RowsAffected) : query.OrderBy(r => r.RowsAffected);
        else
            query = sortDescending ? query.OrderByDescending(r => r.StartedAtUtc) : query.OrderBy(r => r.StartedAtUtc);

        var total = await query.CountAsync(ct);
        var runs = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = runs.Select(r => _mapper.Map<SyncRunDto>(r)).ToList();

        return Ok(new PagedResult<SyncRunDto>(items, total, page, pageSize));
    }

    [HttpGet("runs/{runId:long}/logs")]
    public async Task<ActionResult<IReadOnlyList<SyncRunLogDto>>> GetRunLogs(long runId, CancellationToken ct)
    {
        var run = await _db.SyncRuns.AsNoTracking().FirstOrDefaultAsync(r => r.Id == runId, ct);
        if (run == null) return NotFound(new { message = "运行记录不存在。" });

        var logs = await _db.SyncRunLogs.AsNoTracking()
            .Where(l => l.RunId == runId)
            .OrderBy(l => l.Id)
            .ProjectTo<SyncRunLogDto>(_mapper.ConfigurationProvider)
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
    public async Task<ActionResult<PagedResult<StockBasicDto>>> GetStockBasic(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize, 200);
        var filter = search.SearchTerm();

        var query = _db.StockBasics.AsNoTracking().AsQueryable();
        if (filter.Length > 0)
            query = query.Where(s => s.TsCode.Contains(filter) || (s.Name != null && s.Name.Contains(filter))
                || (s.Symbol != null && s.Symbol.Contains(filter)) || (s.Cnspell != null && s.Cnspell.Contains(filter)));

        // 列排序：白名单归一化，默认按代码升序，与未传排序参数时的行为一致。
        var (sortField, sortDescending) = SortSpec.Normalize(sortBy, sortDir, value => value switch
        {
            "name" => "name",
            "market" => "market",
            "exchange" => "exchange",
            "status" => "status",
            "listdate" => "listdate",
            "industry" => "industry",
            "synced" => "synced",
            _ => "code"
        }, "listdate", "synced");
        if (sortField == "name")
            query = sortDescending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name);
        else if (sortField == "market")
            query = sortDescending ? query.OrderByDescending(s => s.Market) : query.OrderBy(s => s.Market);
        else if (sortField == "exchange")
            query = sortDescending ? query.OrderByDescending(s => s.Exchange) : query.OrderBy(s => s.Exchange);
        else if (sortField == "status")
            query = sortDescending ? query.OrderByDescending(s => s.ListStatus) : query.OrderBy(s => s.ListStatus);
        else if (sortField == "listdate")
            query = sortDescending ? query.OrderByDescending(s => s.ListDate) : query.OrderBy(s => s.ListDate);
        else if (sortField == "industry")
            query = sortDescending ? query.OrderByDescending(s => s.Industry) : query.OrderBy(s => s.Industry);
        else if (sortField == "synced")
            query = sortDescending ? query.OrderByDescending(s => s.SyncedAtUtc) : query.OrderBy(s => s.SyncedAtUtc);
        else
            query = sortDescending ? query.OrderByDescending(s => s.TsCode) : query.OrderBy(s => s.TsCode);

        var total = await query.CountAsync(ct);
        var rows = await query
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ProjectTo<StockBasicDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(new PagedResult<StockBasicDto>(rows, total, page, pageSize));
    }

    // ---------- Statistics (shown above the jobs table) ----------

    /// <summary>
    /// Aggregated counts for the admin sync page: jobs, runs and synced dataset rows.
    /// 所有统计合并为少量往返：runs 的 6 次 count/sum 收敛为一次 GroupBy 聚合；
    /// 数据集行数读 SyncJobs 的物化 RowCount（启动时/同步成功后由 SqliteTableStatsService 刷新），
    /// 不再对 14 张数据集表逐张 COUNT(*)——其中 stk_rewards / stk_managers 百万行全表扫描曾是主要慢源。
    /// </summary>
    [HttpGet("stats")]
    public async Task<ActionResult<SyncStatsDto>> GetStats(CancellationToken ct = default)
    {
        var jobs = await _db.SyncJobs.AsNoTracking().ToListAsync(ct);
        var jobEnabled = jobs.Count(j => j.IsEnabled);

        // 单次聚合替代 6 次独立 count/sum 往返。
        var runStats = await _db.SyncRuns.AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.LongCount(),
                Success = g.LongCount(r => r.Status == SyncRunStatus.Success),
                Failed = g.LongCount(r => r.Status == SyncRunStatus.Failed),
                Running = g.LongCount(r => r.Status == SyncRunStatus.Running),
                Manual = g.LongCount(r => r.TriggeredBy == SyncTriggerKind.Manual),
                RowsAffected = g.Sum(r => (long?)r.RowsAffected) ?? 0L
            })
            .FirstOrDefaultAsync(ct);
        // HashSet 替代 List.Contains：runningJobs 统计从 O(n*m) 降为 O(n)。
        var runningJobIds = (await _db.SyncRuns.AsNoTracking()
            .Where(r => r.Status == SyncRunStatus.Running)
            .Select(r => r.JobId).Distinct().ToListAsync(ct)).ToHashSet();
        var lastRun = await _db.SyncRuns.AsNoTracking().Include(r => r.Job)
            .OrderByDescending(r => r.Id).FirstOrDefaultAsync(ct);

        // 只对 14 张基础数据集求和（与改造前口径一致，不含 Tushare 接口独立表）。
        var datasetTotalRows = jobs
            .Where(j => SqliteTableStatsService.DatasetTableByJobKey.ContainsKey(j.JobKey)
                && !j.JobKey.StartsWith("tushare.api_", StringComparison.Ordinal))
            .Sum(j => j.RowCount ?? 0);

        var runTotal = runStats?.Total ?? 0;
        var manualRuns = runStats?.Manual ?? 0;
        var runningJobs = jobs.Count(j => runningJobIds.Contains(j.Id));

        return Ok(new SyncStatsDto(
            jobs.Count, jobEnabled, jobs.Count - jobEnabled, runningJobs,
            runTotal, runStats?.Success ?? 0, runStats?.Failed ?? 0, runStats?.Running ?? 0,
            manualRuns, runTotal - manualRuns,
            runStats?.RowsAffected ?? 0L, lastRun?.StartedAtUtc, lastRun?.Status.ToString(), datasetTotalRows));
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

public sealed record SyncRunLogDto(long Id, SyncLogLevel Level, string Message, DateTime CreatedAtUtc);

public sealed record SetScheduleRequest(string DailyRunAt);

public sealed record BulkSetEnabledRequest(IReadOnlyList<string>? JobKeys, bool IsEnabled);

public sealed record SyncStatsDto(
    int JobTotal, int JobEnabled, int JobDisabled, int JobRunning,
    long RunTotal, long RunSuccess, long RunFailed, long RunRunning,
    long ManualRuns, long ScheduledRuns, long TotalRowsAffected,
    DateTime? LastRunAtUtc, string? LastRunStatus,
    long DatasetTotalRows);

public sealed record StockBasicDto(
    string TsCode, string? Symbol, string? Name, string? Area, string? Industry,
    string? Market, string? Exchange, string? ListStatus, string? ListDate,
    string? DelistDate, string? IsHs, DateTime SyncedAtUtc);
