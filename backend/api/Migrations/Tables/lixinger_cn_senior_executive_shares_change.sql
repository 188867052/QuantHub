CREATE TABLE IF NOT EXISTS [lixinger_cn_senior_executive_shares_change] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_senior_executive_shares_change] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [shareholderName] TEXT NULL,
    [relationBetweenES] TEXT NULL,
    [executiveName] TEXT NULL,
    [duty] TEXT NULL,
    [beforeChangeShares] INTEGER NULL,
    [changedShares] INTEGER NULL,
    [afterChangeShares] INTEGER NULL,
    [avgPrice] REAL NULL,
    [changeReason] TEXT NULL,
    [date] TEXT NULL,
    [changedSharesForCapitalizationProportion] INTEGER NULL,
    [sharesChangeAmount] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_senior_executive_shares_change_StockCode] ON [lixinger_cn_senior_executive_shares_change] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_senior_executive_shares_change_DataDate] ON [lixinger_cn_senior_executive_shares_change] ([DataDate]);
