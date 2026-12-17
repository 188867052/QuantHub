namespace QuantFold.Api.Services.Sync;

/// <summary>Helpers for computing the next scheduled run time.</summary>
public static class SyncSchedule
{
    /// <summary>
    /// Given a "HH:mm" daily run time (UTC) and a reference instant, return the next
    /// occurrence strictly in the future. Falls back to 02:00 UTC on bad input.
    /// </summary>
    public static DateTime ComputeNextRunAtUtc(string? dailyRunAt, DateTime fromUtc)
    {
        var target = new TimeSpan(2, 0, 0); // 02:00 UTC default
        if (!string.IsNullOrWhiteSpace(dailyRunAt)
            && TimeSpan.TryParse(dailyRunAt, out var ts)
            && ts >= TimeSpan.Zero && ts < TimeSpan.FromDays(1))
        {
            target = ts;
        }

        var next = fromUtc.Date + target;
        if (next <= fromUtc)
            next = next.AddDays(1);
        return next;
    }
}
