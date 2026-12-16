CREATE TABLE IF NOT EXISTS [RolePermissions] (
    [RoleKey] TEXT NOT NULL,
    [PermissionKey] TEXT NOT NULL,
    CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([RoleKey], [PermissionKey]),
    CONSTRAINT [FK_RolePermissions_Roles_RoleKey] FOREIGN KEY ([RoleKey]) REFERENCES [Roles] ([RoleKey]) ON DELETE CASCADE,
    CONSTRAINT [FK_RolePermissions_Permissions_PermissionKey] FOREIGN KEY ([PermissionKey]) REFERENCES [Permissions] ([PermissionKey]) ON DELETE CASCADE
);
