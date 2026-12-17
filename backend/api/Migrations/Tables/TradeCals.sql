CREATE TABLE IF NOT EXISTS [TradeCals] (
    [Exchange] TEXT NOT NULL,
    [CalDate] TEXT NOT NULL,
    [IsOpen] TEXT NULL,
    [PretradeDate] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_TradeCals] PRIMARY KEY ([Exchange], [CalDate])
);

CREATE INDEX IF NOT EXISTS [IX_TradeCals_CalDate] ON [TradeCals] ([CalDate]);
