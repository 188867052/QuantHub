using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

/// <summary>
/// Read-only view of the SQL migration/release execution log (__MigrationLogs).
/// The table is created and written by MigrationRunner using plain ADO.NET, so it is
/// read the same way here to stay provider-agnostic (SQLite / SQL Server).
/// </summary>
[ApiController]
[Route("api/admin/releases")]
public sealed class AdminReleasesController(AppDbContext db) : ControllerBase
{
    private const int MaxBatchSummaries = 60;

    [HttpGet]
    [RequirePermission("releases.view")]
    public async Task<ActionResult<ReleasePageResponse>> GetReleases(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? batchId = null,
        [FromQuery] string? scriptType = null,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (sortField, descending) = NormalizeSort(sortBy, sortDir);
        var all = await LoadAllAsync(cancellationToken);

        var query = all.AsEnumerable();
        var batchFilter = (batchId ?? string.Empty).Trim();
        if (batchFilter.Length > 0)
            query = query.Where(x => string.Equals(x.BatchId, batchFilter, StringComparison.OrdinalIgnoreCase));

        var typeFilter = (scriptType ?? string.Empty).Trim();
        if (typeFilter.Length > 0)
            query = query.Where(x => string.Equals(x.ScriptType, typeFilter, StringComparison.OrdinalIgnoreCase));

        var statusFilter = (status ?? string.Empty).Trim();
        if (statusFilter.Length > 0)
            query = query.Where(x => string.Equals(x.Status, statusFilter, StringComparison.OrdinalIgnoreCase));

        var searchFilter = (search ?? string.Empty).Trim();
        if (searchFilter.Length > 0)
            query = query.Where(x =>
                x.Name.Contains(searchFilter, StringComparison.OrdinalIgnoreCase) ||
                x.BatchId.Contains(searchFilter, StringComparison.OrdinalIgnoreCase) ||
                x.Message.Contains(searchFilter, StringComparison.OrdinalIgnoreCase) ||
                x.Checksum.Contains(searchFilter, StringComparison.OrdinalIgnoreCase));

        var filtered = query.ToList();
        var ordered = ApplyOrder(filtered, sortField, descending);
        var items = ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToResponse)
            .ToArray();

        var batches = SummarizeBatches(all);
        var stats = new ReleaseStatsResponse(
            all.Count,
            all.Count(x => x.Status == "Applied"),
            all.Count(x => x.Status == "Failed"),
            all.Select(x => x.BatchId).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            all.Count == 0 ? 0 : Math.Round(all.Average(x => x.DurationMs), 1),
            all.Sum(x => x.DurationMs),
            all.Count == 0 ? null : NormalizeDate(all.Max(x => x.AppliedAtRaw)),
            all.GroupBy(x => x.ScriptType, StringComparer.OrdinalIgnoreCase)
                .Select(g => new ReleaseTypeStat(g.Key, g.Count()))
                .OrderByDescending(x => x.Count)
                .ToArray());

