CREATE TABLE IF NOT EXISTS [cn_cpi] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cn_cpi] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [nt_val] REAL NULL,
    [nt_yoy] REAL NULL,
    [nt_mom] REAL NULL,
    [nt_accu] REAL NULL,
    [town_val] REAL NULL,
    [town_yoy] REAL NULL,
    [town_mom] REAL NULL,
    [town_accu] REAL NULL,
    [cnt_val] REAL NULL,
    [cnt_yoy] REAL NULL,
    [cnt_mom] REAL NULL,
    [cnt_accu] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cn_cpi_StockCode] ON [cn_cpi] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cn_cpi_DataDate] ON [cn_cpi] ([DataDate]);
