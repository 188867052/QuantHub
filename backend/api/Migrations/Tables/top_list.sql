CREATE TABLE IF NOT EXISTS [top_list] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_top_list] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [close] REAL NULL,
    [pct_change] REAL NULL,
    [turnover_rate] REAL NULL,
    [amount] REAL NULL,
    [l_sell] REAL NULL,
    [l_buy] REAL NULL,
    [l_amount] REAL NULL,
    [net_amount] REAL NULL,
    [net_rate] REAL NULL,
    [amount_rate] REAL NULL,
    [float_values] REAL NULL,
    [reason] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_top_list_StockCode] ON [top_list] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_top_list_DataDate] ON [top_list] ([DataDate]);
