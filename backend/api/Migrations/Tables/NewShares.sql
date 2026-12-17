CREATE TABLE IF NOT EXISTS [NewShares] (
    [TsCode] TEXT NOT NULL CONSTRAINT [PK_NewShares] PRIMARY KEY,
    [SubCode] TEXT NULL,
    [Name] TEXT NULL,
    [IpoDate] TEXT NULL,
    [IssueDate] TEXT NULL,
    [Amount] REAL NULL,
    [MarketAmount] REAL NULL,
    [Price] REAL NULL,
    [Pe] REAL NULL,
    [LimitAmount] REAL NULL,
    [Funds] REAL NULL,
    [Ballot] REAL NULL,
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_NewShares_IpoDate] ON [NewShares] ([IpoDate]);
