IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_mtasl]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_mtasl] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [last_data_date] nvarchar(max) NULL,
        [spc] float NULL,
        [mtaslb_fb] bigint NULL,
        [mtaslb_sb] bigint NULL,
        [mtaslb] bigint NULL,
        [mtaslb_mc_r] float NULL,
        [mtaslb_fbc] bigint NULL,
        [mtaslb_smc] bigint NULL,
        [npa_o_f_d1] bigint NULL,
        [npa_o_f_d5] bigint NULL,
        [npa_o_f_d20] bigint NULL,
        [npa_o_f_d60] bigint NULL,
        [npa_o_f_d120] bigint NULL,
        [fb_mc_rc_d1] float NULL,
        [fb_mc_rc_d5] float NULL,
        [fb_mc_rc_d20] float NULL,
        [fb_mc_rc_d60] float NULL,
        [fb_mc_rc_d120] float NULL,
        [fb_mc_rc_d240] float NULL,
        [npa_o_f_d240] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_mtasl] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_mtasl]', N'U') AND [name] = N'IX_lixinger_cn_hot_mtasl_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_mtasl_StockCode] ON [dbo].[lixinger_cn_hot_mtasl] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_mtasl]', N'U') AND [name] = N'IX_lixinger_cn_hot_mtasl_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_mtasl_DataDate] ON [dbo].[lixinger_cn_hot_mtasl] ([DataDate]);
