using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuantFold.Api.Data;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// 系统变量的读写服务。运行时配置（如 Tushare 的地址与 token）优先取自 SystemVariables 表，
/// 表中未配置时回退到 appsettings / 环境变量，这样界面改完立即生效、无需重启。
/// </summary>
public sealed class SystemVariableService
{
    private readonly AppDbContext _db;
    private readonly TushareOptions _fallback;

    public SystemVariableService(AppDbContext db, IOptions<TushareOptions> fallback)
    {
        _db = db;
        _fallback = fallback.Value;
    }

    public async Task<SystemVariablePage> ListPageAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var filter = (search ?? string.Empty).Trim();
        var query = _db.SystemVariables.AsNoTracking().AsQueryable();
        query = query.Where(v => v.VariableName != SystemVariableKeys.TushareToken
            && v.VariableName != SystemVariableKeys.TushareTokenExpiresAtUtc);
        if (filter.Length > 0)
            query = query.Where(v => v.VariableName.Contains(filter)
                || (v.Description != null && v.Description.Contains(filter)));

        var total = await query.CountAsync(ct);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(Math.Max(1, page), totalPages);
        var items = await query.OrderBy(v => v.VariableName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return new SystemVariablePage(items, total, page, pageSize);
    }

    public sealed record SystemVariablePage(List<SystemVariable> Items, int Total, int Page, int PageSize);

    public async Task<SystemVariable?> GetAsync(string name, CancellationToken ct = default)
        => await _db.SystemVariables.AsNoTracking().FirstOrDefaultAsync(v => v.VariableName == name, ct);

    public async Task<bool> IsDemoAccountOneClickLoginEnabledAsync(CancellationToken ct = default)
    {
        var variable = await GetAsync(SystemVariableKeys.DemoAccountOneClickLoginEnabled, ct);
        if (variable == null)
            return true;
        if (!bool.TryParse(variable.VariableValue, out var enabled))
            throw new InvalidOperationException(
                $"System variable '{SystemVariableKeys.DemoAccountOneClickLoginEnabled}' must be 'true' or 'false'.");
        return enabled;
    }

    public async Task<Dictionary<string, string>> GetValuesAsync(IEnumerable<string> names, CancellationToken ct = default)
    {
        var keys = names.Distinct().ToArray();
        var rows = await _db.SystemVariables.AsNoTracking()
            .Where(v => keys.Contains(v.VariableName))
            .Select(v => new { v.VariableName, v.VariableValue })
            .ToListAsync(ct);
        return rows.ToDictionary(row => row.VariableName, row => row.VariableValue, StringComparer.Ordinal);
    }

    /// <summary>
    /// 新增或更新变量。value 传 null 表示保留原值（用于编辑敏感项时不回填明文）。
    /// </summary>
    public async Task<SystemVariable> SetAsync(
        string name,
        string? value,
        string? valueType = null,
        string? description = null,
        bool isSecret = false,
        CancellationToken ct = default)
    {
        var key = (name ?? string.Empty).Trim();
        if (key.Length == 0)
            throw new InvalidOperationException("变量名不能为空。");

        var row = await _db.SystemVariables.FirstOrDefaultAsync(v => v.VariableName == key, ct);
        if (row == null)
        {
            row = new SystemVariable
            {
                VariableName = key,
                VariableValue = value ?? string.Empty,
                ValueType = string.IsNullOrWhiteSpace(valueType) ? "string" : valueType.Trim(),
                Description = description,
                IsSecret = isSecret,
                UpdatedAtUtc = DateTime.UtcNow
            };
            _db.SystemVariables.Add(row);
        }
        else
        {
            if (value != null) row.VariableValue = value;
            if (!string.IsNullOrWhiteSpace(valueType)) row.ValueType = valueType.Trim();
            if (description != null) row.Description = description;
            row.IsSecret = isSecret;
            row.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return row;
    }

    public async Task<bool> DeleteAsync(string name, CancellationToken ct = default)
    {
        var row = await _db.SystemVariables.FirstOrDefaultAsync(v => v.VariableName == name, ct);
        if (row == null) return false;
        _db.SystemVariables.Remove(row);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>解析当前生效的 Tushare 连接参数（系统变量优先，appsettings 回退）。</summary>
    public async Task<TushareConnection> GetTushareConnectionAsync(CancellationToken ct = default)
    {
        var values = await GetValuesAsync(new[]
        {
            SystemVariableKeys.TushareBaseUrl,
            SystemVariableKeys.TushareToken,
            SystemVariableKeys.TushareTimeoutSeconds,
            SystemVariableKeys.TusharePageLimit
        }, ct);

        string Resolve(string key, string fallback)
            => values.TryGetValue(key, out var v) && !string.IsNullOrWhiteSpace(v) ? v.Trim() : fallback;

        var baseUrl = Resolve(SystemVariableKeys.TushareBaseUrl, _fallback.BaseUrl);
        var token = Resolve(SystemVariableKeys.TushareToken, _fallback.Token);
        var timeout = ParsePositiveInt(Resolve(SystemVariableKeys.TushareTimeoutSeconds, _fallback.TimeoutSeconds.ToString()), _fallback.TimeoutSeconds, 300);
        var limit = ParsePositiveInt(Resolve(SystemVariableKeys.TusharePageLimit, _fallback.PageLimit.ToString()), _fallback.PageLimit, 10000);

        return new TushareConnection(baseUrl, token, timeout, limit);
    }

    private static int ParsePositiveInt(string raw, int fallback, int max)
        => int.TryParse(raw, out var parsed) && parsed > 0 ? Math.Min(parsed, max) : fallback;

    /// <summary>敏感值脱敏：仅保留首尾各 4 位。</summary>
    public static string Mask(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Length <= 8) return new string('*', value.Length);
        return $"{value[..4]}{new string('*', Math.Min(16, value.Length - 8))}{value[^4..]}";
    }
}
