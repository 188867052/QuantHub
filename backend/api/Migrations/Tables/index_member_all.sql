CREATE TABLE IF NOT EXISTS [index_member_all] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_index_member_all] PRIMARY KEY,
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

CREATE INDEX IF NOT EXISTS [IX_index_member_all_StockCode] ON [index_member_all] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_index_member_all_DataDate] ON [index_member_all] ([DataDate]);
