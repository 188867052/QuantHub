using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Models;

namespace QuantHub.Api.Services.Sync;

/// <summary>
/// Orchestrates a single sync run: creates the run row, enforces a concurrency guard,
/// retries on failure with backoff, persists structured logs, and updates the job's
/// last-run summary plus next scheduled time.
/// </summary>
public sealed class SyncRunService
{
    private const int MaxAttempts = 3;
    private static readonly int[] BackoffSeconds = { 5, 15, 30 };

    private readonly AppDbContext _db;
    private readonly SyncJobRegistry _registry;
    private readonly SystemVariableService _variables;
    private readonly SyncRunCancellationRegistry _cancellations;
    private readonly TableStatsService _tableStats;
    private readonly IAppCache? _cache;
    private readonly ILogger<SyncRunService> _logger;

    public SyncRunService(AppDbContext db, SyncJobRegistry registry, SystemVariableService variables,
        SyncRunCancellationRegistry cancellations, TableStatsService tableStats,
        ILogger<SyncRunService> logger, IAppCache? cache = null)
    {
        _db = db;
        _registry = registry;
        _variables = variables;
        _cancellations = cancellations;
        _tableStats = tableStats;
        _cache = cache;
        _logger = logger;
    }

    /// <summary>Insert a Running run row (concurrency-guarded) and return its id.</summary>
    public async Task<long> StartRunAsync(string jobKey, SyncTriggerKind triggeredBy, CancellationToken ct = default)
    {
        var job = await _db.SyncJobs.FirstOrDefaultAsync(j => j.JobKey == jobKey, ct)
            ?? throw new InvalidOperationException($"未找到同步任务：{jobKey}");

        var running = await _db.SyncRuns.AnyAsync(
            r => r.JobId == job.Id && r.Status == SyncRunStatus.Running, ct);
        if (running)
            throw new InvalidOperationException($"任务 [{job.DisplayName}] 已有一次运行正在执行，请等待完成后重试。");

        var now = DateTime.UtcNow;
        var run = new SyncRun
        {
            JobId = job.Id,
            StartedAtUtc = now,
            Status = SyncRunStatus.Running,
            TriggeredBy = triggeredBy
        };
        _db.SyncRuns.Add(run);
        job.LastStartedAtUtc = now;
        job.UpdatedAtUtc = now;
        await _db.SaveChangesAsync(ct);
        // 先登记取消令牌再返回，管理端在运行刚开始时点「立即停止」也能生效。
        _cancellations.Register(run.Id);
        return run.Id;
    }

    /// <summary>请求停止正在执行的运行；返回 false 表示本进程没有该运行的可取消令牌。</summary>
    public bool RequestStop(long runId) => _cancellations.RequestStop(runId);

