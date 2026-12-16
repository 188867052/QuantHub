INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT 'admin', [PermissionKey] FROM [Permissions]
WHERE NOT EXISTS (
    SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = 'admin' AND [PermissionKey] = [Permissions].[PermissionKey]
);

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT 'support', 'tickets.manage'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = 'support' AND [PermissionKey] = 'tickets.manage');

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT 'user', 'tickets.create'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = 'user' AND [PermissionKey] = 'tickets.create');

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT 'user', 'tickets.read.mine'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = 'user' AND [PermissionKey] = 'tickets.read.mine');
