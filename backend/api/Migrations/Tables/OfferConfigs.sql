IF OBJECT_ID(N'[dbo].[OfferConfigs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[OfferConfigs] (
        [OfferId] nvarchar(450) NOT NULL,
        [Price] decimal(28, 10) NULL,
        [OriginalPrice] decimal(28, 10) NULL,
        [IsActive] bit NOT NULL DEFAULT 1,
        [UpdatedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_OfferConfigs] PRIMARY KEY ([OfferId])
    );
END;


