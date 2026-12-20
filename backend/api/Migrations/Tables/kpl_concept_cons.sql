CREATE TABLE IF NOT EXISTS [kpl_concept_cons] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_kpl_concept_cons] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [con_name] TEXT NULL,
    [con_code] TEXT NULL,
    [desc] TEXT NULL,
    [hot_num] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_kpl_concept_cons_StockCode] ON [kpl_concept_cons] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_kpl_concept_cons_DataDate] ON [kpl_concept_cons] ([DataDate]);
