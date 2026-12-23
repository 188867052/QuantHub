namespace QuantHub.Api.Models;

public sealed class AccessRole
{
    public required string RoleKey { get; set; }
    public required string DisplayName { get; set; }
    public required string Description { get; set; }
}

public sealed class AccessPermission
{
    public required string PermissionKey { get; set; }
    public required string DisplayName { get; set; }
    public required string Description { get; set; }
}

public sealed class RolePermission
{
    public required string RoleKey { get; set; }
    public required string PermissionKey { get; set; }
}

public sealed class UserRole
{
    public int UserId { get; set; }
    public required string RoleKey { get; set; }
}

public sealed class SystemSetting
{
    public required string SettingKey { get; set; }
    public required string SettingValue { get; set; }
    public DateTimeOffset ModifiedAtUtc { get; set; }
}
