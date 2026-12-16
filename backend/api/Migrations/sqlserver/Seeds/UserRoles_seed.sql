-- 给所有用户默认 user 角色。
-- 只清理 RoleKey='user' 的默认授权，保留 admin / support 等非默认授权
-- （AdminBootstrapper 授予的管理员授权不在此清理范围内，重启后依然保留）。
DELETE FROM [dbo].[UserRoles] WHERE [RoleKey] = N'user';

INSERT INTO [dbo].[UserRoles] ([UserId], [RoleKey])
SELECT [dbo].[Users].[Id], N'user' FROM [dbo].[Users]
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[UserRoles]
    WHERE [dbo].[UserRoles].[UserId] = [dbo].[Users].[Id] AND [dbo].[UserRoles].[RoleKey] = N'user'
);
