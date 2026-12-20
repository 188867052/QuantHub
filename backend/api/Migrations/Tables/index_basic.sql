CREATE TABLE IF NOT EXISTS [index_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_index_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [fullname] TEXT NULL,
    [market] TEXT NULL,
    [publisher] TEXT NULL,
    [index_type] TEXT NULL,
    [category] TEXT NULL,
    [base_date] TEXT NULL,
    [base_point] REAL NULL,
    [list_date] TEXT NULL,
    [weight_rule] TEXT NULL,
    [desc] TEXT NULL,
    [exp_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_index_basic_StockCode] ON [index_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_index_basic_DataDate] ON [index_basic] ([DataDate]);
