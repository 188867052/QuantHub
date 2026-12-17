using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// Background scheduler that seeds sync jobs on startup and triggers each enabled job
/// when its <c>NextRunAtUtc</c> arrives. One tick every 20s; per-job and per-tick
/// exceptions are isolated so a single failure never stops the loop.
/// </summary>
public sealed class SyncSchedulerHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SyncSchedulerHostedService> _logger;
    private static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(20);

    public SyncSchedulerHostedService(IServiceScopeFactory scopeFactory, ILogger<SyncSchedulerHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("SyncSchedulerHostedService 启动。");

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var registry = scope.ServiceProvider.GetRequiredService<SyncJobRegistry>();
            await SyncJobSeeder.SeedAsync(db, registry, stoppingToken);
            await RecoverStaleRunsAsync(db, stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "同步任务初始化失败。");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await TickAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "同步调度 tick 异常。");
            }

            try
            {
                await Task.Delay(TickInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("SyncSchedulerHostedService 停止。");
    }

    /// <summary>Mark any Running runs left over from a crashed process as Failed.</summary>
    private async Task RecoverStaleRunsAsync(AppDbContext db, CancellationToken ct)
    {
        var stale = await db.SyncRuns
            .Where(r => r.Status == SyncRunStatus.Running)
            .ToListAsync(ct);
        if (stale.Count == 0) return;

        var now = DateTime.UtcNow;
        foreach (var r in stale)
        {
            r.Status = SyncRunStatus.Failed;
            r.FinishedAtUtc = now;
            r.ErrorMessage = "服务进程重启，运行被中断。";
            r.DurationMs = (long)Math.Max(0, (now - r.StartedAtUtc).TotalMilliseconds);
        }
        await db.SaveChangesAsync(ct);
        _logger.LogWarning("恢复 {Count} 个因进程重启而中断的运行记录。", stale.Count);
    }

    private async Task TickAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        var due = await db.SyncJobs
            .Where(j => j.IsEnabled && j.NextRunAtUtc != null && j.NextRunAtUtc <= now)
            .OrderBy(j => j.NextRunAtUtc)
            .ToListAsync(ct);

        foreach (var job in due)
        {
            if (ct.IsCancellationRequested) break;

            try
            {
                var alreadyRunning = await db.SyncRuns.AnyAsync(
                    r => r.JobId == job.Id && r.Status == SyncRunStatus.Running, ct);
                if (alreadyRunning)
                {
                    job.NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc(job.DailyRunAt, now);
                    job.UpdatedAtUtc = now;
                    await db.SaveChangesAsync(ct);
                    continue;
                }

                var svc = scope.ServiceProvider.GetRequiredService<SyncRunService>();
                var runId = await svc.StartRunAsync(job.JobKey, SyncTriggerKind.Scheduled, ct);
                await svc.ExecuteRunAsync(runId, ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "调度执行任务 {Job} 失败。", job.JobKey);
                // Advance the schedule so a persistently failing job doesn't re-fire every tick.
                job.NextRunAtUtc = SyncSchedule.ComputeNextRunAtUtc(job.DailyRunAt, DateTime.UtcNow);
                job.UpdatedAtUtc = DateTime.UtcNow;
                try { await db.SaveChangesAsync(ct); } catch { /* best effort */ }
            }
        }
    }
}
