IF OBJECT_ID(N'[dbo].[MarketRecords]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MarketRecords] (
        [Id] bigint IDENTITY(1,1) NOT NULL,
        [DataSetSlug] nvarchar(80) NOT NULL,
        [Symbol] nvarchar(32) NOT NULL,
        [TradeDate] date NOT NULL,
        [Open] decimal(18,4) NOT NULL,
        [High] decimal(18,4) NOT NULL,
        [Low] decimal(18,4) NOT NULL,
        [Close] decimal(18,4) NOT NULL,
        [Volume] bigint NOT NULL,
        [Amount] decimal(20,2) NOT NULL,
        CONSTRAINT [PK_MarketRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MarketRecords_DataSets_DataSetSlug]
            FOREIGN KEY ([DataSetSlug]) REFERENCES [dbo].[DataSets] ([Slug]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_MarketRecords_DataSetSlug_Symbol_TradeDate' AND [object_id] = OBJECT_ID(N'[dbo].[MarketRecords]'))
    CREATE INDEX [IX_MarketRecords_DataSetSlug_Symbol_TradeDate]
        ON [dbo].[MarketRecords] ([DataSetSlug], [Symbol], [TradeDate]);
