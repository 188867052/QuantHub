CREATE TABLE IF NOT EXISTS [cyq_perf] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cyq_perf] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [his_low] REAL NULL,
    [his_high] REAL NULL,
    [cost_5pct] REAL NULL,
    [cost_15pct] REAL NULL,
    [cost_50pct] REAL NULL,
    [cost_85pct] REAL NULL,
    [cost_95pct] REAL NULL,
    [weight_avg] REAL NULL,
    [winner_rate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cyq_perf_StockCode] ON [cyq_perf] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cyq_perf_DataDate] ON [cyq_perf] ([DataDate]);
