CREATE TABLE IF NOT EXISTS [lixinger_cn_equity_change] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_equity_change] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [declarationDate] TEXT NULL,
    [changeReason] TEXT NULL,
    [capitalization] INTEGER NULL,
    [outstandingSharesA] INTEGER NULL,
    [limitedSharesA] INTEGER NULL,
    [changeReasonTypes] TEXT NULL,
    [capitalizationChangeRatio] INTEGER NULL,
    [outstandingSharesAChangeRatio] INTEGER NULL,
    [outstandingSharesHChangeRatio] INTEGER NULL,
    [limitedSharesAChangeRatio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_equity_change_StockCode] ON [lixinger_cn_equity_change] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_equity_change_DataDate] ON [lixinger_cn_equity_change] ([DataDate]);
