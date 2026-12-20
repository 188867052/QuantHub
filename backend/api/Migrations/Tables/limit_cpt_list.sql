CREATE TABLE IF NOT EXISTS [limit_cpt_list] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_limit_cpt_list] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [days] INTEGER NULL,
    [up_stat] TEXT NULL,
    [cons_nums] INTEGER NULL,
    [up_nums] INTEGER NULL,
    [pct_chg] REAL NULL,
    [rank] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_limit_cpt_list_StockCode] ON [limit_cpt_list] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_limit_cpt_list_DataDate] ON [limit_cpt_list] ([DataDate]);
