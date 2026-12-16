CREATE TABLE IF NOT EXISTS [MarketRecords] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_MarketRecords] PRIMARY KEY AUTOINCREMENT,
    [DataSetSlug] TEXT NOT NULL,
    [Symbol] TEXT NOT NULL,
    [TradeDate] TEXT NOT NULL,
    [Open] TEXT NOT NULL,
    [High] TEXT NOT NULL,
    [Low] TEXT NOT NULL,
    [Close] TEXT NOT NULL,
    [Volume] INTEGER NOT NULL,
    [Amount] TEXT NOT NULL,
    CONSTRAINT [FK_MarketRecords_DataSets_DataSetSlug]
        FOREIGN KEY ([DataSetSlug]) REFERENCES [DataSets] ([Slug]) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS [IX_MarketRecords_DataSetSlug_Symbol_TradeDate]
    ON [MarketRecords] ([DataSetSlug], [Symbol], [TradeDate]);