    /// <summary>Execute an already-started run to completion (with retries).</summary>
    public async Task ExecuteRunAsync(long runId, CancellationToken ct = default)
    {
        var previousSource = TushareCallRecorder.CurrentSource;
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, _cancellations.TokenFor(runId));
        try
        {
            await ExecuteCoreAsync(runId, linked.Token);
        }
        catch (OperationCanceledException) when (linked.IsCancellationRequested)
        {
            // 取消可能发生在首次查询之前，此时执行体还没有机会收尾，这里兜底把运行记录标为结束。
            await MarkCancelledAsync(runId);
        }
        finally
        {
            _cancellations.Remove(runId);
            TushareCallRecorder.CurrentSource = previousSource;
        }
    }

    private async Task ExecuteCoreAsync(long runId, CancellationToken ct = default)
    {
        var run = await _db.SyncRuns.Include(r => r.Job).FirstOrDefaultAsync(r => r.Id == runId, ct);
        if (run == null)
        {
            _logger.LogWarning("ExecuteRunAsync: run {RunId} not found", runId);
            return;
        }
        var job = run.Job!;
        var impl = _registry.Get(job.JobKey);
        var started = run.StartedAtUtc;

        // Attribute every Tushare request made by this run to its job key.
        TushareCallRecorder.CurrentSource = job.JobKey;
        var ctx = new SyncRunContext
        {
            Db = _db,
            Variables = _variables,
            RunId = runId,
            WriteLogAsync = async (level, message) => await LogAsync(runId, level, message)
        };

        if (impl == null)
        {
            await ctx.ErrorAsync($"未注册的同步任务实现：{job.JobKey}");
            await FinalizeAsync(run, job, started, success: false, rows: 0, error: $"未注册的同步任务实现：{job.JobKey}");
            return;
        }

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            ct.ThrowIfCancellationRequested();
            run.Attempt = attempt;
            run.Status = SyncRunStatus.Running;
            await _db.SaveChangesAsync(ct);
            await ctx.InfoAsync($"第 {attempt}/{MaxAttempts} 次尝试开始。");

            try
            {
                var rows = await impl.ExecuteAsync(ctx, ct);
                await ctx.InfoAsync($"第 {attempt} 次尝试成功，写入 {rows} 行。");
                await FinalizeAsync(run, job, started, success: true, rows: rows, error: null);
                return;
            }
            catch (OperationCanceledException)
            {
                await ctx.WarnAsync("任务被取消。");
                await FinalizeAsync(run, job, started, success: false, rows: run.RowsAffected, error: "任务被取消");
                throw;
            }
            catch (Exception ex)
            {
                await ctx.ErrorAsync($"第 {attempt} 次尝试失败：{ex.Message}");
                _logger.LogError(ex, "Sync run {RunId} attempt {Attempt} failed", runId, attempt);
                run.ErrorMessage = ex.ToString().TruncateOrEmpty(2000);
                await _db.SaveChangesAsync(ct);

                if (attempt < MaxAttempts)
                {
                    var delay = BackoffSeconds[attempt - 1];
                    await ctx.InfoAsync($"等待 {delay}s 后重试...");
                    try
                    {
                        await Task.Delay(TimeSpan.FromSeconds(delay), ct);
                    }
                    catch (OperationCanceledException)
                    {
                        await FinalizeAsync(run, job, started, success: false, rows: run.RowsAffected, error: "任务在重试等待期间被取消");
                        throw;
                    }
                }
                else
                {
                    await ctx.ErrorAsync($"已达最大重试次数（{MaxAttempts}），任务标记为失败。");
                    await FinalizeAsync(run, job, started, success: false, rows: run.RowsAffected, error: run.ErrorMessage);
                }
            }
        }
    }

    /// <summary>把仍处于 Running 的运行记录收尾为失败：用于取消发生在执行体收尾之前的情况。</summary>
    private async Task MarkCancelledAsync(long runId)
    {
        var run = await _db.SyncRuns.Include(r => r.Job).FirstOrDefaultAsync(r => r.Id == runId);
        if (run?.Job == null || run.Status != SyncRunStatus.Running) return;
        await FinalizeAsync(run, run.Job, run.StartedAtUtc, success: false, rows: run.RowsAffected, error: "任务被取消");
    }

    private async Task FinalizeAsync(SyncRun run, SyncJob job, DateTime started, bool success, int rows, string? error)
    {
        var now = DateTime.UtcNow;
        run.FinishedAtUtc = now;
        run.Status = success ? SyncRunStatus.Success : SyncRunStatus.Failed;
        if (success) run.RowsAffected = rows;
        run.DurationMs = (long)Math.Max(0, (now - started).TotalMilliseconds);
        if (!success && error != null) run.ErrorMessage = error.TruncateOrEmpty(2000);

        job.LastStatus = run.Status.ToString();
        job.LastFinishedAtUtc = now;
        if (success) job.LastRowsAffected = run.RowsAffected;
        job.LastErrorMessage = success ? null : run.ErrorMessage;
        job.NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc(job.DailyRunAt, now);
        job.UpdatedAtUtc = now;

        await _db.SaveChangesAsync();

        // 数据监控页读物化统计字段；成功后刷新对应数据集表的行数统计。
        if (success)
            await _tableStats.RefreshForJobAsync(job.JobKey);

        // QH-48：同步写入新数据后让数据 API 读缓存整组失效，下一次请求重新查库并回填缓存。
        if (success && _cache is not null)
            await _cache.BumpScopesAsync(new[] { CacheScopes.Data });
    }

    private async Task LogAsync(long runId, string level, string message)
    {
        _db.SyncRunLogs.Add(new SyncRunLog
        {
            RunId = runId,
            Level = Enum.TryParse<SyncLogLevel>(level, ignoreCase: true, out var parsed) ? parsed : SyncLogLevel.INFO,
            Message = message.TruncateOrEmpty(4000),
            CreatedAtUtc = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
    }
}
