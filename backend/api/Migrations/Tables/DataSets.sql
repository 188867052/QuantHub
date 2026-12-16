CREATE TABLE IF NOT EXISTS [DataSets] (
    [Slug] TEXT NOT NULL CONSTRAINT [PK_DataSets] PRIMARY KEY,
    [Name] TEXT NOT NULL,
    [Market] TEXT NOT NULL,
    [Frequency] TEXT NOT NULL,
    [Description] TEXT NOT NULL,
    [FieldsJson] TEXT NOT NULL,
    [CoverageStart] TEXT NOT NULL,
    [UpdatedOn] TEXT NOT NULL,
    [RecordCount] INTEGER NOT NULL
);

INSERT INTO [DataSets] (
    [Slug], [Name], [Market], [Frequency], [Description], [FieldsJson],
    [CoverageStart], [UpdatedOn], [RecordCount]
) VALUES
    ('cn-daily', 'A股日线行情', 'A 股', '日线', '用于策略研究的日频 OHLCV 行情示例数据。', '["tradeDate","symbol","open","high","low","close","volume","amount"]', '2010-01-01', '2025-12-12', 8420000),
    ('cn-minute', 'A股分钟行情', 'A 股', '1 分钟', '标准化分钟 OHLCV 字段，适合分钟级研究和回测。', '["tradeDate","symbol","open","high","low","close","volume","amount"]', '2018-01-01', '2025-12-12', 125600000),
    ('cn-index', '指数历史行情', '指数', '日线', '宽基指数历史 OHLCV 与成交额指标样例。', '["tradeDate","symbol","open","high","low","close","volume","amount"]', '2005-01-01', '2025-12-12', 680000),
    ('cn-tick-sample', 'A股逐笔成交样例', 'A 股', 'Tick', '演示逐笔成交字段结构的样本，不含真实市场行情。', '["tradeDate","symbol","time","price","volume","side"]', '2024-01-01', '2025-12-12', 3900000000)
ON CONFLICT ([Slug]) DO UPDATE SET
    [Name] = excluded.[Name],
    [Market] = excluded.[Market],
    [Frequency] = excluded.[Frequency],
    [Description] = excluded.[Description],
    [FieldsJson] = excluded.[FieldsJson],
    [CoverageStart] = excluded.[CoverageStart],
    [UpdatedOn] = excluded.[UpdatedOn],
    [RecordCount] = excluded.[RecordCount];
