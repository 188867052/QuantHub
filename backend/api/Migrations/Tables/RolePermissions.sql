IF OBJECT_ID(N'[dbo].[RolePermissions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[RolePermissions] (
        [RoleKey] nvarchar(64) NOT NULL,
        [PermissionKey] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([RoleKey], [PermissionKey]),
        CONSTRAINT [FK_RolePermissions_Roles_RoleKey] FOREIGN KEY ([RoleKey]) REFERENCES [dbo].[Roles] ([RoleKey]) ON DELETE CASCADE,
        CONSTRAINT [FK_RolePermissions_Permissions_PermissionKey] FOREIGN KEY ([PermissionKey]) REFERENCES [dbo].[Permissions] ([PermissionKey]) ON DELETE CASCADE
    );
END;


