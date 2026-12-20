CREATE TABLE IF NOT EXISTS [margin] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_margin] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange_id] TEXT NULL,
    [rzye] REAL NULL,
    [rzmre] REAL NULL,
    [rzche] REAL NULL,
    [rqye] REAL NULL,
    [rqmcl] REAL NULL,
    [rzrqye] REAL NULL,
    [rqyl] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_margin_StockCode] ON [margin] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_margin_DataDate] ON [margin] ([DataDate]);
