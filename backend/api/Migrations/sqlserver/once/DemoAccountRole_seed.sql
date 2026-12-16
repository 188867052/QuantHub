-- 演示账户需要默认的 user 角色，否则因 RBAC 校验会被 403 拒绝。
INSERT INTO [dbo].[UserRoles] ([UserId], [RoleKey])
SELECT [Users].[Id], N'user' FROM [dbo].[Users]
WHERE [Users].[Email] = N'demo@quantfold.dev'
  AND NOT EXISTS (
      SELECT 1 FROM [dbo].[UserRoles]
      WHERE [UserRoles].[UserId] = [Users].[Id] AND [UserRoles].[RoleKey] = N'user'
  );
