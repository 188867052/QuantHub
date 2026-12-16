CREATE TABLE IF NOT EXISTS [UserRoles] (
    [UserId] INTEGER NOT NULL,
    [RoleKey] TEXT NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleKey]),
    CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRoles_Roles_RoleKey] FOREIGN KEY ([RoleKey]) REFERENCES [Roles] ([RoleKey]) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS [IX_UserRoles_RoleKey] ON [UserRoles] ([RoleKey]);
