IF OBJECT_ID(N'[dbo].[DailyQuotes]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DailyQuotes] (
        [TsCode] nvarchar(32) NOT NULL,
        [TradeDate] nvarchar(8) NOT NULL,
        [Open] float NULL,
        [High] float NULL,
        [Low] float NULL,
        [Close] float NULL,
        [PreClose] float NULL,
        [Change] float NULL,
        [PctChg] float NULL,
        [Vol] float NULL,
        [Amount] float NULL,
        [AhVol] float NULL,
        [AhAmount] float NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_DailyQuotes] PRIMARY KEY ([TsCode], [TradeDate])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[DailyQuotes]', N'U') AND [name] = N'IX_DailyQuotes_TradeDate')
CREATE INDEX [IX_DailyQuotes_TradeDate] ON [dbo].[DailyQuotes] ([TradeDate]);
