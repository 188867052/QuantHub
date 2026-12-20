CREATE TABLE IF NOT EXISTS [pledge_stat] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_pledge_stat] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [end_date] TEXT NULL,
    [pledge_count] INTEGER NULL,
    [unrest_pledge] REAL NULL,
    [rest_pledge] REAL NULL,
    [total_share] REAL NULL,
    [pledge_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_pledge_stat_StockCode] ON [pledge_stat] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_pledge_stat_DataDate] ON [pledge_stat] ([DataDate]);
