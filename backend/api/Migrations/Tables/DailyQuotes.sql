CREATE TABLE IF NOT EXISTS [DailyQuotes] (
    [TsCode] TEXT NOT NULL,
    [TradeDate] TEXT NOT NULL,
    [Open] REAL NULL,
    [High] REAL NULL,
    [Low] REAL NULL,
    [Close] REAL NULL,
    [PreClose] REAL NULL,
    [Change] REAL NULL,
    [PctChg] REAL NULL,
    [Vol] REAL NULL,
    [Amount] REAL NULL,
    [AhVol] REAL NULL,
    [AhAmount] REAL NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_DailyQuotes] PRIMARY KEY ([TsCode], [TradeDate])
);

CREATE INDEX IF NOT EXISTS [IX_DailyQuotes_TradeDate] ON [DailyQuotes] ([TradeDate]);
