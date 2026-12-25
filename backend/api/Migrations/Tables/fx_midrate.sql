IF OBJECT_ID(N'[dbo].[fx_midrate]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fx_midrate] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [mid_rate] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fx_midrate] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fx_midrate]', N'U') AND [name] = N'IX_fx_midrate_StockCode')
CREATE INDEX [IX_fx_midrate_StockCode] ON [dbo].[fx_midrate] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fx_midrate]', N'U') AND [name] = N'IX_fx_midrate_DataDate')
CREATE INDEX [IX_fx_midrate_DataDate] ON [dbo].[fx_midrate] ([DataDate]);
