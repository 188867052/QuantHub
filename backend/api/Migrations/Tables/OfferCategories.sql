IF OBJECT_ID(N'[dbo].[OfferCategories]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[OfferCategories] (
        [Name] nvarchar(450) NOT NULL,
        [SortOrder] int NOT NULL DEFAULT 0,
        CONSTRAINT [PK_OfferCategories] PRIMARY KEY ([Name])
    );
END;


