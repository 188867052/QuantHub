IF OBJECT_ID(N'[dbo].[opt_factor]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[opt_factor] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [contract_name] nvarchar(max) NULL,
        [contract_id] nvarchar(max) NULL,
        [symbol] nvarchar(max) NULL,
        [call_put] nvarchar(max) NULL,
        [delta] float NULL,
        [gamma] float NULL,
        [theta] float NULL,
        [vega] float NULL,
        [rho] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_opt_factor] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_factor]', N'U') AND [name] = N'IX_opt_factor_StockCode')
CREATE INDEX [IX_opt_factor_StockCode] ON [dbo].[opt_factor] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_factor]', N'U') AND [name] = N'IX_opt_factor_DataDate')
CREATE INDEX [IX_opt_factor_DataDate] ON [dbo].[opt_factor] ([DataDate]);
