CREATE TABLE IF NOT EXISTS [StockBasics] (
    [TsCode] TEXT NOT NULL CONSTRAINT [PK_StockBasics] PRIMARY KEY,
    [Symbol] TEXT NULL,
    [Name] TEXT NULL,
    [Area] TEXT NULL,
    [Industry] TEXT NULL,
    [Fullname] TEXT NULL,
    [Enname] TEXT NULL,
    [Cnspell] TEXT NULL,
    [Market] TEXT NULL,
    [Exchange] TEXT NULL,
    [CurrType] TEXT NULL,
    [ListStatus] TEXT NULL,
    [ListDate] TEXT NULL,
    [DelistDate] TEXT NULL,
    [IsHs] TEXT NULL,
    [ActName] TEXT NULL,
    [ActEntType] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_StockBasics_Name] ON [StockBasics] ([Name]);
CREATE INDEX IF NOT EXISTS [IX_StockBasics_ListStatus] ON [StockBasics] ([ListStatus]);
