CREATE TABLE IF NOT EXISTS [OfferConfigs] (
    [OfferId] TEXT NOT NULL CONSTRAINT [PK_OfferConfigs] PRIMARY KEY,
    [Price] REAL NULL,
    [OriginalPrice] REAL NULL,
    [IsActive] INTEGER NOT NULL DEFAULT 1,
    [UpdatedAtUtc] TEXT NOT NULL
);
