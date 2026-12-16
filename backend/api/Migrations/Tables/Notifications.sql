CREATE TABLE IF NOT EXISTS [Notifications] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_Notifications] PRIMARY KEY AUTOINCREMENT,
    [UserId] INTEGER NOT NULL,
    [Kind] TEXT NOT NULL,
    [Title] TEXT NOT NULL,
    [Message] TEXT NOT NULL,
    [LinkUrl] TEXT NULL,
    [IsRead] INTEGER NOT NULL DEFAULT 0,
    [CreatedAtUtc] TEXT NOT NULL,
    [ReadAtUtc] TEXT NULL,
    CONSTRAINT [FK_Notifications_Users_UserId]
        FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS [IX_Notifications_UserId_Id] ON [Notifications] ([UserId], [Id]);
CREATE INDEX IF NOT EXISTS [IX_Notifications_UserId_IsRead] ON [Notifications] ([UserId], [IsRead]);
