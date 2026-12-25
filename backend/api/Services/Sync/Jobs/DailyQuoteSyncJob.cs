using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace QuantHub.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>daily</c>（doc_id=27，A股日线行情）。
/// 与其他任务不同，本任务的实现是 Python 脚本 <c>python/daily_sync.py</c>：
/// 这里只负责解析运行时配置、生成 ODBC 连接串并把脚本交给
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
        if (!provider.Contains("SqlServer", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Python 同步任务当前仅支持 SQL Server，当前数据库提供程序为 {provider}。");

        var connectionString = ctx.Db.Database.GetConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("无法获取 SQL Server 连接字符串。");

        var odbcConnectionString = ToOdbcConnectionString(connectionString);

        var values = await ctx.Variables.GetValuesAsync(new[] { DaysVariable, StartVariable, EndVariable }, ct);
        string Value(string key, string fallback)
            => values.TryGetValue(key, out var v) ? v.Trim() : fallback;

        var env = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["QDC_TUSHARE_TOKEN"] = connection.Token,
            ["QDC_TUSHARE_BASE_URL"] = connection.BaseUrl,
            ["QDC_TUSHARE_PAGE_LIMIT"] = connection.PageLimit.ToString(),
            ["QDC_TUSHARE_TIMEOUT"] = connection.TimeoutSeconds.ToString(),
            ["QDC_DB_CONNECTION"] = odbcConnectionString,
            ["QDC_DAILY_DAYS"] = Value(DaysVariable, "5"),
            ["QDC_DAILY_START_DATE"] = Value(StartVariable, string.Empty),
            ["QDC_DAILY_END_DATE"] = Value(EndVariable, string.Empty)
        };

        var sqlBuilder = new SqlConnectionStringBuilder(connectionString);
        await ctx.InfoAsync(
            $"准备执行 Python 任务 {ScriptFile}：接口 {connection.BaseUrl}，单页 {connection.PageLimit} 行，"
            + $"交易日数 {env["QDC_DAILY_DAYS"]}，数据库 {sqlBuilder.InitialCatalog}@{sqlBuilder.DataSource}。");
        return await _runner.RunAsync(ScriptFile, env, ctx, ct);
    }

    internal static string ToOdbcConnectionString(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var parts = new List<string>
        {
            "DRIVER={ODBC Driver 18 for SQL Server}",
            $"SERVER={builder.DataSource}",
            $"DATABASE={builder.InitialCatalog}",
            $"Trusted_Connection={(builder.IntegratedSecurity ? "yes" : "no")}",
            $"Encrypt={(builder.Encrypt ? "yes" : "no")}",
            $"TrustServerCertificate={(builder.TrustServerCertificate ? "yes" : "no")}"
        };
        if (!builder.IntegratedSecurity)
        {
            parts.Add($"Uid={builder.UserID}");
            parts.Add($"Pwd={builder.Password}");
        }
        return string.Join(";", parts);
    }
}
