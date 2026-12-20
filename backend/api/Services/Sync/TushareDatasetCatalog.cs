namespace QuantFold.Api.Services.Sync;

/// <summary>接口参数/字段说明。</summary>
public sealed record ApiField(string Name, string Type, string Required, string Description);

/// <summary>一个数据集对应的上游接口文档（页面展示用）。</summary>
public sealed record TushareApiDoc(
    string DatasetKey,
    string ApiName,
    int DocId,
    string Description,
    string Permission,
    string Strategy,
    string Table,
    string PrimaryKey,
    IReadOnlyList<ApiField> Inputs,
    IReadOnlyList<ApiField> Outputs,
    string Provider = "Tushare",
    string DocRef = "",
    string? CustomDocUrl = null,
    bool IsJsonTable = false)
{
    public string DocUrl => CustomDocUrl ?? $"https://tushare.pro/document/2?doc_id={DocId}";
    public string DocReference => string.IsNullOrWhiteSpace(DocRef) ? DocId.ToString() : DocRef;
    /// <summary>true 表示理杏仁公司接口（独立表、真实列 + PayloadJson 兜底），走专用读取分支。</summary>
    public bool IsJsonTable { get; } = IsJsonTable;
}

/// <summary>
/// 「基础数据」各数据集与 Tushare 接口文档的对照表，供后台「数据监控/API 文档」展示。
/// 内容随 Tushare 官方文档整理，字段说明保持精简。
/// </summary>
public static class TushareDatasetCatalog
{
    private static readonly Dictionary<string, TushareApiDoc> Docs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["stock_basic"] = new(
            "stock_basic", "stock_basic", 25,
            "获取基础信息数据，包括股票代码、名称、上市日期、退市日期等。",
            "2000 积分起，每分钟 50 次；一次可拉全市场，建议落库后使用。",
            "单次全量拉取（stock_basic），按 TsCode 幂等 upsert。",
            "StockBasics", "TsCode",
            new[] { new ApiField("ts_code", "str", "N", "TS 股票代码，可多个（逗号分隔）") },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "TS 代码"),
                new ApiField("symbol", "str", "Y", "股票代码"),
                new ApiField("name", "str", "Y", "股票名称"),
                new ApiField("area", "str", "Y", "地域"),
                new ApiField("industry", "str", "Y", "所属行业"),
                new ApiField("fullname", "str", "N", "股票全称"),
                new ApiField("enname", "str", "N", "英文全称"),
                new ApiField("cnspell", "str", "N", "拼音缩写"),
                new ApiField("market", "str", "N", "市场类型"),
                new ApiField("exchange", "str", "N", "交易所代码"),
                new ApiField("curr_type", "str", "N", "交易货币"),
                new ApiField("list_status", "str", "N", "上市状态 L 上市 D 退市 P 暂停上市"),
                new ApiField("list_date", "str", "N", "上市日期"),
                new ApiField("delist_date", "str", "N", "退市日期"),
                new ApiField("is_hs", "str", "N", "是否沪深港通标的 N 否 H 沪股通 S 深股通"),
                new ApiField("act_name", "str", "N", "实控人名称"),
                new ApiField("act_ent_type", "str", "N", "实控人企业性质")
            }),

        ["stk_premarket"] = new(
            "stk_premarket", "stk_premarket", 329,
            "每日开盘前获取当日股票的股本情况，包括总股本、流通股本、涨跌停价格等。数据自 2024-05-01。",
            "需单独开通「盘前股本」权限；单次最大 8000 条，可循环提取。",
            "逐日拉取最近 10 个自然日（trade_date），按 (TradeDate, TsCode) 幂等 upsert。",
            "StockPremarkets", "TradeDate + TsCode",
            new[]
            {
                new ApiField("ts_code", "str", "N", "股票代码"),
                new ApiField("trade_date", "str", "N", "交易日期 YYYYMMDD"),
                new ApiField("start_date", "str", "N", "开始日期"),
                new ApiField("end_date", "str", "N", "结束日期")
            },
            new[]
            {
                new ApiField("trade_date", "str", "Y", "交易日期"),
                new ApiField("ts_code", "str", "Y", "TS 股票代码"),
                new ApiField("total_share", "float", "Y", "总股本（万股）"),
                new ApiField("float_share", "float", "Y", "流通股本（万股）"),
                new ApiField("pre_close", "float", "Y", "昨日收盘价"),
                new ApiField("up_limit", "float", "Y", "今日涨停价"),
                new ApiField("down_limit", "float", "Y", "今日跌停价")
            }),

        ["trade_cal"] = new(
            "trade_cal", "trade_cal", 26,
            "获取各大交易所交易日历数据，默认提取上交所；三大交易所交易日历一致。",
            "需 2000 积分。",
            "按自然年分片（1990 年至今 + 下一年）拉取，交易所 SSE，按 (Exchange, CalDate) 幂等 upsert。",
            "TradeCals", "Exchange + CalDate",
            new[]
            {
                new ApiField("exchange", "str", "N", "交易所 SSE/SZSE/CFFEX/SHFE/CZCE/DCE/INE"),
                new ApiField("start_date", "str", "N", "开始日期"),
                new ApiField("end_date", "str", "N", "结束日期"),
                new ApiField("is_open", "str", "N", "是否交易 0 休市 1 交易")
            },
            new[]
            {
                new ApiField("exchange", "str", "Y", "交易所"),
                new ApiField("cal_date", "str", "Y", "日历日期"),
                new ApiField("is_open", "str", "Y", "是否交易 0 休市 1 交易"),
                new ApiField("pretrade_date", "str", "Y", "上一个交易日")
            }),

        ["stock_st"] = new(
            "stock_st", "stock_st", 397,
            "获取 ST 股票列表，可按交易日期获取历史上每天的 ST 列表。",
            "3000 积分起；单次最大 1000 行，数据自 20000101。",
            "逐日拉取最近 10 个自然日（trade_date），按 (TsCode, TradeDate) 幂等 upsert。",
            "StockSts", "TsCode + TradeDate",
            new[]
            {
                new ApiField("ts_code", "str", "N", "股票代码"),
                new ApiField("trade_date", "str", "N", "交易日期"),
                new ApiField("start_date", "str", "N", "开始时间"),
                new ApiField("end_date", "str", "N", "结束时间")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "股票代码"),
                new ApiField("name", "str", "Y", "股票名称"),
                new ApiField("trade_date", "str", "Y", "交易日期"),
                new ApiField("type", "str", "Y", "类型"),
                new ApiField("type_name", "str", "Y", "类型名称")
            }),

        ["st"] = new(
            "st", "st", 423,
            "ST 风险警示板股票列表，含实施/撤销节点与原因说明。",
            "6000 积分可提取；单次最大 1000 行，可按股票代码循环获取历史。",
            "先尝试全量；被截断或报错时按本地股票代码每批 100 个回补，按 (TsCode, PubDate, ImpDate, StType) 幂等 upsert。",
            "StRiskStocks", "TsCode + PubDate + ImpDate + StType",
            new[]
            {
                new ApiField("ts_code", "str", "N", "股票代码"),
                new ApiField("pub_date", "str", "N", "发布日期"),
                new ApiField("imp_date", "str", "N", "实施日期")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "股票代码"),
                new ApiField("name", "str", "Y", "股票名称"),
                new ApiField("pub_date", "str", "Y", "发布日期"),
                new ApiField("imp_date", "str", "Y", "实施日期"),
                new ApiField("st_type", "str", "Y", "ST 变更类型"),
                new ApiField("st_reason", "str", "Y", "变更原因"),
                new ApiField("st_explain", "str", "Y", "变更详细原因")
            }),

        ["stock_hsgt"] = new(
            "stock_hsgt", "stock_hsgt", 398,
            "获取沪深港通股票列表（深股通/港股通深/沪股通/港股通沪）。数据自 20250812。",
            "3000 积分起；单次最大 2000 行，可按类型循环提取，每天 9:20 更新。",
            "4 种类型 × 最近 10 个自然日逐日拉取，按 (TsCode, TradeDate, Type) 幂等 upsert。",
            "HsgtStocks", "TsCode + TradeDate + Type",
            new[]
            {
                new ApiField("ts_code", "str", "N", "股票代码"),
                new ApiField("trade_date", "str", "N", "交易日期"),
                new ApiField("type", "str", "Y", "HK_SZ 深股通 / SZ_HK 港股通(深) / HK_SH 沪股通 / SH_HK 港股通(沪)"),
                new ApiField("start_date", "str", "N", "开始时间"),
                new ApiField("end_date", "str", "N", "结束时间")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "股票代码"),
                new ApiField("trade_date", "str", "Y", "交易日期"),
                new ApiField("type", "str", "Y", "类型"),
                new ApiField("name", "str", "Y", "股票名称"),
                new ApiField("type_name", "str", "Y", "类型名称")
            }),

        ["namechange"] = new(
            "namechange", "namechange", 100,
            "历史名称变更记录（股票曾用名）。",
            "按积分权限调用，支持按公告日期区间查询。",
            "按公告年份分片（1990 年至今）拉取，按 (TsCode, StartDate, Name) 幂等 upsert。",
            "NameChanges", "TsCode + StartDate + Name",
            new[]
            {
                new ApiField("ts_code", "str", "N", "TS 代码"),
                new ApiField("start_date", "str", "N", "公告开始日期"),
                new ApiField("end_date", "str", "N", "公告结束日期")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "TS 代码"),
                new ApiField("name", "str", "Y", "证券名称"),
                new ApiField("start_date", "str", "Y", "开始日期"),
                new ApiField("end_date", "str", "Y", "结束日期"),
                new ApiField("ann_date", "str", "Y", "公告日期"),
                new ApiField("change_reason", "str", "Y", "变更原因")
            }),

        ["stock_company"] = new(
            "stock_company", "stock_company", 112,
            "获取上市公司基础信息，单次提取约 4500 条，可按交易所分批。",
            "需至少 120 积分。",
            "按交易所（SSE/SZSE/BSE）分批全量拉取，按 TsCode 幂等 upsert。",
            "StockCompanies", "TsCode",
            new[]
            {
                new ApiField("ts_code", "str", "N", "股票代码"),
                new ApiField("exchange", "str", "N", "交易所 SSE/SZSE/BSE")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "股票代码"),
                new ApiField("com_name", "str", "Y", "公司全称"),
                new ApiField("com_id", "str", "Y", "统一社会信用代码"),
                new ApiField("exchange", "str", "Y", "交易所代码"),
                new ApiField("chairman", "str", "Y", "法人代表"),
                new ApiField("manager", "str", "Y", "总经理"),
                new ApiField("secretary", "str", "Y", "董秘"),
                new ApiField("reg_capital", "float", "Y", "注册资本（万元）"),
                new ApiField("setup_date", "str", "Y", "注册日期"),
                new ApiField("province", "str", "Y", "所在省份"),
                new ApiField("city", "str", "Y", "所在城市"),
                new ApiField("introduction", "str", "N", "公司介绍"),
                new ApiField("website", "str", "Y", "公司主页"),
                new ApiField("email", "str", "Y", "电子邮件"),
                new ApiField("office", "str", "N", "办公室"),
                new ApiField("employees", "int", "Y", "员工人数"),
                new ApiField("main_business", "str", "N", "主要业务及产品"),
                new ApiField("business_scope", "str", "N", "经营范围")
            }),

        ["stk_managers"] = new(
            "stk_managers", "stk_managers", 193,
            "获取上市公司管理层信息（岗位、学历、任期、简历等）。",
            "需 2000 积分；支持单个或多个股票代码输入。",
            "遍历本地股票基础信息，每批 100 个 ts_code 拉取，按 (TsCode, AnnDate, Name, Title, BeginDate) 幂等 upsert。",
            "StockManagers", "TsCode + AnnDate + Name + Title + BeginDate",
            new[]
            {
                new ApiField("ts_code", "str", "N", "股票代码（支持多个，逗号分隔）"),
                new ApiField("ann_date", "str", "N", "公告日期"),
                new ApiField("start_date", "str", "N", "公告开始日期"),
                new ApiField("end_date", "str", "N", "公告结束日期")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "TS 股票代码"),
                new ApiField("ann_date", "str", "Y", "公告日期"),
                new ApiField("name", "str", "Y", "姓名"),
                new ApiField("gender", "str", "Y", "性别"),
                new ApiField("lev", "str", "Y", "岗位类别"),
                new ApiField("title", "str", "Y", "岗位"),
                new ApiField("edu", "str", "Y", "学历"),
                new ApiField("national", "str", "Y", "国籍"),
                new ApiField("birthday", "str", "Y", "出生年月"),
                new ApiField("begin_date", "str", "Y", "上任日期"),
                new ApiField("end_date", "str", "Y", "离任日期"),
                new ApiField("resume", "str", "N", "个人简历")
            }),

        ["stk_rewards"] = new(
            "stk_rewards", "stk_rewards", 194,
            "获取上市公司管理层薪酬和持股。",
            "需 2000 积分；ts_code 必填，支持多个代码输入。",
            "遍历本地股票基础信息，每批 100 个 ts_code 拉取，按 (TsCode, EndDate, Name, Title) 幂等 upsert。",
            "StockRewards", "TsCode + EndDate + Name + Title",
            new[]
            {
                new ApiField("ts_code", "str", "Y", "TS 股票代码（支持多个）"),
                new ApiField("end_date", "str", "N", "报告期")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "TS 股票代码"),
                new ApiField("ann_date", "str", "Y", "公告日期"),
                new ApiField("end_date", "str", "Y", "截止日期"),
                new ApiField("name", "str", "Y", "姓名"),
                new ApiField("title", "str", "Y", "职务"),
                new ApiField("reward", "float", "Y", "报酬（元）"),
                new ApiField("hold_vol", "float", "Y", "持股数（股）")
            }),

        ["bse_mapping"] = new(
            "bse_mapping", "bse_mapping", 375,
            "获取北交所股票代码变更后的新旧代码映射表（920 号段切换）。",
            "2000 积分即可调取；单次最大 1000 条，总量 300 以内。",
            "单次全量拉取，按 (OCode, NCode) 幂等 upsert。",
            "BseMappings", "OCode + NCode",
            new[]
            {
                new ApiField("o_code", "str", "N", "旧代码"),
                new ApiField("n_code", "str", "N", "新代码")
            },
            new[]
            {
                new ApiField("name", "str", "Y", "股票名称"),
                new ApiField("o_code", "str", "Y", "原代码"),
                new ApiField("n_code", "str", "Y", "新代码"),
                new ApiField("list_date", "str", "Y", "上市日期")
            }),

        ["new_share"] = new(
            "new_share", "new_share", 123,
            "获取新股上市列表数据（发行价、发行量、中签率等）。",
            "需至少 120 积分；单次最大 2000 条，总量不限制。",
            "按上网发行年份分片（1990 年至今）拉取，按 TsCode 幂等 upsert。",
            "NewShares", "TsCode",
            new[]
            {
                new ApiField("start_date", "str", "N", "上网发行开始日期"),
                new ApiField("end_date", "str", "N", "上网发行结束日期")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "TS 股票代码"),
                new ApiField("sub_code", "str", "Y", "申购代码"),
                new ApiField("name", "str", "Y", "名称"),
                new ApiField("ipo_date", "str", "Y", "上网发行日期"),
                new ApiField("issue_date", "str", "Y", "上市日期"),
                new ApiField("amount", "float", "Y", "发行总量（万股）"),
                new ApiField("market_amount", "float", "Y", "上网发行总量（万股）"),
                new ApiField("price", "float", "Y", "发行价格"),
                new ApiField("pe", "float", "Y", "市盈率"),
                new ApiField("limit_amount", "float", "Y", "个人申购上限（万股）"),
                new ApiField("funds", "float", "Y", "募集资金（亿元）"),
                new ApiField("ballot", "float", "Y", "中签率")
            }),

        ["bak_basic"] = new(
            "bak_basic", "bak_basic", 262,
            "股票历史列表：按交易日返回全市场基础快照（估值、股本、财务指标等），数据自 2016 年。",
            "正式权限需 5000 积分；单次最大 7000 条，可按日期参数循环获取历史。",
            "逐日拉取最近 10 个自然日（trade_date），按 (TradeDate, TsCode) 幂等 upsert。",
            "BakBasics", "TradeDate + TsCode",
            new[]
            {
                new ApiField("trade_date", "str", "N", "交易日期"),
                new ApiField("ts_code", "str", "N", "股票代码")
            },
            new[]
            {
                new ApiField("trade_date", "str", "Y", "交易日期"),
                new ApiField("ts_code", "str", "Y", "TS 股票代码"),
                new ApiField("name", "str", "Y", "股票名称"),
                new ApiField("industry", "str", "Y", "行业"),
                new ApiField("area", "str", "Y", "地域"),
                new ApiField("pe", "float", "Y", "市盈率（动）"),
                new ApiField("float_share", "float", "Y", "流通股本（亿）"),
                new ApiField("total_share", "float", "Y", "总股本（亿）"),
                new ApiField("total_assets", "float", "Y", "总资产（亿）"),
                new ApiField("liquid_assets", "float", "Y", "流动资产（亿）"),
                new ApiField("fixed_assets", "float", "Y", "固定资产（亿）"),
                new ApiField("reserved", "float", "Y", "公积金"),
                new ApiField("reserved_pershare", "float", "Y", "每股公积金"),
                new ApiField("eps", "float", "Y", "每股收益"),
                new ApiField("bvps", "float", "Y", "每股净资产"),
                new ApiField("pb", "float", "Y", "市净率"),
                new ApiField("list_date", "str", "Y", "上市日期"),
                new ApiField("undp", "float", "Y", "未分配利润"),
                new ApiField("per_undp", "float", "Y", "每股未分配利润"),
                new ApiField("rev_yoy", "float", "Y", "收入同比（%）"),
                new ApiField("profit_yoy", "float", "Y", "利润同比（%）"),
                new ApiField("gpr", "float", "Y", "毛利率（%）"),
                new ApiField("npr", "float", "Y", "净利润率（%）"),
                new ApiField("holder_num", "int", "Y", "股东人数")
            }),

        ["daily"] = new(
            "daily", "daily", 27,
            "A股日线行情（未复权），交易日每天 15～16 点之间入库；停牌期间不提供数据。可通过通用行情接口获取前复权/后复权数据。",
            "最低 120 积分可免费试用，每分钟 50 次；5000 积分每分钟 500 次，每次 6000 条（一次约可提取单只股票 23 年历史）。",
            "Python 任务逐交易日拉取（trade_date 取全市场，不按 ts_code 循环历史），按 (TsCode, TradeDate) 幂等 upsert；默认最近 5 个交易日，可用 Sync.DailyDays / Sync.DailyStartDate / Sync.DailyEndDate 调整。",
            "DailyQuotes", "TsCode + TradeDate",
            new[]
            {
                new ApiField("ts_code", "str", "N", "股票代码，如 000001.SZ"),
                new ApiField("trade_date", "str", "N", "交易日期 YYYYMMDD"),
                new ApiField("start_date", "str", "N", "开始日期 YYYYMMDD"),
                new ApiField("end_date", "str", "N", "结束日期 YYYYMMDD")
            },
            new[]
            {
                new ApiField("ts_code", "str", "Y", "TS 股票代码"),
                new ApiField("trade_date", "str", "Y", "交易日期"),
                new ApiField("open", "float", "Y", "开盘价"),
                new ApiField("high", "float", "Y", "最高价"),
                new ApiField("low", "float", "Y", "最低价"),
                new ApiField("close", "float", "Y", "收盘价"),
                new ApiField("pre_close", "float", "Y", "昨收价【除权价】"),
                new ApiField("change", "float", "Y", "涨跌额"),
                new ApiField("pct_chg", "float", "Y", "涨跌幅（%），基于除权后的昨收计算"),
                new ApiField("vol", "float", "Y", "成交量（手，不含盘后成交量）"),
                new ApiField("amount", "float", "Y", "成交额（千元，不含盘后成交额）"),
                new ApiField("ah_vol", "float", "N", "盘后成交量（手，2026-07-06 起有数据）"),
                new ApiField("ah_amount", "float", "N", "盘后成交额（千元，2026-07-06 起有数据）")
            }),

        ["lixinger_cn_company"] = new(
            "lixinger_cn_company", "cn/company", 0,
            "理杏仁 A 股公司基础信息：股票代码、名称、市场板块、交易所、上市日期，以及陆股通与融资融券标的标记。",
            "需在「Token 管理」配置理杏仁 Token；上游接口每页 500 行，按 pageIndex 分页。",
            "分页拉取全量（pageIndex 从 0 开始），按 StockCode 幂等 upsert。",
            "LixingerCompanies", "StockCode",
            new[]
            {
                new ApiField("stockCode", "str", "N", "股票代码，如 000001（不含交易所后缀）"),
                new ApiField("name", "str", "N", "公司简称"),
                new ApiField("exchange", "str", "N", "交易所：sh 上交所 / sz 深交所 / bj 北交所"),
                new ApiField("ipoDate", "str", "N", "上市日期（接口原值，如 1991-04-03T00:00:00+08:00）")
            },
            new[]
            {
                new ApiField("stockCode", "str", "Y", "股票代码"),
                new ApiField("name", "str", "N", "公司简称"),
                new ApiField("market", "str", "N", "市场板块：a / b"),
                new ApiField("exchange", "str", "N", "交易所：sh / sz / bj"),
                new ApiField("areaCode", "str", "N", "地区代码，如 cn"),
                new ApiField("fsTableType", "str", "N", "财务报表类型，如 bank / non_financial"),
                new ApiField("ipoDate", "str", "N", "上市日期"),
                new ApiField("mutualMarketFlag", "bool", "N", "是否陆股通标的"),
                new ApiField("marginTradingFlag", "bool", "N", "是否融资融券标的"),
                new ApiField("mutualMarkets", "str", "N", "陆股通标的类型（JSON 数组）"),
                new ApiField("syncedAtUtc", "datetime", "N", "本地最近同步时间")
            },
            "理杏仁", "cn/company", "https://www.lixinger.com/open/api/doc?api-key=cn/company"),

        // ===== 理杏仁「美股指数接口」(美国 → 指数接口) =====
        ["lixinger_us_index"] = new(
            "lixinger_us_index", "us/index", 0,
            "获取美股指数基础信息（如标普500），含指数代码、名称、市场、货币、上市日期与计算方法。",
            "需在「Token 管理」配置理杏仁 Token。",
            "全量拉取，按 StockCode 幂等 upsert；已建同步任务。",
            "LixingerUsIndexes", "StockCode",
            new[] { new ApiField("pageIndex", "int", "N", "分页页码，从 0 开始") },
            new[]
            {
                new ApiField("stockCode", "str", "Y", "指数代码，如 .INX"),
                new ApiField("name", "str", "N", "指数名称，如 标普500"),
                new ApiField("areaCode", "str", "N", "地区代码，如 us"),
                new ApiField("market", "str", "N", "市场代码，如 us"),
                new ApiField("currency", "str", "N", "计价货币，如 USD"),
                new ApiField("fsTableType", "str", "N", "财务报表类型，如 non_financial"),
                new ApiField("source", "str", "N", "数据来源标识，如 usi"),
                new ApiField("launchDate", "str", "N", "指数发布日期"),
                new ApiField("calculationMethod", "str", "N", "计算方法，如 free_float_cap")
            },
            "理杏仁", "us/index", "https://www.lixinger.com/open/api/doc?api-key=us/index"),

        ["lixinger_us_index_candlestick"] = new(
            "lixinger_us_index_candlestick", "us/index/candlestick", 0,
            "获取美股指数 K 线数据（开盘、收盘、最高、最低、成交量），按日期倒序返回。",
            "需在「Token 管理」配置理杏仁 Token；需指定指数代码与起始日期。",
            "按需拉取（依赖 stockCode/startDate/type），暂未建全量同步任务。",
            "LixingerUsIndexCandlesticks", "StockCode+Date",
            new[]
            {
                new ApiField("stockCode", "str", "Y", "指数代码，如 .INX"),
                new ApiField("startDate", "str", "Y", "起始日期，如 2025-01-01"),
                new ApiField("type", "str", "Y", "价格类型：normal 价格指数 / total_return 全收益指数"),
                new ApiField("endDate", "str", "N", "结束日期，缺省返回至最新")
            },
            new[]
            {
                new ApiField("date", "date", "Y", "交易日期"),
                new ApiField("open", "float", "N", "开盘点位"),
                new ApiField("close", "float", "N", "收盘点位"),
                new ApiField("high", "float", "N", "最高点位"),
                new ApiField("low", "float", "N", "最低点位"),
                new ApiField("volume", "float", "N", "成交量")
            },
            "理杏仁", "us/index/candlestick", "https://www.lixinger.com/open/api/doc?api-key=us/index/candlestick"),

        ["lixinger_us_index_constituents"] = new(
            "lixinger_us_index_constituents", "us/index/constituents", 0,
            "获取美股指数的样本股（成分股）列表，含成分股代码与中英文名称。",
            "需在「Token 管理」配置理杏仁 Token；需指定指数代码，可按日期取历史样本。",
            "按需拉取（依赖 stockCode/date），暂未建全量同步任务。",
            "LixingerUsIndexConstituents", "IndexCode+StockCode",
            new[]
            {
                new ApiField("stockCode", "str", "Y", "指数代码，如 .INX"),
                new ApiField("date", "str", "N", "查询日期，缺省返回最新样本"),
                new ApiField("pageIndex", "int", "N", "分页页码，从 0 开始")
            },
            new[]
            {
                new ApiField("stockCode", "str", "Y", "指数代码"),
                new ApiField("constituents", "json", "N", "成分股数组，含 stockCode / areaCode / market / stockName")
            },
            "理杏仁", "us/index/constituents", "https://www.lixinger.com/open/api/doc?api-key=us/index/constituents"),

        ["lixinger_us_index_drawdown"] = new(
            "lixinger_us_index_drawdown", "us/index/drawdown", 0,
            "获取美股指数回撤序列，反映相对历史高点的回撤幅度。",
            "需在「Token 管理」配置理杏仁 Token；需指定指数代码、起始日期与统计粒度。",
            "按需拉取（依赖 stockCode/startDate/granularity），暂未建全量同步任务。",
            "LixingerUsIndexDrawdowns", "StockCode+Date",
            new[]
            {
                new ApiField("stockCode", "str", "Y", "指数代码，如 .INX"),
                new ApiField("startDate", "str", "Y", "起始日期，如 2024-01-01"),
                new ApiField("granularity", "str", "Y", "统计粒度：m 月 / q 季 / hy 半年 / y1 / y3 / y5 / y10 / fs 财报"),
                new ApiField("endDate", "str", "N", "结束日期，缺省返回至最新")
            },
            new[]
            {
                new ApiField("date", "date", "Y", "日期"),
                new ApiField("value", "float", "N", "回撤幅度")
            },
            "理杏仁", "us/index/drawdown", "https://www.lixinger.com/open/api/doc?api-key=us/index/drawdown"),

        ["lixinger_us_index_volatility"] = new(
            "lixinger_us_index_volatility", "us/index/volatility", 0,
            "获取美股指数波动率序列（按指定天数窗口计算）。",
            "需在「Token 管理」配置理杏仁 Token；需指定指数代码、起始日期与波动率天数。",
            "按需拉取（依赖 stockCode/startDate/volatilityDays），暂未建全量同步任务。",
            "LixingerUsIndexVolatility", "StockCode+Date",
            new[]
            {
                new ApiField("stockCode", "str", "Y", "指数代码，如 .INX"),
                new ApiField("startDate", "str", "Y", "起始日期，如 2024-01-01"),
                new ApiField("volatilityDays", "int", "Y", "波动率计算天数窗口，如 20"),
                new ApiField("endDate", "str", "N", "结束日期，缺省返回至最新")
            },
            new[]
            {
                new ApiField("date", "date", "Y", "日期"),
                new ApiField("value", "float", "N", "波动率数值")
            },
            "理杏仁", "us/index/volatility", "https://www.lixinger.com/open/api/doc?api-key=us/index/volatility"),

        ["lixinger_us_index_tracking_fund"] = new(
            "lixinger_us_index_tracking_fund", "us/index/tracking-fund", 0,
            "获取跟踪指定美股指数的基金列表，含基金代码、简称、类型与资产规模。",
            "需在「Token 管理」配置理杏仁 Token；需指定指数代码。",
            "遍历本地已同步指数逐个拉取，按 (指数, 基金) 复合主键幂等 upsert；已建同步任务。",
            "LixingerUsIndexTrackingFunds", "IndexCode+StockCode",
            new[] { new ApiField("stockCode", "str", "Y", "指数代码，如 .INX") },
            new[]
            {
                new ApiField("stockCode", "str", "Y", "基金代码，如 006075"),
                new ApiField("name", "str", "N", "基金全称"),
                new ApiField("shortName", "str", "N", "基金简称"),
                new ApiField("areaCode", "str", "N", "地区代码，如 cn"),
                new ApiField("market", "str", "N", "市场代码，如 a"),
                new ApiField("exchange", "str", "N", "交易所，如 sh / jj"),
                new ApiField("exchangeType", "str", "N", "基金类型，如 exchange_traded / otc"),
                new ApiField("assetScale", "float", "N", "资产规模")
            },
            "理杏仁", "us/index/tracking-fund", "https://www.lixinger.com/open/api/doc?api-key=us/index/tracking-fund"),

        ["lixinger_us_index_fundamental"] = new(
            "lixinger_us_index_fundamental", "us/index/fundamental", 0,
            "获取美股指数基本面/行情指标数据，按指标列表返回时间序列。",
            "需在「Token 管理」配置理杏仁 Token；需指定指数代码集、指标列表与日期。",
            "按需拉取（依赖 stockCodes/metricsList/date），暂未建全量同步任务。",
            "LixingerUsIndexFundamentals", "StockCode+Date",
            new[]
            {
                new ApiField("stockCodes", "str", "Y", "指数代码数组，如 [\".INX\"]"),
                new ApiField("metricsList", "str", "Y", "指标列表（JSON 数组），具体可用指标以官方文档为准"),
                new ApiField("date", "str", "N", "查询日期，与 startDate 至少填一个"),
                new ApiField("startDate", "str", "N", "起始日期，与 date 至少填一个"),
                new ApiField("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                new ApiField("stockCode", "str", "Y", "指数代码"),
                new ApiField("date", "date", "Y", "日期"),
                new ApiField("metrics", "json", "N", "按 metricsList 返回的各指标数值")
            },
            "理杏仁", "us/index/fundamental", "https://www.lixinger.com/open/api/doc?api-key=us/index/fundamental"),

        ["lixinger_us_index_fs"] = new(
            "lixinger_us_index_fs", "us/index/fs", 0,
            "获取美股指数财务报表数据，含资产负债表（balance）、利润表（income）、现金流量表（cashflow）三个子接口。",
            "需在「Token 管理」配置理杏仁 Token；需指定指数代码、报表类型(fsTableType)与报告期。",
            "按需拉取（依赖子接口与报告期参数），暂未建全量同步任务。",
            "LixingerUsIndexFinancials", "StockCode+ReportDate",
            new[]
            {
                new ApiField("stockCode", "str", "Y", "指数代码，如 .INX"),
                new ApiField("fsTableType", "str", "Y", "报表类型：non_financial / bank / security / insurance / reit 等"),
                new ApiField("reportDate", "str", "N", "报告期，如 2024-12-31"),
                new ApiField("subApi", "str", "N", "子接口：balance 资产负债表 / income 利润表 / cashflow 现金流量表")
            },
            new[]
            {
                new ApiField("reportDate", "str", "Y", "报告期"),
                new ApiField("items", "json", "N", "报表科目及数值，随 fsTableType 与子接口变化")
            },
            "理杏仁", "us/index/fs", "https://www.lixinger.com/open/api/doc?api-key=us/index/fs"),

        ["lixinger_us_index_hot"] = new(
            "lixinger_us_index_hot", "us/index/hot", 0,
            "获取美股指数热度数据（关注度/热度排名等），具体口径以理杏仁官方文档为准。",
            "需在「Token 管理」配置理杏仁 Token；参数以官方文档为准。",
            "按需拉取，暂未建全量同步任务。",
            "LixingerUsIndexHot", "StockCode+Date",
            new[]
            {
                new ApiField("stockCode", "str", "N", "指数代码，如 .INX"),
                new ApiField("date", "str", "N", "查询日期")
            },
            new[]
            {
                new ApiField("date", "date", "N", "日期"),
                new ApiField("value", "float", "N", "热度数值")
            },
            "理杏仁", "us/index/hot", "https://www.lixinger.com/open/api/doc?api-key=us/index/hot")
    };

    /// <summary>由理杏仁公司接口配置生成的文档条目（每个接口一张独立表，走真实列读取）。</summary>
    private static readonly IReadOnlyList<TushareApiDoc> CompanyApiDocs = LixingerCompanyApiCatalog.All
        .Select(spec => new TushareApiDoc(
            spec.Key, spec.ApiName, spec.DocId, spec.Description, spec.Permission, spec.Strategy,
            LixingerCompanyTableSchema.TableName(spec), "RowKey", spec.Inputs, spec.Outputs,
            "理杏仁", spec.ApiName, LixingerCompanyApiCatalog.DocUrl(spec), IsJsonTable: true))
        .ToArray();

    /// <summary>由 Tushare 积分接口配置生成的文档条目（每个接口一张独立表，走真实列读取）。</summary>
    private static readonly IReadOnlyList<TushareApiDoc> TushareApiDocs = TushareApiCatalog.All
        .Where(spec => !spec.AlreadyExists) // 12 个基础接口已在 Docs 字典中，避免重复
        .Select(spec => new TushareApiDoc(
            spec.Key, spec.ApiName, spec.DocId, spec.Description, spec.Permission,
            spec.Category + " · " + spec.Permission,
            TushareApiTableSchema.TableName(spec), "RowKey", spec.Inputs, spec.Outputs,
            "Tushare", spec.ApiName, TushareApiCatalog.DocUrl(spec), IsJsonTable: true))
        .ToArray();

    private static readonly Dictionary<string, TushareApiDoc> JsonDocIndex =
        CompanyApiDocs.Concat(TushareApiDocs)
            .ToDictionary(d => d.DatasetKey, StringComparer.OrdinalIgnoreCase);

    public static TushareApiDoc? Get(string datasetKey)
        => Docs.TryGetValue(datasetKey ?? string.Empty, out var doc)
            ? doc
            : JsonDocIndex.TryGetValue(datasetKey ?? string.Empty, out var jsonDoc) ? jsonDoc : null;

    public static IReadOnlyCollection<TushareApiDoc> All => Docs.Values.Concat(CompanyApiDocs).Concat(TushareApiDocs).ToArray();
}
