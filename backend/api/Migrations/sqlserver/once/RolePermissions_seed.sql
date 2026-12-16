INSERT INTO [dbo].[RolePermissions] ([RoleKey], [PermissionKey])
SELECT N'admin', [PermissionKey] FROM [dbo].[Permissions]
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[RolePermissions]
    WHERE [RoleKey] = N'admin' AND [PermissionKey] = [dbo].[Permissions].[PermissionKey]
);

INSERT INTO [dbo].[RolePermissions] ([RoleKey], [PermissionKey])
SELECT N'support', N'tickets.manage'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[RolePermissions] WHERE [RoleKey] = N'support' AND [PermissionKey] = N'tickets.manage');

INSERT INTO [dbo].[RolePermissions] ([RoleKey], [PermissionKey])
SELECT N'user', N'tickets.create'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[RolePermissions] WHERE [RoleKey] = N'user' AND [PermissionKey] = N'tickets.create');

INSERT INTO [dbo].[RolePermissions] ([RoleKey], [PermissionKey])
SELECT N'user', N'tickets.read.mine'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[RolePermissions] WHERE [RoleKey] = N'user' AND [PermissionKey] = N'tickets.read.mine');
