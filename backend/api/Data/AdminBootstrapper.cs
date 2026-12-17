using Microsoft.EntityFrameworkCore;

namespace QuantFold.Api.Data;

public static class AdminBootstrapper
{
    private const string BootstrapSettingKey = "BootstrapAdminProvisioned";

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
            return;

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
