IF OBJECT_ID(N'[dbo].[dc_member]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[dc_member] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [con_code] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_dc_member] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[dc_member]', N'U') AND [name] = N'IX_dc_member_StockCode')
CREATE INDEX [IX_dc_member_StockCode] ON [dbo].[dc_member] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[dc_member]', N'U') AND [name] = N'IX_dc_member_DataDate')
CREATE INDEX [IX_dc_member_DataDate] ON [dbo].[dc_member] ([DataDate]);
