CREATE TABLE IF NOT EXISTS [hm_list] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_hm_list] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [desc] TEXT NULL,
    [orgs] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_hm_list_StockCode] ON [hm_list] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_hm_list_DataDate] ON [hm_list] ([DataDate]);
