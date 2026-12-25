IF OBJECT_ID(N'[dbo].[opt_rank_org]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[opt_rank_org] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [stat_dim] nvarchar(max) NULL,
        [opt_code] nvarchar(max) NULL,
        [undl_code] nvarchar(max) NULL,
        [contract_type] nvarchar(max) NULL,
        [indicator_code] nvarchar(max) NULL,
        [rank_no] nvarchar(max) NULL,
        [member_name] nvarchar(max) NULL,
        [indicator_value] float NULL,
        [change_value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_opt_rank_org] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_rank_org]', N'U') AND [name] = N'IX_opt_rank_org_StockCode')
CREATE INDEX [IX_opt_rank_org_StockCode] ON [dbo].[opt_rank_org] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_rank_org]', N'U') AND [name] = N'IX_opt_rank_org_DataDate')
CREATE INDEX [IX_opt_rank_org_DataDate] ON [dbo].[opt_rank_org] ([DataDate]);
