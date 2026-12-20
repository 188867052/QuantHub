CREATE TABLE IF NOT EXISTS [margin_detail] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_margin_detail] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [rzye] REAL NULL,
    [rqye] REAL NULL,
    [rzmre] REAL NULL,
    [rqyl] REAL NULL,
    [rzche] REAL NULL,
    [rqchl] REAL NULL,
    [rqmcl] REAL NULL,
    [rzrqye] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_margin_detail_StockCode] ON [margin_detail] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_margin_detail_DataDate] ON [margin_detail] ([DataDate]);
