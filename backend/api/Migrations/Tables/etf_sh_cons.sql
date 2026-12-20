CREATE TABLE IF NOT EXISTS [etf_sh_cons] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_etf_sh_cons] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [con_code] TEXT NULL,
    [con_name] TEXT NULL,
    [qty] INTEGER NULL,
    [sub_flag] TEXT NULL,
    [cpr] REAL NULL,
    [rdr] REAL NULL,
    [sca] REAL NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_etf_sh_cons_StockCode] ON [etf_sh_cons] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_etf_sh_cons_DataDate] ON [etf_sh_cons] ([DataDate]);
