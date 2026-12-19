using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Services.Sync;

public partial class Program
{
    /// <summary>应用启动前的一次性初始化：迁移、管理员账户、同步任务种子。</summary>
    private static async Task InitializeAsync(WebApplication app, IConfiguration configuration)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await MigrationRunner.ApplyAsync(
            db.Database.GetDbConnection(),
            Path.Combine(AppContext.BaseDirectory, "Migrations"));
        await AdminBootstrapper.ProvisionAsync(db, configuration["Bootstrap:AdminEmail"]);

        var syncRegistry = scope.ServiceProvider.GetRequiredService<SyncJobRegistry>();
        await SyncJobSeeder.SeedAsync(db, syncRegistry);
    }
}
