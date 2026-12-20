CREATE TABLE IF NOT EXISTS [broker_recommend] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_broker_recommend] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [broker] TEXT NULL,
    [name] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_broker_recommend_StockCode] ON [broker_recommend] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_broker_recommend_DataDate] ON [broker_recommend] ([DataDate]);
