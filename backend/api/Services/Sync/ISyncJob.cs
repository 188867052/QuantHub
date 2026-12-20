using QuantFold.Api.Data;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// A pluggable sync unit, keyed by <see cref="JobKey"/>. Registered implementations are
/// discovered by <see cref="SyncJobRegistry"/> and executed by <see cref="SyncRunService"/>.
/// </summary>
public interface ISyncJob
{
    string JobKey { get; }
    string ApiName { get; }
    string DisplayName { get; }

    /// <summary>Implementation runtime shown in the admin sync page ("dotnet" or "python").</summary>
    string Runtime => "dotnet";

    /// <summary>Run the sync. Return the number of rows written.</summary>
    Task<int> ExecuteAsync(SyncRunContext context, CancellationToken cancellationToken);
}

/// <summary>
/// Per-run execution context handed to an <see cref="ISyncJob"/>. Gives access to the
/// ambient <see cref="AppDbContext"/> and a logger that persists entries to SyncRunLogs.
/// </summary>
public sealed class SyncRunContext
{
    public required AppDbContext Db { get; init; }
    public required SystemVariableService Variables { get; init; }
    public long RunId { get; init; }
    public required Func<string, string, Task> WriteLogAsync { get; init; }

    public Task InfoAsync(string message) => WriteLogAsync(SyncLogLevel.INFO.ToString(), message);
    public Task WarnAsync(string message) => WriteLogAsync(SyncLogLevel.WARN.ToString(), message);
    public Task ErrorAsync(string message) => WriteLogAsync(SyncLogLevel.ERROR.ToString(), message);
}
