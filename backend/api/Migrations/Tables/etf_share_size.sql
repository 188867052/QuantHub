CREATE TABLE IF NOT EXISTS [etf_share_size] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_etf_share_size] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [etf_name] TEXT NULL,
    [total_share] REAL NULL,
    [total_size] REAL NULL,
    [nav] REAL NULL,
    [close] REAL NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_etf_share_size_StockCode] ON [etf_share_size] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_etf_share_size_DataDate] ON [etf_share_size] ([DataDate]);
