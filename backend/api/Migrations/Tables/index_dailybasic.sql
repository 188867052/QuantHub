CREATE TABLE IF NOT EXISTS [index_dailybasic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_index_dailybasic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [total_mv] REAL NULL,
    [float_mv] REAL NULL,
    [total_share] REAL NULL,
    [float_share] REAL NULL,
    [free_share] REAL NULL,
    [turnover_rate] REAL NULL,
    [turnover_rate_f] REAL NULL,
    [pe] REAL NULL,
    [pe_ttm] REAL NULL,
    [pb] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_index_dailybasic_StockCode] ON [index_dailybasic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_index_dailybasic_DataDate] ON [index_dailybasic] ([DataDate]);
