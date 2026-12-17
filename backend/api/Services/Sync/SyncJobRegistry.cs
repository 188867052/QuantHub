namespace QuantFold.Api.Services.Sync;

/// <summary>
/// Resolves registered <see cref="ISyncJob"/> implementations by their <see cref="ISyncJob.JobKey"/>.
/// </summary>
public sealed class SyncJobRegistry
{
    private readonly Dictionary<string, ISyncJob> _jobs;

    public SyncJobRegistry(IEnumerable<ISyncJob> jobs)
    {
        _jobs = new Dictionary<string, ISyncJob>(StringComparer.Ordinal);
        foreach (var job in jobs)
            _jobs[job.JobKey] = job;
    }

    public ISyncJob? Get(string jobKey)
        => _jobs.TryGetValue(jobKey, out var job) ? job : null;

    public IReadOnlyCollection<ISyncJob> All => _jobs.Values;
}
