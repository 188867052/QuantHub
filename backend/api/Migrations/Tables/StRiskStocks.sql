IF OBJECT_ID(N'[dbo].[StRiskStocks]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StRiskStocks] (
        [TsCode] nvarchar(32) NOT NULL,
        [PubDate] nvarchar(8) NOT NULL,
        [ImpDate] nvarchar(8) NOT NULL,
        [StType] nvarchar(32) NOT NULL,
        [Name] nvarchar(64) NULL,
        [StReason] nvarchar(500) NULL,
        [StExplain] nvarchar(max) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_StRiskStocks] PRIMARY KEY ([TsCode], [PubDate], [ImpDate], [StType])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StRiskStocks]', N'U') AND [name] = N'IX_StRiskStocks_PubDate')
CREATE INDEX [IX_StRiskStocks_PubDate] ON [dbo].[StRiskStocks] ([PubDate]);
