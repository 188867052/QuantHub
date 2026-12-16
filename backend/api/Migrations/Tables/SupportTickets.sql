CREATE TABLE IF NOT EXISTS [SupportTickets] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_SupportTickets] PRIMARY KEY AUTOINCREMENT,
    [UserId] INTEGER NOT NULL,
    [Type] TEXT NOT NULL,
    [Subject] TEXT NOT NULL,
    [Message] TEXT NOT NULL,
    [Market] TEXT NULL,
    [Symbols] TEXT NULL,
    [Frequency] TEXT NULL,
    [DateFrom] TEXT NULL,
    [DateTo] TEXT NULL,
    [RequestedFields] TEXT NULL,
    [Status] TEXT NOT NULL,
    [CreatedAtUtc] TEXT NOT NULL,
    CONSTRAINT [FK_SupportTickets_Users_UserId]
        FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS [IX_SupportTickets_UserId_Id]
    ON [SupportTickets] ([UserId], [Id]);
