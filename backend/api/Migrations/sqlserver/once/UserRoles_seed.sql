INSERT INTO [dbo].[UserRoles] ([UserId], [RoleKey])
SELECT [dbo].[Users].[Id], N'user' FROM [dbo].[Users]
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[UserRoles]
    WHERE [dbo].[UserRoles].[UserId] = [dbo].[Users].[Id] AND [dbo].[UserRoles].[RoleKey] = N'user'
);
