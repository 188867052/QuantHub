CREATE TABLE IF NOT EXISTS [fx_reserves] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fx_reserves] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [ann_date] TEXT NULL,
    [fc_res_usd] REAL NULL,
    [fc_res_sdr] REAL NULL,
    [usd_sdr] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fx_reserves_StockCode] ON [fx_reserves] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fx_reserves_DataDate] ON [fx_reserves] ([DataDate]);
