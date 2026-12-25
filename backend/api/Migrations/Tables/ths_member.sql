IF OBJECT_ID(N'[dbo].[ths_member]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ths_member] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [con_code] nvarchar(max) NULL,
        [con_name] nvarchar(max) NULL,
        [weight] float NULL,
        [in_date] nvarchar(max) NULL,
        [out_date] nvarchar(max) NULL,
        [is_new] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ths_member] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ths_member]', N'U') AND [name] = N'IX_ths_member_StockCode')
CREATE INDEX [IX_ths_member_StockCode] ON [dbo].[ths_member] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ths_member]', N'U') AND [name] = N'IX_ths_member_DataDate')
CREATE INDEX [IX_ths_member_DataDate] ON [dbo].[ths_member] ([DataDate]);
