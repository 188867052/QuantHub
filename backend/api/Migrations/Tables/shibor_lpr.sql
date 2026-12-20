CREATE TABLE IF NOT EXISTS [shibor_lpr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_shibor_lpr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_shibor_lpr_StockCode] ON [shibor_lpr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_shibor_lpr_DataDate] ON [shibor_lpr] ([DataDate]);
