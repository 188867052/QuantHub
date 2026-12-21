CREATE TABLE IF NOT EXISTS [StockManagers] (
    [TsCode] TEXT NOT NULL,
    [AnnDate] TEXT NOT NULL,
    [Name] TEXT NOT NULL,
    [Title] TEXT NOT NULL,
    [BeginDate] TEXT NOT NULL,
    [Gender] TEXT NULL,
    [Lev] TEXT NULL,
    [Edu] TEXT NULL,
    [National] TEXT NULL,
    [Birthday] TEXT NULL,
    [EndDate] TEXT NULL,
    [Resume] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_StockManagers] PRIMARY KEY ([TsCode], [AnnDate], [Name], [Title], [BeginDate])
);

CREATE INDEX IF NOT EXISTS [IX_StockManagers_Name] ON [StockManagers] ([Name]);
CREATE INDEX IF NOT EXISTS [IX_StockManagers_AnnDate] ON [StockManagers] ([AnnDate]);
CREATE INDEX IF NOT EXISTS [IX_StockManagers_Lev] ON [StockManagers] ([Lev]);
CREATE INDEX IF NOT EXISTS [IX_StockManagers_Gender] ON [StockManagers] ([Gender]);
