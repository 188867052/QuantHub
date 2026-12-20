CREATE TABLE IF NOT EXISTS [ft_limit] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ft_limit] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [up_limit] REAL NULL,
    [down_limit] REAL NULL,
    [m_ratio] REAL NULL,
    [cont] TEXT NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ft_limit_StockCode] ON [ft_limit] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ft_limit_DataDate] ON [ft_limit] ([DataDate]);
