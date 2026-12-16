-- 演示账户需要默认的 user 角色，否则因 RBAC 校验会被 403 拒绝。
INSERT INTO [UserRoles] ([UserId], [RoleKey])
SELECT [Users].[Id], 'user' FROM [Users]
WHERE [Users].[Email] = 'demo@quantfold.dev'
  AND NOT EXISTS (
      SELECT 1 FROM [UserRoles]
      WHERE [UserRoles].[UserId] = [Users].[Id] AND [UserRoles].[RoleKey] = 'user'
  );
