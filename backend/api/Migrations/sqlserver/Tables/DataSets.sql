IF OBJECT_ID(N'[dbo].[DataSets]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DataSets] (
        [Slug] nvarchar(80) NOT NULL CONSTRAINT [PK_DataSets] PRIMARY KEY,
        [Name] nvarchar(120) NOT NULL,
        [Market] nvarchar(40) NOT NULL,
        [Frequency] nvarchar(40) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [FieldsJson] nvarchar(max) NOT NULL,
        [CoverageStart] date NOT NULL,
        [UpdatedOn] date NOT NULL,
        [RecordCount] bigint NOT NULL
    );
END;

MERGE [dbo].[DataSets] AS target
USING (VALUES
    (N'cn-daily', N'A股日线行情', N'A 股', N'日线', N'用于策略研究的日频 OHLCV 行情示例数据。', N'["tradeDate","symbol","open","high","low","close","volume","amount"]', CONVERT(date, '2010-01-01'), CONVERT(date, '2025-12-12'), CONVERT(bigint, 8420000)),
    (N'cn-minute', N'A股分钟行情', N'A 股', N'1 分钟', N'标准化分钟 OHLCV 字段，适合分钟级研究和回测。', N'["tradeDate","symbol","open","high","low","close","volume","amount"]', CONVERT(date, '2018-01-01'), CONVERT(date, '2025-12-12'), CONVERT(bigint, 125600000)),
    (N'cn-index', N'指数历史行情', N'指数', N'日线', N'宽基指数历史 OHLCV 与成交额指标样例。', N'["tradeDate","symbol","open","high","low","close","volume","amount"]', CONVERT(date, '2005-01-01'), CONVERT(date, '2025-12-12'), CONVERT(bigint, 680000)),
    (N'cn-tick-sample', N'A股逐笔成交样例', N'A 股', N'Tick', N'演示逐笔成交字段结构的样本，不含真实市场行情。', N'["tradeDate","symbol","time","price","volume","side"]', CONVERT(date, '2024-01-01'), CONVERT(date, '2025-12-12'), CONVERT(bigint, 3900000000))
) AS source ([Slug], [Name], [Market], [Frequency], [Description], [FieldsJson], [CoverageStart], [UpdatedOn], [RecordCount])
ON target.[Slug] = source.[Slug]
WHEN MATCHED THEN UPDATE SET
    [Name] = source.[Name],
    [Market] = source.[Market],
    [Frequency] = source.[Frequency],
    [Description] = source.[Description],
    [FieldsJson] = source.[FieldsJson],
    [CoverageStart] = source.[CoverageStart],
    [UpdatedOn] = source.[UpdatedOn],
    [RecordCount] = source.[RecordCount]
WHEN NOT MATCHED THEN
    INSERT ([Slug], [Name], [Market], [Frequency], [Description], [FieldsJson], [CoverageStart], [UpdatedOn], [RecordCount])
    VALUES (source.[Slug], source.[Name], source.[Market], source.[Frequency], source.[Description], source.[FieldsJson], source.[CoverageStart], source.[UpdatedOn], source.[RecordCount]);
