IF OBJECT_ID(N'[dbo].[UserRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserRoles] (
        [UserId] int NOT NULL,
        [RoleKey] nvarchar(64) NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleKey]),
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Roles_RoleKey] FOREIGN KEY ([RoleKey]) REFERENCES [dbo].[Roles] ([RoleKey]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[UserRoles]', N'U') AND [name] = N'IX_UserRoles_RoleKey')
CREATE INDEX [IX_UserRoles_RoleKey] ON [dbo].[UserRoles] ([RoleKey]);
