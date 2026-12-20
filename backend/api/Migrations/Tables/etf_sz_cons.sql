CREATE TABLE IF NOT EXISTS [etf_sz_cons] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_etf_sz_cons] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [con_code] TEXT NULL,
    [con_name] TEXT NULL,
    [qty] INTEGER NULL,
    [sub_flag] TEXT NULL,
    [cpr] REAL NULL,
    [rdr] REAL NULL,
    [sub_cc] REAL NULL,
    [red_cc] REAL NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_etf_sz_cons_StockCode] ON [etf_sz_cons] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_etf_sz_cons_DataDate] ON [etf_sz_cons] ([DataDate]);
