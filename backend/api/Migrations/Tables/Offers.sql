CREATE TABLE IF NOT EXISTS [Offers] (
    [Id] TEXT NOT NULL CONSTRAINT [PK_Offers] PRIMARY KEY,
    [Name] TEXT NOT NULL,
    [Kind] TEXT NOT NULL,
    [Channel] TEXT NOT NULL DEFAULT 'download',
    [Category] TEXT NOT NULL,
    [Description] TEXT NOT NULL DEFAULT '',
    [Coverage] TEXT NOT NULL DEFAULT '',
    [Price] REAL NOT NULL DEFAULT 0,
    [OriginalPrice] REAL NULL,
    [Billing] TEXT NOT NULL DEFAULT '',
    [Tag] TEXT NULL,
    [Featured] INTEGER NOT NULL DEFAULT 0,
    [Exclusive] INTEGER NOT NULL DEFAULT 0,
    [Bundle] INTEGER NOT NULL DEFAULT 0,
    [MonthlyNote] TEXT NULL,
    [HistoryNote] TEXT NULL,
    [FeaturesJson] TEXT NOT NULL DEFAULT '[]',
    [DetailJson] TEXT NOT NULL DEFAULT '[]',
    [CreditCategoriesJson] TEXT NOT NULL DEFAULT '[]',
    [IsActive] INTEGER NOT NULL DEFAULT 1,
    [SortOrder] INTEGER NOT NULL DEFAULT 0,
    [UpdatedAtUtc] TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS [IX_Offers_IsActive] ON [Offers] ([IsActive]);
CREATE INDEX IF NOT EXISTS [IX_Offers_SortOrder] ON [Offers] ([SortOrder]);
