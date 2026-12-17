using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>daily</c>（doc_id=27，A股日线行情）。
/// 与其他任务不同，本任务的实现是 Python 脚本 <c>python/daily_sync.py</c>：
/// 这里只负责解析运行时配置、定位 SQLite 数据库并把脚本交给
/// <see cref="PythonSyncJobRunner"/> 执行，日志与运行记录仍由 .NET 统一落库。
/// </summary>
public sealed class DailyQuoteSyncJob : ISyncJob
{
    private const string ScriptFile = "daily_sync.py";
    private const string DaysVariable = "Sync.DailyDays";
    private const string StartVariable = "Sync.DailyStartDate";
    private const string EndVariable = "Sync.DailyEndDate";

    public string JobKey => "tushare.daily";
    public string ApiName => "daily";
    public string DisplayName => "A股日线行情（Tushare daily · Python）";
    public string Runtime => "python";

    private readonly PythonSyncJobRunner _runner;

    public DailyQuoteSyncJob(PythonSyncJobRunner runner) => _runner = runner;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        // SystemVariableService is scoped, so it is taken from the run context instead of DI.
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        if (string.IsNullOrWhiteSpace(connection.Token))
            throw new InvalidOperationException("Tushare token 未配置。请在管理后台「系统变量」页面设置 Tushare.Token 后重试。");

        var provider = ctx.Db.Database.ProviderName ?? string.Empty;
        if (!provider.Contains("Sqlite", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Python 同步任务当前仅支持 SQLite，当前数据库提供程序为 {provider}。");

        var connectionString = ctx.Db.Database.GetConnectionString();
        var dbPath = new SqliteConnectionStringBuilder(connectionString).DataSource;
        if (string.IsNullOrWhiteSpace(dbPath))
            throw new InvalidOperationException("无法从连接字符串解析 SQLite 数据库路径。");

        var values = await ctx.Variables.GetValuesAsync(new[] { DaysVariable, StartVariable, EndVariable }, ct);
        string Value(string key, string fallback)
            => values.TryGetValue(key, out var v) ? v.Trim() : fallback;

        var env = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["QDC_TUSHARE_TOKEN"] = connection.Token,
            ["QDC_TUSHARE_BASE_URL"] = connection.BaseUrl,
            ["QDC_TUSHARE_PAGE_LIMIT"] = connection.PageLimit.ToString(),
            ["QDC_TUSHARE_TIMEOUT"] = connection.TimeoutSeconds.ToString(),
            ["QDC_DB_PATH"] = dbPath,
            ["QDC_DAILY_DAYS"] = Value(DaysVariable, "5"),
            ["QDC_DAILY_START_DATE"] = Value(StartVariable, string.Empty),
            ["QDC_DAILY_END_DATE"] = Value(EndVariable, string.Empty)
        };

        await ctx.InfoAsync(
            $"准备执行 Python 任务 {ScriptFile}：接口 {connection.BaseUrl}，单页 {connection.PageLimit} 行，"
            + $"交易日数 {env["QDC_DAILY_DAYS"]}，数据库 {dbPath}。");
        return await _runner.RunAsync(ScriptFile, env, ctx, ct);
    }
}
