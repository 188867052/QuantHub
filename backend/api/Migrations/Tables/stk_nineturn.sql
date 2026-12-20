CREATE TABLE IF NOT EXISTS [stk_nineturn] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_nineturn] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [freq] TEXT NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [close] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [up_count] REAL NULL,
    [down_count] REAL NULL,
    [nine_up_turn] TEXT NULL,
    [nine_down_turn] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_nineturn_StockCode] ON [stk_nineturn] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_nineturn_DataDate] ON [stk_nineturn] ([DataDate]);
