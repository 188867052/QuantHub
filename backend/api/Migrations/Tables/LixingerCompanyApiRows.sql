CREATE TABLE IF NOT EXISTS [LixingerCompanyApiRows] (
    [ApiKey] TEXT NOT NULL,
    [RowKey] TEXT NOT NULL,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_LixingerCompanyApiRows] PRIMARY KEY ([ApiKey], [RowKey])
);

CREATE INDEX IF NOT EXISTS [IX_LixingerCompanyApiRows_ApiKey_StockCode] ON [LixingerCompanyApiRows] ([ApiKey], [StockCode]);
CREATE INDEX IF NOT EXISTS [IX_LixingerCompanyApiRows_ApiKey_DataDate] ON [LixingerCompanyApiRows] ([ApiKey], [DataDate]);
