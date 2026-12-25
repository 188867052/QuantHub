using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Services.Sync;

public partial class Program
{
    /// <summary>应用启动前的一次性初始化：迁移、管理员账户、同步任务种子。</summary>
    private static async Task InitializeAsync(WebApplication app, IConfiguration configuration)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await MigrationRunner.ApplyAsync(
            db.Database.GetDbConnection(),
            Path.Combine(AppContext.BaseDirectory, "Migrations"),
            configuration["Release:Ref"]);
        // 理杏仁公司接口：按配置为 53 个接口各自建独立表，并把旧通用表数据迁移过去。
        await LixingerCompanyTableInitializer.EnsureAsync(db);
        // Tushare 积分接口：按配置为新增接口各自建独立表（幂等补列）。
        await TushareApiTableInitializer.EnsureAsync(db);
        // 数据监控页从 SQL Server 系统目录读取行数，启动时先建立监控快照。
        await scope.ServiceProvider.GetRequiredService<TableStatsService>().EnsureDatasetStatsAsync();
        await AdminBootstrapper.ProvisionAsync(db, configuration["Bootstrap:AdminEmail"]);

        var syncRegistry = scope.ServiceProvider.GetRequiredService<SyncJobRegistry>();
        await SyncJobSeeder.SeedAsync(db, syncRegistry);
        // 任务种子完成后写入监控物化快照：列表页直接读 SyncJobs，不再逐表查询。
        await scope.ServiceProvider.GetRequiredService<TableStatsService>().RefreshAllMonitorSnapshotsAsync();
    }
}
