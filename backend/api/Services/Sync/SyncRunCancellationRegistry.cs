using System.Collections.Concurrent;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// 记录正在执行的同步运行各自的取消令牌：运行开始时登记、执行结束时注销。
/// 管理端「立即停止」通过它中断对应的后台 Task（.NET 任务）或子进程（Python 任务）。
/// </summary>
public sealed class SyncRunCancellationRegistry
{
    private readonly ConcurrentDictionary<long, CancellationTokenSource> _sources = new();

    /// <summary>登记一次运行的取消令牌；同一运行重复登记时保留已有令牌。</summary>
    public void Register(long runId) => _sources.TryAdd(runId, new CancellationTokenSource());

    /// <summary>取该运行的取消令牌；未登记（已结束或不在本进程）时返回 <see cref="CancellationToken.None"/>。</summary>
    public CancellationToken TokenFor(long runId)
        => _sources.TryGetValue(runId, out var source) ? source.Token : CancellationToken.None;

    /// <summary>发出取消指令；返回 false 表示本进程没有该运行的可取消令牌。</summary>
    public bool RequestStop(long runId)
    {
        if (!_sources.TryGetValue(runId, out var source)) return false;
        try
        {
            source.Cancel();
            return true;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
    }

    /// <summary>运行结束后释放取消令牌。</summary>
    public void Remove(long runId)
    {
        if (_sources.TryRemove(runId, out var source)) source.Dispose();
    }
}
