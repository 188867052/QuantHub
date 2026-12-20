CREATE TABLE IF NOT EXISTS [daily_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_daily_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [close] REAL NULL,
    [turnover_rate] REAL NULL,
    [turnover_rate_f] REAL NULL,
    [volume_ratio] REAL NULL,
    [pe] REAL NULL,
    [pe_ttm] REAL NULL,
    [pb] REAL NULL,
    [ps] REAL NULL,
    [ps_ttm] REAL NULL,
    [dv_ratio] REAL NULL,
    [dv_ttm] REAL NULL,
    [total_share] REAL NULL,
    [float_share] REAL NULL,
    [free_share] REAL NULL,
    [total_mv] REAL NULL,
    [circ_mv] REAL NULL,
    [limit_status] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_daily_basic_StockCode] ON [daily_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_daily_basic_DataDate] ON [daily_basic] ([DataDate]);
