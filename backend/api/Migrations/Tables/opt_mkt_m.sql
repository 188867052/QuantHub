IF OBJECT_ID(N'[dbo].[opt_mkt_m]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[opt_mkt_m] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [underlying_name] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [contract_num] nvarchar(max) NULL,
        [total_amount] float NULL,
        [total_vol] float NULL,
        [call_vol] float NULL,
        [put_vol] float NULL,
        [put_call_vol_ratio] float NULL,
        [oi_total] float NULL,
        [oi_call] float NULL,
        [oi_put] float NULL,
        [put_call_oi_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_opt_mkt_m] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_mkt_m]', N'U') AND [name] = N'IX_opt_mkt_m_StockCode')
CREATE INDEX [IX_opt_mkt_m_StockCode] ON [dbo].[opt_mkt_m] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_mkt_m]', N'U') AND [name] = N'IX_opt_mkt_m_DataDate')
CREATE INDEX [IX_opt_mkt_m_DataDate] ON [dbo].[opt_mkt_m] ([DataDate]);
