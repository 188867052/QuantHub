INSERT INTO [UserRoles] ([UserId], [RoleKey])
SELECT [Users].[Id], 'user' FROM [Users]
WHERE NOT EXISTS (
    SELECT 1 FROM [UserRoles]
    WHERE [UserRoles].[UserId] = [Users].[Id] AND [UserRoles].[RoleKey] = 'user'
);
