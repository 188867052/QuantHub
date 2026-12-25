IF OBJECT_ID(N'[dbo].[Offers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Offers] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Kind] nvarchar(max) NOT NULL,
        [Channel] nvarchar(max) NOT NULL DEFAULT N'download',
        [Category] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL DEFAULT N'',
        [Coverage] nvarchar(max) NOT NULL DEFAULT N'',
        [Price] decimal(28, 10) NOT NULL DEFAULT 0,
        [OriginalPrice] decimal(28, 10) NULL,
        [Billing] nvarchar(max) NOT NULL DEFAULT N'',
        [Tag] nvarchar(max) NULL,
        [Featured] bit NOT NULL DEFAULT 0,
        [Exclusive] bit NOT NULL DEFAULT 0,
        [Bundle] bit NOT NULL DEFAULT 0,
        [MonthlyNote] nvarchar(max) NULL,
        [HistoryNote] nvarchar(max) NULL,
        [FeaturesJson] nvarchar(max) NOT NULL DEFAULT N'[]',
        [DetailJson] nvarchar(max) NOT NULL DEFAULT N'[]',
        [CreditCategoriesJson] nvarchar(max) NOT NULL DEFAULT N'[]',
        [IsActive] bit NOT NULL DEFAULT 1,
        [SortOrder] int NOT NULL DEFAULT 0,
        [UpdatedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_Offers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[Offers]', N'U') AND [name] = N'IX_Offers_IsActive')
CREATE INDEX [IX_Offers_IsActive] ON [dbo].[Offers] ([IsActive]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[Offers]', N'U') AND [name] = N'IX_Offers_SortOrder')
CREATE INDEX [IX_Offers_SortOrder] ON [dbo].[Offers] ([SortOrder]);
