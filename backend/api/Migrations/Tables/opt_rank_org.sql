CREATE TABLE IF NOT EXISTS [opt_rank_org] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_opt_rank_org] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [stat_dim] TEXT NULL,
    [opt_code] TEXT NULL,
    [undl_code] TEXT NULL,
    [contract_type] TEXT NULL,
    [indicator_code] TEXT NULL,
    [rank_no] TEXT NULL,
    [member_name] TEXT NULL,
    [indicator_value] REAL NULL,
    [change_value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_opt_rank_org_StockCode] ON [opt_rank_org] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_opt_rank_org_DataDate] ON [opt_rank_org] ([DataDate]);
