IF OBJECT_ID(N'[dbo].[TradeCals]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TradeCals] (
        [Exchange] nvarchar(16) NOT NULL,
        [CalDate] nvarchar(8) NOT NULL,
        [IsOpen] nvarchar(4) NULL,
        [PretradeDate] nvarchar(8) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_TradeCals] PRIMARY KEY ([Exchange], [CalDate])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[TradeCals]', N'U') AND [name] = N'IX_TradeCals_CalDate')
CREATE INDEX [IX_TradeCals_CalDate] ON [dbo].[TradeCals] ([CalDate]);
