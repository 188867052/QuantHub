CREATE TABLE IF NOT EXISTS [hk_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_hk_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [fullname] TEXT NULL,
    [enname] TEXT NULL,
    [cn_spell] TEXT NULL,
    [market] TEXT NULL,
    [list_status] TEXT NULL,
    [list_date] TEXT NULL,
    [delist_date] TEXT NULL,
    [trade_unit] REAL NULL,
    [isin] TEXT NULL,
    [curr_type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_hk_basic_StockCode] ON [hk_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_hk_basic_DataDate] ON [hk_basic] ([DataDate]);
