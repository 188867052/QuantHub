CREATE TABLE IF NOT EXISTS [ths_member] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ths_member] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [con_code] TEXT NULL,
    [con_name] TEXT NULL,
    [weight] REAL NULL,
    [in_date] TEXT NULL,
    [out_date] TEXT NULL,
    [is_new] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ths_member_StockCode] ON [ths_member] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ths_member_DataDate] ON [ths_member] ([DataDate]);
