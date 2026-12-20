CREATE TABLE IF NOT EXISTS [etf_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_etf_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [csname] TEXT NULL,
    [extname] TEXT NULL,
    [cname] TEXT NULL,
    [index_code] TEXT NULL,
    [index_name] TEXT NULL,
    [setup_date] TEXT NULL,
    [list_date] TEXT NULL,
    [list_status] TEXT NULL,
    [exchange] TEXT NULL,
    [mgr_name] TEXT NULL,
    [custod_name] TEXT NULL,
    [mgt_fee] REAL NULL,
    [etf_type] TEXT NULL,
    [etflof] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_etf_basic_StockCode] ON [etf_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_etf_basic_DataDate] ON [etf_basic] ([DataDate]);
