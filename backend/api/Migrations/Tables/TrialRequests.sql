CREATE TABLE IF NOT EXISTS [TrialRequests] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_TrialRequests] PRIMARY KEY AUTOINCREMENT,
    [Email] TEXT NOT NULL,
    [Company] TEXT NULL,
    [Purpose] TEXT NULL,
    [Status] TEXT NOT NULL DEFAULT 'Pending',
    [ReviewedAtUtc] TEXT NULL,
    [ReviewNote] TEXT NULL,
    [TokenId] INTEGER NULL,
    [CreatedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_TrialRequests_Status_Id]
    ON [TrialRequests] ([Status], [Id]);

CREATE INDEX IF NOT EXISTS [IX_TrialRequests_Email]
    ON [TrialRequests] ([Email]);
