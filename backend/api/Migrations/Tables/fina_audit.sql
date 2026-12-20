CREATE TABLE IF NOT EXISTS [fina_audit] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fina_audit] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [end_date] TEXT NULL,
    [audit_result] TEXT NULL,
    [audit_fees] REAL NULL,
    [audit_agency] TEXT NULL,
    [audit_sign] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fina_audit_StockCode] ON [fina_audit] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fina_audit_DataDate] ON [fina_audit] ([DataDate]);
