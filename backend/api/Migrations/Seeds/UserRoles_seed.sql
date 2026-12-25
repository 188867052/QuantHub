-- 给所有用户默认 user 角色。
-- 只清理 RoleKey=N'user' 的默认授权，保留 admin / support 等非默认授权
-- （AdminBootstrapper 授予的管理员授权不在此清理范围内，重启后依然保留）。
DELETE FROM [UserRoles] WHERE [RoleKey] = N'user';

INSERT INTO [UserRoles] ([UserId], [RoleKey])
SELECT [Users].[Id], N'user' FROM [Users]
WHERE NOT EXISTS (
    SELECT 1 FROM [UserRoles]
    WHERE [UserRoles].[UserId] = [Users].[Id] AND [UserRoles].[RoleKey] = N'user'
);
