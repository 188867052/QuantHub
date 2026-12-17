CREATE TABLE IF NOT EXISTS [StockCompanies] (
    [TsCode] TEXT NOT NULL CONSTRAINT [PK_StockCompanies] PRIMARY KEY,
    [ComName] TEXT NULL,
    [ComId] TEXT NULL,
    [Exchange] TEXT NULL,
    [Chairman] TEXT NULL,
    [Manager] TEXT NULL,
    [Secretary] TEXT NULL,
    [RegCapital] REAL NULL,
    [SetupDate] TEXT NULL,
    [Province] TEXT NULL,
    [City] TEXT NULL,
    [Introduction] TEXT NULL,
    [Website] TEXT NULL,
    [Email] TEXT NULL,
    [Office] TEXT NULL,
    [Employees] INTEGER NULL,
    [MainBusiness] TEXT NULL,
    [BusinessScope] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_StockCompanies_Exchange] ON [StockCompanies] ([Exchange]);
