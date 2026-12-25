IF OBJECT_ID(N'[dbo].[mkt_idx_bmk]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[mkt_idx_bmk] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [symbol] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [fullname] nvarchar(max) NULL,
        [bmk_level] nvarchar(max) NULL,
        [bmk_type] nvarchar(max) NULL,
        [bmk_src] nvarchar(max) NULL,
        [idx_type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_mkt_idx_bmk] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[mkt_idx_bmk]', N'U') AND [name] = N'IX_mkt_idx_bmk_StockCode')
CREATE INDEX [IX_mkt_idx_bmk_StockCode] ON [dbo].[mkt_idx_bmk] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[mkt_idx_bmk]', N'U') AND [name] = N'IX_mkt_idx_bmk_DataDate')
CREATE INDEX [IX_mkt_idx_bmk_DataDate] ON [dbo].[mkt_idx_bmk] ([DataDate]);
