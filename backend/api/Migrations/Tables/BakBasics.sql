IF OBJECT_ID(N'[dbo].[BakBasics]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BakBasics] (
        [TradeDate] nvarchar(8) NOT NULL,
        [TsCode] nvarchar(32) NOT NULL,
        [Name] nvarchar(64) NULL,
        [Industry] nvarchar(64) NULL,
        [Area] nvarchar(64) NULL,
        [Pe] float NULL,
        [FloatShare] float NULL,
        [TotalShare] float NULL,
        [TotalAssets] float NULL,
        [LiquidAssets] float NULL,
        [FixedAssets] float NULL,
        [Reserved] float NULL,
        [ReservedPershare] float NULL,
        [Eps] float NULL,
        [Bvps] float NULL,
        [Pb] float NULL,
        [ListDate] nvarchar(8) NULL,
        [Undp] float NULL,
        [PerUndp] float NULL,
        [RevYoy] float NULL,
        [ProfitYoy] float NULL,
        [Gpr] float NULL,
        [Npr] float NULL,
        [HolderNum] int NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_BakBasics] PRIMARY KEY ([TradeDate], [TsCode])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[BakBasics]', N'U') AND [name] = N'IX_BakBasics_TsCode')
CREATE INDEX [IX_BakBasics_TsCode] ON [dbo].[BakBasics] ([TsCode]);
