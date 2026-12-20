CREATE TABLE IF NOT EXISTS [lixinger_cn_pledge] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_pledge] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [pledgor] TEXT NULL,
    [pledgee] TEXT NULL,
    [pledgeMatters] TEXT NULL,
    [pledgeSharesNature] TEXT NULL,
    [pledgeAmount] INTEGER NULL,
    [pledgePercentageOfTotalEquity] REAL NULL,
    [pledgeStartDate] TEXT NULL,
    [pledgeEndDate] TEXT NULL,
    [accumulatedPledgePercentageOfTotalEquity] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_pledge_StockCode] ON [lixinger_cn_pledge] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_pledge_DataDate] ON [lixinger_cn_pledge] ([DataDate]);
