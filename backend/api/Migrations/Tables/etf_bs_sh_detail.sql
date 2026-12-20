CREATE TABLE IF NOT EXISTS [etf_bs_sh_detail] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_etf_bs_sh_detail] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [etf_name] TEXT NULL,
    [comp_name] TEXT NULL,
    [pre_cash_component] TEXT NULL,
    [navpercu] TEXT NULL,
    [nav] REAL NULL,
    [estimated_cash_component] REAL NULL,
    [max_cash_ratio] REAL NULL,
    [creation_limit] TEXT NULL,
    [redemption_limit] TEXT NULL,
    [publish_iopv] TEXT NULL,
    [creation_redemption_unit] INTEGER NULL,
    [creation_redemption] TEXT NULL,
    [etf_class] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_etf_bs_sh_detail_StockCode] ON [etf_bs_sh_detail] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_etf_bs_sh_detail_DataDate] ON [etf_bs_sh_detail] ([DataDate]);
