IF OBJECT_ID(N'[dbo].[NewShares]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[NewShares] (
        [TsCode] nvarchar(32) NOT NULL,
        [SubCode] nvarchar(32) NULL,
        [Name] nvarchar(64) NULL,
        [IpoDate] nvarchar(8) NULL,
        [IssueDate] nvarchar(8) NULL,
        [Amount] float NULL,
        [MarketAmount] float NULL,
        [Price] float NULL,
        [Pe] float NULL,
        [LimitAmount] float NULL,
        [Funds] float NULL,
        [Ballot] float NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_NewShares] PRIMARY KEY ([TsCode])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[NewShares]', N'U') AND [name] = N'IX_NewShares_IpoDate')
CREATE INDEX [IX_NewShares_IpoDate] ON [dbo].[NewShares] ([IpoDate]);
