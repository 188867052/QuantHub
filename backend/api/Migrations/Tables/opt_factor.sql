CREATE TABLE IF NOT EXISTS [opt_factor] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_opt_factor] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [contract_name] TEXT NULL,
    [contract_id] TEXT NULL,
    [symbol] TEXT NULL,
    [call_put] TEXT NULL,
    [delta] REAL NULL,
    [gamma] REAL NULL,
    [theta] REAL NULL,
    [vega] REAL NULL,
    [rho] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_opt_factor_StockCode] ON [opt_factor] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_opt_factor_DataDate] ON [opt_factor] ([DataDate]);
