CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_mtasl] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_mtasl] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [last_data_date] TEXT NULL,
    [spc] REAL NULL,
    [mtaslb_fb] INTEGER NULL,
    [mtaslb_sb] INTEGER NULL,
    [mtaslb] INTEGER NULL,
    [mtaslb_mc_r] REAL NULL,
    [mtaslb_fbc] INTEGER NULL,
    [mtaslb_smc] INTEGER NULL,
    [npa_o_f_d1] INTEGER NULL,
    [npa_o_f_d5] INTEGER NULL,
    [npa_o_f_d20] INTEGER NULL,
    [npa_o_f_d60] INTEGER NULL,
    [npa_o_f_d120] INTEGER NULL,
    [fb_mc_rc_d1] REAL NULL,
    [fb_mc_rc_d5] REAL NULL,
    [fb_mc_rc_d20] REAL NULL,
    [fb_mc_rc_d60] REAL NULL,
    [fb_mc_rc_d120] REAL NULL,
    [fb_mc_rc_d240] REAL NULL,
    [npa_o_f_d240] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_mtasl_StockCode] ON [lixinger_cn_hot_mtasl] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_mtasl_DataDate] ON [lixinger_cn_hot_mtasl] ([DataDate]);
