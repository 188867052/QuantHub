CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_esc] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_esc] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [escm_last] INTEGER NULL,
    [esc_cap_rc_last] INTEGER NULL,
    [escm_m1] INTEGER NULL,
    [escm_m3] INTEGER NULL,
    [escm_m6] INTEGER NULL,
    [escm_y1] INTEGER NULL,
    [escm_y2] INTEGER NULL,
    [escm_y3] INTEGER NULL,
    [esc_cap_rc_m1] INTEGER NULL,
    [esc_cap_rc_m3] INTEGER NULL,
    [esc_cap_rc_m6] INTEGER NULL,
    [esc_cap_rc_y1] INTEGER NULL,
    [esc_cap_rc_y2] INTEGER NULL,
    [esc_cap_rc_y3] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_esc_StockCode] ON [lixinger_cn_hot_esc] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_esc_DataDate] ON [lixinger_cn_hot_esc] ([DataDate]);
