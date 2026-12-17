CREATE TABLE IF NOT EXISTS [StRiskStocks] (
    [TsCode] TEXT NOT NULL,
    [PubDate] TEXT NOT NULL,
    [ImpDate] TEXT NOT NULL,
    [StType] TEXT NOT NULL,
    [Name] TEXT NULL,
    [StReason] TEXT NULL,
    [StExplain] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_StRiskStocks] PRIMARY KEY ([TsCode], [PubDate], [ImpDate], [StType])
);

CREATE INDEX IF NOT EXISTS [IX_StRiskStocks_PubDate] ON [StRiskStocks] ([PubDate]);
