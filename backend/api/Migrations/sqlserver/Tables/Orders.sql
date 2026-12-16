IF OBJECT_ID(N'[dbo].[Orders]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Orders] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [UserId] int NOT NULL,
        [OrderNo] nvarchar(40) NOT NULL,
        [Status] nvarchar(24) NOT NULL,
        [ListAmount] decimal(18,2) NOT NULL,
        [CreditAmount] decimal(18,2) NOT NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Orders_Users_UserId]
            FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Orders_OrderNo' AND [object_id] = OBJECT_ID(N'[dbo].[Orders]'))
    CREATE UNIQUE INDEX [IX_Orders_OrderNo] ON [dbo].[Orders] ([OrderNo]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Orders_UserId_Id' AND [object_id] = OBJECT_ID(N'[dbo].[Orders]'))
    CREATE INDEX [IX_Orders_UserId_Id] ON [dbo].[Orders] ([UserId], [Id]);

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
