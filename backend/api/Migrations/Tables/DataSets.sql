IF OBJECT_ID(N'[dbo].[DataSets]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DataSets] (
        [Slug] nvarchar(80) NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [Market] nvarchar(40) NOT NULL,
        [Frequency] nvarchar(40) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [FieldsJson] nvarchar(max) NOT NULL,
        [CoverageStart] date NOT NULL,
        [UpdatedOn] date NOT NULL,
        [RecordCount] bigint NOT NULL,
        CONSTRAINT [PK_DataSets] PRIMARY KEY ([Slug])
    );
END;

MERGE INTO [dbo].[DataSets] AS T
USING (VALUES
    (N'cn-daily', N'A股日线行情', N'A 股', N'日线', N'用于策略研究的日频 OHLCV 行情示例数据。', N'["tradeDate","symbol","open","high","low","close","volume","amount"]', N'2010-01-01', N'2025-12-12', 8420000),
    (N'cn-minute', N'A股分钟行情', N'A 股', N'1 分钟', N'标准化分钟 OHLCV 字段，适合分钟级研究和回测。', N'["tradeDate","symbol","open","high","low","close","volume","amount"]', N'2018-01-01', N'2025-12-12', 125600000),
    (N'cn-index', N'指数历史行情', N'指数', N'日线', N'宽基指数历史 OHLCV 与成交额指标样例。', N'["tradeDate","symbol","open","high","low","close","volume","amount"]', N'2005-01-01', N'2025-12-12', 680000),
    (N'cn-tick-sample', N'A股逐笔成交样例', N'A 股', N'Tick', N'演示逐笔成交字段结构的样本，不含真实市场行情。', N'["tradeDate","symbol","time","price","volume","side"]', N'2024-01-01', N'2025-12-12', 3900000000)
) AS S ([Slug], [Name], [Market], [Frequency], [Description], [FieldsJson], [CoverageStart], [UpdatedOn], [RecordCount])
ON T.[Slug] = S.[Slug]
WHEN MATCHED THEN UPDATE SET
    T.[Name] = S.[Name],
    T.[Market] = S.[Market],
    T.[Frequency] = S.[Frequency],
    T.[Description] = S.[Description],
    T.[FieldsJson] = S.[FieldsJson],
    T.[CoverageStart] = S.[CoverageStart],
    T.[UpdatedOn] = S.[UpdatedOn],
    T.[RecordCount] = S.[RecordCount]
WHEN NOT MATCHED THEN INSERT ([Slug], [Name], [Market], [Frequency], [Description], [FieldsJson], [CoverageStart], [UpdatedOn], [RecordCount]) VALUES (S.[Slug], S.[Name], S.[Market], S.[Frequency], S.[Description], S.[FieldsJson], S.[CoverageStart], S.[UpdatedOn], S.[RecordCount]);

