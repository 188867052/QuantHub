using Microsoft.EntityFrameworkCore;

namespace QuantHub.Api.Data;

public static class AdminBootstrapper
{
    private const string BootstrapSettingKey = "BootstrapAdminProvisioned";

    /// <summary>
    /// 启动时引导管理员：只提升“本次启动之前已经存在”的账户。
    /// 若配置的邮箱还没有账户，则把“已评估、无账户”写进 SystemSettings 并结束，
    /// 之后该邮箱再被注册（包括被抢注）也不会自动提权；需要提权时由现有管理员在后台授予角色。
    /// </summary>
    public static async Task ProvisionAsync(
        AppDbContext db,
        string? configuredEmail,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(configuredEmail))
            return;

        var provisioned = await db.SystemSettings.AnyAsync(
            setting => setting.SettingKey == BootstrapSettingKey,
            cancellationToken);
        if (provisioned)
            return;

        var email = configuredEmail.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(
            account => account.Email == email,
            cancellationToken);

        if (user is null)
        {
            db.SystemSettings.Add(new Models.SystemSetting
            {
                SettingKey = BootstrapSettingKey,
                SettingValue = "skipped:account-not-found",
                ModifiedAtUtc = DateTimeOffset.UtcNow
            });
            await db.SaveChangesAsync(cancellationToken);
            Console.Error.WriteLine(
                $"[bootstrap] 管理员邮箱 {email} 当前没有对应账户，已跳过自动提权。" +
                $"如需恢复，请先创建该账户并删除 SystemSettings 中的 {BootstrapSettingKey} 记录后重启。");
            return;
        }

        var adminRoleExists = await db.Roles.AnyAsync(role => role.RoleKey == "admin", cancellationToken);
        if (!adminRoleExists)
            throw new InvalidOperationException("The default admin role has not been seeded.");

        if (!await db.UserRoles.AnyAsync(
                userRole => userRole.UserId == user.Id && userRole.RoleKey == "admin",
                cancellationToken))
        {
            db.UserRoles.Add(new Models.UserRole { UserId = user.Id, RoleKey = "admin" });
        }

        db.SystemSettings.Add(new Models.SystemSetting
        {
            SettingKey = BootstrapSettingKey,
            SettingValue = email,
            ModifiedAtUtc = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);
    }
}
