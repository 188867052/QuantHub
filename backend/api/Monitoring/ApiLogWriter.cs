using System.Threading.Channels;
using QuantFold.Api.Data;
using QuantFold.Api.Models;

namespace QuantFold.Api.Monitoring;

/// <summary>
/// Best-effort background writer for API request logs. The middleware only enqueues
/// an entry so a SQLite write never adds latency to the response; this service drains
/// the queue in batches on a short interval.
/// </summary>
public sealed class ApiLogWriter(
    IServiceScopeFactory scopeFactory,
    ILogger<ApiLogWriter> logger) : BackgroundService
{
    private const int MaxQueueSize = 2000;
    private const int MaxBatchSize = 100;
    private static readonly TimeSpan FlushInterval = TimeSpan.FromMilliseconds(250);

    private readonly Channel<ApiLog> _queue = Channel.CreateBounded<ApiLog>(
        new BoundedChannelOptions(MaxQueueSize)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.DropOldest
        });
    // Serializes the background drain with an explicit clear so queued logs cannot be
    // written back after the operator has emptied the log table.
    private readonly SemaphoreSlim _drainGate = new(1, 1);

    /// <summary>Returns false only when the queue is shutting down; log loss is best-effort.</summary>
    public bool TryEnqueue(ApiLog log) => _queue.Writer.TryWrite(log);

    /// <summary>Drops logs waiting in the queue, for a clean restart after clearing the table.</summary>
    public async Task<int> ClearPendingAsync(CancellationToken cancellationToken = default)
    {
        await _drainGate.WaitAsync(cancellationToken);
        try
        {
            var dropped = 0;
            while (_queue.Reader.TryRead(out _)) dropped++;
            return dropped;
        }
        finally
        {
            _drainGate.Release();
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(FlushInterval);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
                await DrainAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown; flush anything still queued with a detached token.
        }
        finally
        {
            await DrainAsync(CancellationToken.None);
        }
    }

    private async Task DrainAsync(CancellationToken cancellationToken)
    {
        await _drainGate.WaitAsync(cancellationToken);
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var batch = new List<ApiLog>(MaxBatchSize);
                while (batch.Count < MaxBatchSize && _queue.Reader.TryRead(out var log))
                    batch.Add(log);
                if (batch.Count == 0) return;

                try
                {
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.ApiLogs.AddRange(batch);
                    await db.SaveChangesAsync(cancellationToken);
                }
                catch (Exception exception)
                {
                    logger.LogWarning(exception, "Could not flush {Count} API log entries.", batch.Count);
                }
            }
        }
        finally
        {
            _drainGate.Release();
        }
    }
}
