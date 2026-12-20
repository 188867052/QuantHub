CREATE TABLE IF NOT EXISTS [lixinger_cn_fundamental_other_financial] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_fundamental_other_financial] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [pe_ttm] REAL NULL,
    [ps_ttm] REAL NULL,
    [pcf_ttm] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_fundamental_other_financial_StockCode] ON [lixinger_cn_fundamental_other_financial] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_fundamental_other_financial_DataDate] ON [lixinger_cn_fundamental_other_financial] ([DataDate]);
