CREATE TABLE IF NOT EXISTS [stk_surv] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_surv] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [surv_date] TEXT NULL,
    [fund_visitors] TEXT NULL,
    [rece_place] TEXT NULL,
    [rece_mode] TEXT NULL,
    [rece_org] TEXT NULL,
    [org_type] TEXT NULL,
    [comp_rece] TEXT NULL,
    [content] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_surv_StockCode] ON [stk_surv] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_surv_DataDate] ON [stk_surv] ([DataDate]);
