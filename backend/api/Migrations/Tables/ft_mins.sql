CREATE TABLE IF NOT EXISTS [ft_mins] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ft_mins] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [trade_time] TEXT NULL,
    [open] REAL NULL,
    [close] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [vol] INTEGER NULL,
    [amount] REAL NULL,
    [oi] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ft_mins_StockCode] ON [ft_mins] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ft_mins_DataDate] ON [ft_mins] ([DataDate]);
