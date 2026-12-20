CREATE TABLE IF NOT EXISTS [fut_weekly_detail] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_weekly_detail] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [prd] TEXT NULL,
    [name] TEXT NULL,
    [vol] INTEGER NULL,
    [vol_yoy] REAL NULL,
    [amount] REAL NULL,
    [amout_yoy] REAL NULL,
    [cumvol] INTEGER NULL,
    [cumvol_yoy] REAL NULL,
    [cumamt] REAL NULL,
    [cumamt_yoy] REAL NULL,
    [open_interest] INTEGER NULL,
    [interest_wow] REAL NULL,
    [mc_close] REAL NULL,
    [close_wow] REAL NULL,
    [week] TEXT NULL,
    [week_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_weekly_detail_StockCode] ON [fut_weekly_detail] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_weekly_detail_DataDate] ON [fut_weekly_detail] ([DataDate]);
