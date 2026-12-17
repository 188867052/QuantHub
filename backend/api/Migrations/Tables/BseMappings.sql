CREATE TABLE IF NOT EXISTS [BseMappings] (
    [OCode] TEXT NOT NULL,
    [NCode] TEXT NOT NULL,
    [Name] TEXT NULL,
    [ListDate] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_BseMappings] PRIMARY KEY ([OCode], [NCode])
);
