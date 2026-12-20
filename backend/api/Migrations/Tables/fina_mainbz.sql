CREATE TABLE IF NOT EXISTS [fina_mainbz] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fina_mainbz] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [end_date] TEXT NULL,
    [bz_item] TEXT NULL,
    [bz_code] TEXT NULL,
    [bz_sales] REAL NULL,
    [bz_profit] REAL NULL,
    [bz_cost] REAL NULL,
    [curr_type] TEXT NULL,
    [update_flag] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fina_mainbz_StockCode] ON [fina_mainbz] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fina_mainbz_DataDate] ON [fina_mainbz] ([DataDate]);
