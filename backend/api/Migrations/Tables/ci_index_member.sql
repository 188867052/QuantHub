CREATE TABLE IF NOT EXISTS [ci_index_member] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ci_index_member] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [l1_code] TEXT NULL,
    [l1_name] TEXT NULL,
    [l2_code] TEXT NULL,
    [l2_name] TEXT NULL,
    [l3_code] TEXT NULL,
    [l3_name] TEXT NULL,
    [name] TEXT NULL,
    [in_date] TEXT NULL,
    [out_date] TEXT NULL,
    [is_new] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ci_index_member_StockCode] ON [ci_index_member] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ci_index_member_DataDate] ON [ci_index_member] ([DataDate]);
