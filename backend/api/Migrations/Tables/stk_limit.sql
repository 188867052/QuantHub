CREATE TABLE IF NOT EXISTS [stk_limit] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_limit] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [pre_close] REAL NULL,
    [up_limit] REAL NULL,
    [down_limit] REAL NULL,
    [asset_type] TEXT NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_limit_StockCode] ON [stk_limit] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_limit_DataDate] ON [stk_limit] ([DataDate]);
