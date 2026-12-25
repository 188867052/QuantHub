IF OBJECT_ID(N'[dbo].[ci_index_weight_d]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ci_index_weight_d] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [con_code] nvarchar(max) NULL,
        [index_type] nvarchar(max) NULL,
        [weight] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ci_index_weight_d] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ci_index_weight_d]', N'U') AND [name] = N'IX_ci_index_weight_d_StockCode')
CREATE INDEX [IX_ci_index_weight_d_StockCode] ON [dbo].[ci_index_weight_d] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ci_index_weight_d]', N'U') AND [name] = N'IX_ci_index_weight_d_DataDate')
CREATE INDEX [IX_ci_index_weight_d_DataDate] ON [dbo].[ci_index_weight_d] ([DataDate]);
