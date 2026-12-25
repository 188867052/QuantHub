IF OBJECT_ID(N'[dbo].[cn_ppi]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cn_ppi] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [ppi_yoy] float NULL,
        [ppi_mp_yoy] float NULL,
        [ppi_mp_qm_yoy] float NULL,
        [ppi_mp_rm_yoy] float NULL,
        [ppi_mp_p_yoy] float NULL,
        [ppi_cg_yoy] float NULL,
        [ppi_cg_f_yoy] float NULL,
        [ppi_cg_c_yoy] float NULL,
        [ppi_cg_adu_yoy] float NULL,
        [ppi_cg_dcg_yoy] float NULL,
        [ppi_mom] float NULL,
        [ppi_mp_mom] float NULL,
        [ppi_mp_qm_mom] float NULL,
        [ppi_mp_rm_mom] float NULL,
        [ppi_mp_p_mom] float NULL,
        [ppi_cg_mom] float NULL,
        [ppi_cg_f_mom] float NULL,
        [ppi_cg_c_mom] float NULL,
        [ppi_cg_adu_mom] float NULL,
        [ppi_cg_dcg_mom] float NULL,
        [ppi_accu] float NULL,
        [ppi_mp_accu] float NULL,
        [ppi_mp_qm_accu] float NULL,
        [ppi_mp_rm_accu] float NULL,
        [ppi_mp_p_accu] float NULL,
        [ppi_cg_accu] float NULL,
        [ppi_cg_f_accu] float NULL,
        [ppi_cg_c_accu] float NULL,
        [ppi_cg_adu_accu] float NULL,
        [ppi_cg_dcg_accu] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cn_ppi] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_ppi]', N'U') AND [name] = N'IX_cn_ppi_StockCode')
CREATE INDEX [IX_cn_ppi_StockCode] ON [dbo].[cn_ppi] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_ppi]', N'U') AND [name] = N'IX_cn_ppi_DataDate')
CREATE INDEX [IX_cn_ppi_DataDate] ON [dbo].[cn_ppi] ([DataDate]);
