IF OBJECT_ID(N'[dbo].[cb_call]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cb_call] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [call_type] nvarchar(max) NULL,
        [is_call] nvarchar(max) NULL,
        [ann_date] nvarchar(max) NULL,
        [call_date] nvarchar(max) NULL,
        [call_price] float NULL,
        [call_price_tax] float NULL,
        [call_vol] float NULL,
        [call_amount] float NULL,
        [payment_date] nvarchar(max) NULL,
        [call_reg_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cb_call] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_call]', N'U') AND [name] = N'IX_cb_call_StockCode')
CREATE INDEX [IX_cb_call_StockCode] ON [dbo].[cb_call] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_call]', N'U') AND [name] = N'IX_cb_call_DataDate')
CREATE INDEX [IX_cb_call_DataDate] ON [dbo].[cb_call] ([DataDate]);