        return Ok(new ReleasePageResponse(
            items, filtered.Count, page, pageSize, stats, batches, sortField, descending ? "desc" : "asc"));
    }

    [HttpGet("{id:long}")]
    [RequirePermission("releases.view")]
    public async Task<ActionResult<ReleaseLogResponse>> GetRelease(long id, CancellationToken cancellationToken)
    {
        var all = await LoadAllAsync(cancellationToken);
        var row = all.FirstOrDefault(x => x.Id == id);
        return row is null ? NotFound() : Ok(ToResponse(row));
    }

    private static (string Field, bool Descending) NormalizeSort(string? sortBy, string? sortDir)
    {
        var field = (sortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "duration" => "duration",
            "status" => "status",
            "name" => "name",
            "type" => "type",
            "batch" => "batch",
            "id" or "time" or "" => "time",
            _ => "time"
        };
        var descending = (sortDir ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "asc" => false,
            "desc" => true,
            _ => field is "time" or "duration"
        };
        return (field, descending);
    }

    private static List<ReleaseLogRow> ApplyOrder(List<ReleaseLogRow> rows, string field, bool descending)
    {
        IOrderedEnumerable<ReleaseLogRow> ordered = field switch
        {
            "duration" => descending ? rows.OrderByDescending(x => x.DurationMs) : rows.OrderBy(x => x.DurationMs),
            "status" => descending ? rows.OrderByDescending(x => x.Status, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(x => x.Status, StringComparer.OrdinalIgnoreCase),
            "name" => descending ? rows.OrderByDescending(x => x.Name, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase),
            "type" => descending ? rows.OrderByDescending(x => x.ScriptType, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(x => x.ScriptType, StringComparer.OrdinalIgnoreCase),
            "batch" => descending ? rows.OrderByDescending(x => x.BatchId, StringComparer.OrdinalIgnoreCase) : rows.OrderBy(x => x.BatchId, StringComparer.OrdinalIgnoreCase),
            _ => descending ? rows.OrderByDescending(x => x.Id) : rows.OrderBy(x => x.Id)
        };
        // Id is a stable tie-breaker (also for the time sort, which uses it as the primary key).
        return field == "time"
            ? ordered.ToList()
            : (descending
                ? ordered.ThenByDescending(x => x.Id)
                : ordered.ThenBy(x => x.Id)).ToList();
    }

    private static ReleaseLogResponse ToResponse(ReleaseLogRow row) => new(
        row.Id, row.BatchId, row.ScriptType, row.Name, row.Checksum,
        row.Status, row.DurationMs, row.Message, NormalizeDate(row.AppliedAtRaw));

    private static List<ReleaseBatchResponse> SummarizeBatches(List<ReleaseLogRow> rows)
        => rows.GroupBy(x => x.BatchId, StringComparer.OrdinalIgnoreCase)
            .Select(group => new ReleaseBatchResponse(
                group.Key,
                group.Count(),
                group.Count(x => x.Status == "Applied"),
                group.Count(x => x.Status == "Failed"),
                group.Sum(x => x.DurationMs),
                NormalizeDate(group.Min(x => x.AppliedAtRaw)!),
                NormalizeDate(group.Max(x => x.AppliedAtRaw)!),
                group.Select(x => x.ScriptType).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToArray()))
            .OrderByDescending(x => x.LastAppliedAt, StringComparer.Ordinal)
            .Take(MaxBatchSummaries)
            .ToList();

    /// <summary>Converts the driver-specific timestamp text into an ISO-8601 UTC string for the UI.</summary>
    private static string NormalizeDate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        if (DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
            return value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
        return raw;
    }

    private async Task<List<ReleaseLogRow>> LoadAllAsync(CancellationToken cancellationToken)
    {
        var connection = db.Database.GetDbConnection();
        var closeConnection = connection.State != System.Data.ConnectionState.Open;
        if (closeConnection) await connection.OpenAsync(cancellationToken);

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT [Id], [BatchId], [ScriptType], [Name], [Checksum], [Status],
                       [DurationMs], [Message], [AppliedAt]
                FROM [__MigrationLogs];
                """;
            var rows = new List<ReleaseLogRow>();
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add(new ReleaseLogRow(
                    Convert.ToInt64(reader.GetValue(0), CultureInfo.InvariantCulture),
                    reader.IsDBNull(1) ? string.Empty : reader.GetValue(1).ToString() ?? string.Empty,
                    reader.IsDBNull(2) ? string.Empty : reader.GetValue(2).ToString() ?? string.Empty,
                    reader.IsDBNull(3) ? string.Empty : reader.GetValue(3).ToString() ?? string.Empty,
                    reader.IsDBNull(4) ? string.Empty : reader.GetValue(4).ToString() ?? string.Empty,
                    reader.IsDBNull(5) ? string.Empty : reader.GetValue(5).ToString() ?? string.Empty,
                    Convert.ToInt64(reader.GetValue(6), CultureInfo.InvariantCulture),
                    reader.IsDBNull(7) ? string.Empty : reader.GetValue(7).ToString() ?? string.Empty,
                    reader.IsDBNull(8) ? string.Empty : reader.GetValue(8).ToString() ?? string.Empty));
            }
            return rows;
        }
        finally
        {
            if (closeConnection) await connection.CloseAsync();
        }
    }

    private sealed record ReleaseLogRow(
        long Id, string BatchId, string ScriptType, string Name, string Checksum,
        string Status, long DurationMs, string Message, string AppliedAtRaw);
}

public sealed record ReleaseLogResponse(
    long Id, string BatchId, string ScriptType, string Name, string Checksum,
    string Status, long DurationMs, string Message, string AppliedAt);

public sealed record ReleaseBatchResponse(
    string BatchId, int RunCount, int AppliedCount, int FailedCount,
    long TotalDurationMs, string FirstAppliedAt, string LastAppliedAt, IReadOnlyList<string> Types);

public sealed record ReleaseTypeStat(string ScriptType, int Count);

public sealed record ReleaseStatsResponse(
    long TotalRuns, long AppliedRuns, long FailedRuns, int BatchCount,
    double AverageDurationMs, long TotalDurationMs, string? LastAppliedAt,
    IReadOnlyList<ReleaseTypeStat> TypeCounts);

public sealed record ReleasePageResponse(
    IReadOnlyList<ReleaseLogResponse> Items,
    long Total,
    int Page,
    int PageSize,
    ReleaseStatsResponse Stats,
    IReadOnlyList<ReleaseBatchResponse> Batches,
    string SortBy,
    string SortDir);
