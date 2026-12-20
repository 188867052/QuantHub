CREATE TABLE IF NOT EXISTS [dc_member] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_dc_member] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [con_code] TEXT NULL,
    [name] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_dc_member_StockCode] ON [dc_member] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_dc_member_DataDate] ON [dc_member] ([DataDate]);
