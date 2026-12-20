CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_mssc] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_mssc] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [last_data_date] TEXT NULL,
    [mssca_last] REAL NULL,
    [mssc_cap_rc_last] REAL NULL,
    [mssca_y1] REAL NULL,
    [mssca_y2] REAL NULL,
    [mssca_y3] REAL NULL,
    [mssc_cap_rc_y1] REAL NULL,
    [mssc_cap_rc_y2] REAL NULL,
    [mssc_cap_rc_y3] REAL NULL,
    [mssc_cap_rc_m6] REAL NULL,
    [mssca_m6] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_mssc_StockCode] ON [lixinger_cn_hot_mssc] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_mssc_DataDate] ON [lixinger_cn_hot_mssc] ([DataDate]);
