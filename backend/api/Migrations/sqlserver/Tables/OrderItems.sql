IF OBJECT_ID(N'[dbo].[OrderItems]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[OrderItems] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [OrderId] int NOT NULL,
        [OfferId] nvarchar(64) NOT NULL,
        [Name] nvarchar(160) NOT NULL,
        [Kind] nvarchar(24) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OrderItems_Orders_OrderId]
            FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_OrderItems_OrderId_OfferId' AND [object_id] = OBJECT_ID(N'[dbo].[OrderItems]'))
    CREATE INDEX [IX_OrderItems_OrderId_OfferId] ON [dbo].[OrderItems] ([OrderId], [OfferId]);
