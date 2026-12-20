CREATE TABLE IF NOT EXISTS [fut_rcpt_mat] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_rcpt_mat] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [fut_code] TEXT NULL,
    [fut_name] TEXT NULL,
    [unit] TEXT NULL,
    [cur_month] REAL NULL,
    [next_month] REAL NULL,
    [next_two_month] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_rcpt_mat_StockCode] ON [fut_rcpt_mat] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_rcpt_mat_DataDate] ON [fut_rcpt_mat] ([DataDate]);
