CREATE TABLE IF NOT EXISTS [report_rc] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_report_rc] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [report_date] TEXT NULL,
    [report_title] TEXT NULL,
    [report_type] TEXT NULL,
    [classify] TEXT NULL,
    [org_name] TEXT NULL,
    [author_name] TEXT NULL,
    [quarter] TEXT NULL,
    [op_rt] REAL NULL,
    [op_pr] REAL NULL,
    [tp] REAL NULL,
    [np] REAL NULL,
    [eps] REAL NULL,
    [pe] REAL NULL,
    [rd] REAL NULL,
    [roe] REAL NULL,
    [ev_ebitda] REAL NULL,
    [rating] TEXT NULL,
    [max_price] REAL NULL,
    [min_price] REAL NULL,
    [imp_dg] TEXT NULL,
    [create_time] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_report_rc_StockCode] ON [report_rc] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_report_rc_DataDate] ON [report_rc] ([DataDate]);
