CREATE TABLE IF NOT EXISTS [tdx_member] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_tdx_member] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [con_code] TEXT NULL,
    [con_name] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_tdx_member_StockCode] ON [tdx_member] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_tdx_member_DataDate] ON [tdx_member] ([DataDate]);
