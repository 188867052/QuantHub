IF OBJECT_ID(N'[dbo].[fut_holding]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_holding] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [symbol] nvarchar(max) NULL,
        [broker] nvarchar(max) NULL,
        [vol] bigint NULL,
        [vol_chg] bigint NULL,
        [long_hld] bigint NULL,
        [long_chg] bigint NULL,
        [short_hld] bigint NULL,
        [short_chg] bigint NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_holding] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_holding]', N'U') AND [name] = N'IX_fut_holding_StockCode')
CREATE INDEX [IX_fut_holding_StockCode] ON [dbo].[fut_holding] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_holding]', N'U') AND [name] = N'IX_fut_holding_DataDate')
CREATE INDEX [IX_fut_holding_DataDate] ON [dbo].[fut_holding] ([DataDate]);
