IF OBJECT_ID(N'[dbo].[cyq_perf]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cyq_perf] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [his_low] float NULL,
        [his_high] float NULL,
        [cost_5pct] float NULL,
        [cost_15pct] float NULL,
        [cost_50pct] float NULL,
        [cost_85pct] float NULL,
        [cost_95pct] float NULL,
        [weight_avg] float NULL,
        [winner_rate] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cyq_perf] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cyq_perf]', N'U') AND [name] = N'IX_cyq_perf_StockCode')
CREATE INDEX [IX_cyq_perf_StockCode] ON [dbo].[cyq_perf] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cyq_perf]', N'U') AND [name] = N'IX_cyq_perf_DataDate')
CREATE INDEX [IX_cyq_perf_DataDate] ON [dbo].[cyq_perf] ([DataDate]);
