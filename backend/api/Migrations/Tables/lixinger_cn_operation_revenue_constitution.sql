IF OBJECT_ID(N'[dbo].[lixinger_cn_operation_revenue_constitution]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_operation_revenue_constitution] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [declarationDate] nvarchar(max) NULL,
        [dataList] nvarchar(max) NULL,
        [d_oi] bigint NULL,
        [o_oi] bigint NULL,
        [o_oc] bigint NULL,
        [o_gp_m] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_operation_revenue_constitution] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_operation_revenue_constitution]', N'U') AND [name] = N'IX_lixinger_cn_operation_revenue_constitution_StockCode')
CREATE INDEX [IX_lixinger_cn_operation_revenue_constitution_StockCode] ON [dbo].[lixinger_cn_operation_revenue_constitution] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_operation_revenue_constitution]', N'U') AND [name] = N'IX_lixinger_cn_operation_revenue_constitution_DataDate')
CREATE INDEX [IX_lixinger_cn_operation_revenue_constitution_DataDate] ON [dbo].[lixinger_cn_operation_revenue_constitution] ([DataDate]);
