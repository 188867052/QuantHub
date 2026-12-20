CREATE TABLE IF NOT EXISTS [etf_index] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_etf_index] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [indx_name] TEXT NULL,
    [indx_csname] TEXT NULL,
    [pub_party_name] TEXT NULL,
    [pub_date] TEXT NULL,
    [base_date] TEXT NULL,
    [bp] REAL NULL,
    [adj_circle] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_etf_index_StockCode] ON [etf_index] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_etf_index_DataDate] ON [etf_index] ([DataDate]);
