CREATE TABLE IF NOT EXISTS [lixinger_cn_operation_revenue_constitution] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_operation_revenue_constitution] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [declarationDate] TEXT NULL,
    [dataList] TEXT NULL,
    [d_oi] INTEGER NULL,
    [o_oi] INTEGER NULL,
    [o_oc] INTEGER NULL,
    [o_gp_m] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_operation_revenue_constitution_StockCode] ON [lixinger_cn_operation_revenue_constitution] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_operation_revenue_constitution_DataDate] ON [lixinger_cn_operation_revenue_constitution] ([DataDate]);
