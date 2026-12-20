CREATE TABLE IF NOT EXISTS [fund_mmf_kofia] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_mmf_kofia] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [value_type] TEXT NULL,
    [asset_management_firm] TEXT NULL,
    [mmf_total] REAL NULL,
    [mmf_individual] REAL NULL,
    [mmf_corporate] REAL NULL,
    [mmf_under_former_law] REAL NULL,
    [change_prev_day] REAL NULL,
    [change_prev_month] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_mmf_kofia_StockCode] ON [fund_mmf_kofia] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_mmf_kofia_DataDate] ON [fund_mmf_kofia] ([DataDate]);
