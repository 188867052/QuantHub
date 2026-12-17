CREATE TABLE IF NOT EXISTS [NameChanges] (
    [TsCode] TEXT NOT NULL,
    [StartDate] TEXT NOT NULL,
    [Name] TEXT NOT NULL,
    [EndDate] TEXT NULL,
    [AnnDate] TEXT NULL,
    [ChangeReason] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_NameChanges] PRIMARY KEY ([TsCode], [StartDate], [Name])
);

CREATE INDEX IF NOT EXISTS [IX_NameChanges_TsCode] ON [NameChanges] ([TsCode]);
