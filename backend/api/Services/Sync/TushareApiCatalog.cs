namespace QuantHub.Api.Services.Sync;

/// <summary>
/// Tushare 积分接口统一配置：由 https://tushare.pro/document/2 全量抓取生成（221 个积分可获取接口）。
/// 单一数据源供：独立表、通用同步 Job、独立 Controller、API 文档、数据目录共用。
/// 每个接口数据落到自己的独立表（表名即 Key），字段为文档声明的真实列 + PayloadJson 兜底。
/// </summary>
public sealed record TushareApiSpec(
    string Key,            // 数据集/文档 key，即 api_name
    string ApiName,        // 上游 api_name
    int DocId,             // 官方文档 id
    string DisplayName,    // 中文名
    string Category,       // 文档分类
    string Description,    // 接口说明
    string Permission,     // 积分/权限说明
    IReadOnlyList<ApiField> Inputs,
    IReadOnlyList<ApiField> Outputs,
    string RowKeyFields,   // 组成 RowKey 的响应字段（逗号分隔）
    string? DateField,     // 数据日期字段（写入 DataDate）
    bool AlreadyExists = false // 已有独立表/Job，只补 Controller
);

public static class TushareApiCatalog
{
    private static ApiField F(string name, string type, string required, string desc)
        => new(name, type, required, desc);

    /// <summary>221 个积分可获取接口（已排除独立权限接口）。</summary>
    public static readonly IReadOnlyList<TushareApiSpec> All = new[]
    {
        new TushareApiSpec(
            "stock_basic", "stock_basic", 25, "股票列表", "股票数据",
            "获取股票列表数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS股票代码(格式说明)"), F("name", "str", "N", "名称"), F("market", "str", "N", "市场类别 （主板/创业板/科创板/CDR/北交所）"), F("list_status", "str", "N", "上市状态 L上市 D退市 P暂停上市 G 未交易 UN未上市，默认是L"), F("exchange", "str", "N", "交易所 SSE上交所 SZSE深交所 BSE北交所"), F("is_hs", "str", "N", "是否沪深港通标的，N否 H沪股通 S深股通") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("symbol", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("area", "str", "Y", "地域"), F("industry", "str", "Y", "所属行业"), F("fullname", "str", "N", "股票全称"), F("enname", "str", "N", "英文全称"), F("cnspell", "str", "Y", "拼音缩写"), F("market", "str", "Y", "市场类型（主板/创业板/科创板/CDR）"), F("exchange", "str", "N", "交易所代码"), F("curr_type", "str", "N", "交易货币"), F("list_status", "str", "N", "上市状态 L上市 D退市 G过会未交易 P暂停上市 UN未上市"), F("list_date", "str", "Y", "上市日期"), F("delist_date", "str", "N", "退市日期"), F("is_hs", "str", "N", "是否沪深港通标的，N否 H沪股通 S深股通"), F("act_name", "str", "Y", "实控人名称"), F("act_ent_type", "str", "Y", "实控人企业性质") },
            "ts_code,exchange", null,
            AlreadyExists: true),

        new TushareApiSpec(
            "trade_cal", "trade_cal", 26, "交易日历", "股票数据",
            "获取交易日历数据。", "2000积分",
            new[] { F("exchange", "str", "N", "交易所 SSE上交所,SZSE深交所,CFFEX 中金所,SHFE 上期所,CZCE 郑商所,DCE 大商所,INE 上能源"), F("start_date", "str", "N", "开始日期 （格式：YYYYMMDD 下同）"), F("end_date", "str", "N", "结束日期"), F("is_open", "str", "N", "是否交易 '0'休市 '1'交易") },
            new[] { F("exchange", "str", "Y", "交易所 SSE上交所 SZSE深交所"), F("cal_date", "str", "Y", "日历日期"), F("is_open", "str", "Y", "是否交易 0休市 1交易"), F("pretrade_date", "str", "Y", "上一个交易日") },
            "exchange,cal_date", "cal_date",
            AlreadyExists: true),

        new TushareApiSpec(
            "stock_st", "stock_st", 397, "ST股票列表", "股票数据",
            "获取ST股票列表数据。", "3000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD下同）"), F("start_date", "str", "N", "开始时间"), F("end_date", "str", "N", "结束时间") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("trade_date", "str", "Y", "交易日期"), F("type", "str", "Y", "类型"), F("type_name", "str", "Y", "类型名称") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: true),

        new TushareApiSpec(
            "st", "st", 423, "ST风险警示板股票", "股票数据",
            "获取ST风险警示板股票数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("pub_date", "str", "N", "发布日期"), F("imp_date", "str", "N", "实施日期") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("pub_date", "str", "Y", "发布日期"), F("imp_date", "str", "Y", "实施日期"), F("st_type", "str", "Y", "类型"), F("st_reason", "str", "Y", "st变更原因"), F("st_explain", "str", "Y", "st变更详细原因") },
            "ts_code", null,
            AlreadyExists: true),

        new TushareApiSpec(
            "stock_hsgt", "stock_hsgt", 398, "沪深港通股票列表", "股票数据",
            "获取沪深港通股票列表数据。", "3000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD）"), F("type", "str", "Y", "类型（参考下表）"), F("start_date", "str", "N", "开始时间"), F("end_date", "str", "N", "结束时间") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("type", "str", "Y", "类型"), F("name", "str", "Y", "股票名称"), F("type_name", "str", "Y", "类型名称") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: true),

        new TushareApiSpec(
            "stock_company", "stock_company", 112, "上市公司基本信息", "股票数据",
            "获取上市公司基本信息数据。", "120积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("exchange", "str", "N", "交易所代码 ，SSE上交所 SZSE深交所 BSE北交所") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("com_name", "str", "Y", "公司全称"), F("com_id", "str", "Y", "统一社会信用代码"), F("exchange", "str", "Y", "交易所代码"), F("chairman", "str", "Y", "法人代表"), F("manager", "str", "Y", "总经理"), F("secretary", "str", "Y", "董秘"), F("reg_capital", "float", "Y", "注册资本(万元)"), F("setup_date", "str", "Y", "注册日期"), F("province", "str", "Y", "所在省份"), F("city", "str", "Y", "所在城市"), F("introduction", "str", "N", "公司介绍"), F("website", "str", "Y", "公司主页"), F("email", "str", "Y", "电子邮件"), F("office", "str", "N", "办公室"), F("employees", "int", "Y", "员工人数"), F("main_business", "str", "N", "主要业务及产品"), F("business_scope", "str", "N", "经营范围") },
            "ts_code,exchange", null,
            AlreadyExists: true),

        new TushareApiSpec(
            "stk_managers", "stk_managers", 193, "上市公司管理层", "股票数据",
            "获取上市公司管理层数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "股票代码，支持单个或多个股票输入"), F("ann_date", "str", "N", "公告日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("ann_date", "str", "Y", "公告日期"), F("name", "str", "Y", "姓名"), F("gender", "str", "Y", "性别"), F("lev", "str", "Y", "岗位类别"), F("title", "str", "Y", "岗位"), F("edu", "str", "Y", "学历"), F("national", "str", "Y", "国籍"), F("birthday", "str", "Y", "出生年月"), F("begin_date", "str", "Y", "上任日期"), F("end_date", "str", "Y", "离任日期"), F("resume", "str", "N", "个人简历") },
            "ts_code,end_date", "end_date",
            AlreadyExists: true),

        new TushareApiSpec(
            "stk_rewards", "stk_rewards", 194, "管理层薪酬和持股", "股票数据",
            "获取管理层薪酬和持股数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "TS股票代码，支持单个或多个代码输入"), F("end_date", "str", "N", "报告期") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("ann_date", "str", "Y", "公告日期"), F("end_date", "str", "Y", "截止日期"), F("name", "str", "Y", "姓名"), F("title", "str", "Y", "职务"), F("reward", "float", "Y", "报酬（元）"), F("hold_vol", "float", "Y", "持股数（股）") },
            "ts_code,end_date", "end_date",
            AlreadyExists: true),

        new TushareApiSpec(
            "bse_mapping", "bse_mapping", 375, "北交所新旧代码对照", "股票数据",
            "获取北交所新旧代码对照数据。", "2000积分",
            new[] { F("o_code", "str", "N", "旧代码"), F("n_code", "str", "N", "新代码") },
            new[] { F("name", "str", "Y", "股票名称"), F("o_code", "str", "Y", "原代码"), F("n_code", "str", "Y", "新代码"), F("list_date", "str", "Y", "上市日期") },
            "name,o_code", null,
            AlreadyExists: true),

        new TushareApiSpec(
            "new_share", "new_share", 123, "IPO新股上市", "股票数据",
            "获取IPO新股上市数据。", "120积分",
            new[] { F("start_date", "str", "N", "上网发行开始日期"), F("end_date", "str", "N", "上网发行结束日期") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("sub_code", "str", "Y", "申购代码"), F("name", "str", "Y", "名称"), F("ipo_date", "str", "Y", "上网发行日期"), F("issue_date", "str", "Y", "上市日期"), F("amount", "float", "Y", "发行总量（万股）"), F("market_amount", "float", "Y", "上网发行总量（万股）"), F("price", "float", "Y", "发行价格"), F("pe", "float", "Y", "市盈率"), F("limit_amount", "float", "Y", "个人申购上限（万股）"), F("funds", "float", "Y", "募集资金（亿元）"), F("ballot", "float", "Y", "中签率") },
            "ts_code", null,
            AlreadyExists: true),

        new TushareApiSpec(
            "bak_basic", "bak_basic", 262, "股票历史列表", "股票数据",
            "获取股票历史列表数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期"), F("ts_code", "str", "N", "股票代码") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "TS股票代码"), F("name", "str", "Y", "股票名称"), F("industry", "str", "Y", "行业"), F("area", "str", "Y", "地域"), F("pe", "float", "Y", "市盈率（动）"), F("float_share", "float", "Y", "流通股本（亿）"), F("total_share", "float", "Y", "总股本（亿）"), F("total_assets", "float", "Y", "总资产（亿）"), F("liquid_assets", "float", "Y", "流动资产（亿）"), F("fixed_assets", "float", "Y", "固定资产（亿）"), F("reserved", "float", "Y", "公积金"), F("reserved_pershare", "float", "Y", "每股公积金"), F("eps", "float", "Y", "每股收益"), F("bvps", "float", "Y", "每股净资产"), F("pb", "float", "Y", "市净率"), F("list_date", "str", "Y", "上市日期"), F("undp", "float", "Y", "未分配利润"), F("per_undp", "float", "Y", "每股未分配利润"), F("rev_yoy", "float", "Y", "收入同比（%）"), F("profit_yoy", "float", "Y", "利润同比（%）"), F("gpr", "float", "Y", "毛利率（%）"), F("npr", "float", "Y", "净利润率（%）"), F("holder_num", "int", "Y", "股东人数") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: true),

        new TushareApiSpec(
            "daily", "daily", 27, "历史日线", "行情数据",
            "获取历史日线数据。", "最低120积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期(YYYYMMDD)"), F("end_date", "str", "N", "结束日期(YYYYMMDD)") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("open", "float", "Y", "开盘价"), F("high", "float", "Y", "最高价"), F("low", "float", "Y", "最低价"), F("close", "float", "Y", "收盘价"), F("pre_close", "float", "Y", "昨收价【除权价】"), F("change", "float", "Y", "涨跌额"), F("pct_chg", "float", "Y", "涨跌幅（%） 【基于除权后的昨收计算的涨跌幅：（今收-除权昨收）/除权昨收 】"), F("vol", "float", "Y", "成交量 （手，不包含盘后的成交量）"), F("amount", "float", "Y", "成交额 （千元，不包含盘后成交额）"), F("ah_vol", "float", "N", "盘后成交量 （手）"), F("ah_amount", "float", "N", "盘后成交额 （千元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: true),

        new TushareApiSpec(
            "weekly", "weekly", 144, "周线行情", "行情数据",
            "获取周线行情数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码 （ts_code,trade_date两个参数任选一）"), F("trade_date", "str", "N", "交易日期 （每周最后一个交易日期，YYYYMMDD格式）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("close", "float", "Y", "周收盘价"), F("open", "float", "Y", "周开盘价"), F("high", "float", "Y", "周最高价"), F("low", "float", "Y", "周最低价"), F("pre_close", "float", "Y", "上一周收盘价"), F("change", "float", "Y", "周涨跌额"), F("pct_chg", "float", "Y", "周涨跌 （未复权，未100，如果是复权请用 通用行情接口，如需%单位请100 ）"), F("vol", "float", "Y", "周成交量"), F("amount", "float", "Y", "周成交额") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "monthly", "monthly", 145, "月线行情", "行情数据",
            "获取月线行情数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码 （ts_code,trade_date两个参数任选一）"), F("trade_date", "str", "N", "交易日期 （每月最后一个交易日日期，YYYYMMDD格式）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("close", "float", "Y", "月收盘价"), F("open", "float", "Y", "月开盘价"), F("high", "float", "Y", "月最高价"), F("low", "float", "Y", "月最低价"), F("pre_close", "float", "Y", "上月收盘价"), F("change", "float", "Y", "月涨跌额"), F("pct_chg", "float", "Y", "月涨跌幅 （未复权，如果是复权请用 通用行情接口 ）"), F("vol", "float", "Y", "月成交量"), F("amount", "float", "Y", "月成交额") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_weekly_monthly", "stk_weekly_monthly", 336, "周/月线行情(每日更新)", "行情数据",
            "获取周/月线行情(每日更新)数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("trade_date", "str", "N", "交易日期(格式：YYYYMMDD，每周或每月最后一天的日期）"), F("start_date", "str", "N", "开始交易日期"), F("end_date", "str", "N", "结束交易日期"), F("freq", "str", "Y", "频率week周，month月") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("end_date", "str", "Y", "计算截至日期"), F("freq", "str", "Y", "频率(周week,月month)"), F("open", "float", "Y", "(周/月)开盘价"), F("high", "float", "Y", "(周/月)最高价"), F("low", "float", "Y", "(周/月)最低价"), F("close", "float", "Y", "(周/月)收盘价"), F("pre_close", "float", "Y", "上一(周/月)收盘价"), F("vol", "float", "Y", "(周/月)成交量"), F("amount", "float", "Y", "(周/月)成交额"), F("change", "float", "Y", "(周/月)涨跌额"), F("pct_chg", "float", "Y", "(周/月)涨跌幅(未复权,如果是复权请用 通用行情接口)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_week_month_adj", "stk_week_month_adj", 365, "周/月线复权行情(每日更新)", "行情数据",
            "获取周/月线复权行情(每日更新)数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD，每周或每月最后一天的日期）"), F("start_date", "str", "N", "开始交易日期"), F("end_date", "str", "N", "结束交易日期"), F("freq", "str", "Y", "频率week周，month月") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期（每周五或者月末日期）"), F("end_date", "str", "Y", "计算截至日期"), F("freq", "str", "Y", "频率(周week,月month)"), F("open", "float", "Y", "(周/月)开盘价"), F("high", "float", "Y", "(周/月)最高价"), F("low", "float", "Y", "(周/月)最低价"), F("close", "float", "Y", "(周/月)收盘价"), F("pre_close", "float", "Y", "上一(周/月)收盘价【除权价，前复权】"), F("open_qfq", "float", "Y", "前复权(周/月)开盘价"), F("high_qfq", "float", "Y", "前复权(周/月)最高价"), F("low_qfq", "float", "Y", "前复权(周/月)最低价"), F("close_qfq", "float", "Y", "前复权(周/月)收盘价"), F("open_hfq", "float", "Y", "后复权(周/月)开盘价"), F("high_hfq", "float", "Y", "后复权(周/月)最高价"), F("low_hfq", "float", "Y", "后复权(周/月)最低价"), F("close_hfq", "float", "Y", "后复权(周/月)收盘价"), F("vol", "float", "Y", "(周/月)成交量"), F("amount", "float", "Y", "(周/月)成交额"), F("change", "float", "Y", "(周/月)涨跌额"), F("pct_chg", "float", "Y", "(周/月)涨跌幅 【基于除权后的昨收计算的涨跌幅：（今收-除权昨收）/除权昨收 】") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "adj_factor", "adj_factor", 28, "复权因子", "行情数据",
            "获取复权因子数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期(YYYYMMDD，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("adj_factor", "float", "Y", "复权因子") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "daily_basic", "daily_basic", 32, "每日指标", "行情数据",
            "获取每日指标数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "股票代码（二选一）"), F("trade_date", "str", "N", "交易日期 （二选一）"), F("start_date", "str", "N", "开始日期(YYYYMMDD)"), F("end_date", "str", "N", "结束日期(YYYYMMDD)") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("trade_date", "str", "Y", "交易日期"), F("close", "float", "Y", "当日收盘价"), F("turnover_rate", "float", "Y", "换手率（%） (成交量/无限售流通股数)"), F("turnover_rate_f", "float", "Y", "换手率（%）（自由流通股）(成交量/自由流通股数)"), F("volume_ratio", "float", "Y", "量比 VOL/MA"), F("pe", "float", "Y", "市盈率（总市值/净利润， 亏损的PE为空）"), F("pe_ttm", "float", "Y", "市盈率（ 总市值/净利润TTM，亏损的PE为空）"), F("pb", "float", "Y", "市净率（总市值/(净资产-其他权益工具)）"), F("ps", "float", "Y", "市销率 (总市值/营业收入(最新年报))"), F("ps_ttm", "float", "Y", "市销率（TTM）(总市值/营业收入TTM)"), F("dv_ratio", "float", "Y", "股息率 （%），除息日发生在去年期间的派现"), F("dv_ttm", "float", "Y", "股息率（TTM）（%），除息日在近12个月且分红报告期在12个月以内的派现"), F("total_share", "float", "Y", "总股本 （万股）"), F("float_share", "float", "Y", "流通股本 （万股）"), F("free_share", "float", "Y", "自由流通股本 （万股）"), F("total_mv", "float", "Y", "总市值 （万元）"), F("circ_mv", "float", "Y", "流通市值（万元）"), F("limit_status", "int", "N", "收盘涨跌状态：0-平盘，1-上涨(不含涨停)，2-涨停(不含一字涨停)，3-一字涨停，4-下跌(不含跌停)，5-跌停(不含一字跌停)，6-一字跌停") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_limit", "stk_limit", 183, "每日涨跌停价格", "行情数据",
            "获取每日涨跌停价格数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "TS股票代码"), F("pre_close", "float", "N", "昨日收盘价"), F("up_limit", "float", "Y", "涨停价"), F("down_limit", "float", "Y", "跌停价"), F("asset_type", "str", "N", "类型 STK"), F("exchange", "str", "N", "交易所：SSE/SZSE/BSE") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "suspend_d", "suspend_d", 214, "每日停复牌信息", "行情数据",
            "获取每日停复牌信息数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "股票代码(可输入多值)"), F("trade_date", "str", "N", "交易日日期"), F("start_date", "str", "N", "停复牌查询开始日期"), F("end_date", "str", "N", "停复牌查询结束日期"), F("suspend_type", "str", "N", "停复牌类型：S-停牌,R-复牌") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("trade_date", "str", "Y", "停复牌日期（覆盖从停牌到覆盖期间的连续日期）"), F("suspend_timing", "str", "Y", "日内停牌时间段（日内停牌才有值，否则为空值）"), F("suspend_type", "str", "Y", "停复牌类型：S-停牌，R-复牌") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "bak_daily", "bak_daily", 255, "备用行情", "行情数据",
            "获取备用行情数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("offset", "str", "N", "开始行数"), F("limit", "str", "N", "最大行数") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("name", "str", "Y", "股票名称"), F("pct_change", "float", "Y", "涨跌幅"), F("close", "float", "Y", "收盘价"), F("change", "float", "Y", "涨跌额"), F("open", "float", "Y", "开盘价"), F("high", "float", "Y", "最高价"), F("low", "float", "Y", "最低价"), F("pre_close", "float", "Y", "昨收价"), F("vol_ratio", "float", "Y", "量比"), F("turn_over", "float", "Y", "换手率"), F("swing", "float", "Y", "振幅"), F("vol", "float", "Y", "成交量"), F("amount", "float", "Y", "成交额"), F("selling", "float", "Y", "内盘（主动卖，手）"), F("buying", "float", "Y", "外盘（主动买， 手）"), F("total_share", "float", "Y", "总股本(亿)"), F("float_share", "float", "Y", "流通股本(亿)"), F("pe", "float", "Y", "市盈(动)"), F("industry", "str", "Y", "所属行业"), F("area", "str", "Y", "所属地域"), F("float_mv", "float", "Y", "流通市值"), F("total_mv", "float", "Y", "总市值"), F("avg_price", "float", "Y", "平均价"), F("strength", "float", "Y", "强弱度(%)"), F("activity", "float", "Y", "活跃度(%)"), F("avg_turnover", "float", "Y", "笔换手"), F("attack", "float", "Y", "攻击波(%)"), F("interval_3", "float", "Y", "近3月涨幅"), F("interval_6", "float", "Y", "近6月涨幅") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "income", "income", 33, "利润表", "财务数据",
            "获取利润表数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "股票代码"), F("ann_date", "str", "N", "公告日期（YYYYMMDD格式，下同）"), F("f_ann_date", "str", "N", "实际公告日期"), F("start_date", "str", "N", "公告日开始日期"), F("end_date", "str", "N", "公告日结束日期"), F("period", "str", "N", "报告期(每个季度最后一天的日期，比如20171231表示年报，20170630半年报，20170930三季报)"), F("report_type", "str", "N", "报告类型，参考文档最下方说明"), F("comp_type", "str", "N", "公司类型（1一般工商业2银行3保险4证券7多元金融）") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("ann_date", "str", "Y", "公告日期"), F("f_ann_date", "str", "Y", "实际公告日期"), F("end_date", "str", "Y", "报告期"), F("report_type", "str", "Y", "报告类型 见底部表"), F("comp_type", "str", "Y", "公司类型(1一般工商业2银行3保险4证券7多元金融)"), F("end_type", "str", "Y", "报告期类型"), F("basic_eps", "float", "Y", "基本每股收益"), F("diluted_eps", "float", "Y", "稀释每股收益"), F("total_revenue", "float", "Y", "营业总收入"), F("revenue", "float", "Y", "营业收入"), F("int_income", "float", "Y", "利息收入"), F("prem_earned", "float", "Y", "已赚保费"), F("comm_income", "float", "Y", "手续费及佣金收入"), F("n_commis_income", "float", "Y", "手续费及佣金净收入"), F("n_oth_income", "float", "Y", "其他经营净收益"), F("n_oth_b_income", "float", "Y", "加:其他业务净收益"), F("prem_income", "float", "Y", "保险业务收入"), F("out_prem", "float", "Y", "减:分出保费"), F("une_prem_reser", "float", "Y", "提取未到期责任准备金"), F("reins_income", "float", "Y", "其中:分保费收入"), F("n_sec_tb_income", "float", "Y", "代理买卖证券业务净收入"), F("n_sec_uw_income", "float", "Y", "证券承销业务净收入"), F("n_asset_mg_income", "float", "Y", "受托客户资产管理业务净收入"), F("oth_b_income", "float", "Y", "其他业务收入"), F("fv_value_chg_gain", "float", "Y", "加:公允价值变动净收益"), F("invest_income", "float", "Y", "加:投资净收益"), F("ass_invest_income", "float", "Y", "其中:对联营企业和合营企业的投资收益"), F("forex_gain", "float", "Y", "加:汇兑净收益"), F("total_cogs", "float", "Y", "营业总成本"), F("oper_cost", "float", "Y", "减:营业成本"), F("int_exp", "float", "Y", "减:利息支出"), F("comm_exp", "float", "Y", "减:手续费及佣金支出"), F("biz_tax_surchg", "float", "Y", "减:营业税金及附加"), F("sell_exp", "float", "Y", "减:销售费用"), F("admin_exp", "float", "Y", "减:管理费用"), F("fin_exp", "float", "Y", "减:财务费用"), F("assets_impair_loss", "float", "Y", "减:资产减值损失"), F("prem_refund", "float", "Y", "退保金"), F("compens_payout", "float", "Y", "赔付总支出"), F("reser_insur_liab", "float", "Y", "提取保险责任准备金"), F("div_payt", "float", "Y", "保户红利支出"), F("reins_exp", "float", "Y", "分保费用"), F("oper_exp", "float", "Y", "营业支出"), F("compens_payout_refu", "float", "Y", "减:摊回赔付支出"), F("insur_reser_refu", "float", "Y", "减:摊回保险责任准备金"), F("reins_cost_refund", "float", "Y", "减:摊回分保费用"), F("other_bus_cost", "float", "Y", "其他业务成本"), F("operate_profit", "float", "Y", "营业利润"), F("non_oper_income", "float", "Y", "加:营业外收入"), F("non_oper_exp", "float", "Y", "减:营业外支出"), F("nca_disploss", "float", "Y", "其中:减:非流动资产处置净损失"), F("total_profit", "float", "Y", "利润总额"), F("income_tax", "float", "Y", "所得税费用"), F("n_income", "float", "Y", "净利润(含少数股东损益)"), F("n_income_attr_p", "float", "Y", "净利润(不含少数股东损益)"), F("minority_gain", "float", "Y", "少数股东损益"), F("oth_compr_income", "float", "Y", "其他综合收益"), F("t_compr_income", "float", "Y", "综合收益总额"), F("compr_inc_attr_p", "float", "Y", "归属于母公司(或股东)的综合收益总额"), F("compr_inc_attr_m_s", "float", "Y", "归属于少数股东的综合收益总额"), F("ebit", "float", "Y", "息税前利润"), F("ebitda", "float", "Y", "息税折旧摊销前利润"), F("insurance_exp", "float", "Y", "保险业务支出"), F("undist_profit", "float", "Y", "年初未分配利润"), F("distable_profit", "float", "Y", "可分配利润"), F("rd_exp", "float", "Y", "研发费用"), F("fin_exp_int_exp", "float", "Y", "财务费用:利息费用"), F("fin_exp_int_inc", "float", "Y", "财务费用:利息收入"), F("transfer_surplus_rese", "float", "Y", "盈余公积转入"), F("transfer_housing_imprest", "float", "Y", "住房周转金转入"), F("transfer_oth", "float", "Y", "其他转入"), F("adj_lossgain", "float", "Y", "调整以前年度损益"), F("withdra_legal_surplus", "float", "Y", "提取法定盈余公积"), F("withdra_legal_pubfund", "float", "Y", "提取法定公益金"), F("withdra_biz_devfund", "float", "Y", "提取企业发展基金"), F("withdra_rese_fund", "float", "Y", "提取储备基金"), F("withdra_oth_ersu", "float", "Y", "提取任意盈余公积金"), F("workers_welfare", "float", "Y", "职工奖金福利"), F("distr_profit_shrhder", "float", "Y", "可供股东分配的利润"), F("prfshare_payable_dvd", "float", "Y", "应付优先股股利"), F("comshare_payable_dvd", "float", "Y", "应付普通股股利"), F("capit_comstock_div", "float", "Y", "转作股本的普通股股利"), F("net_after_nr_lp_correct", "float", "N", "扣除非经常性损益后的净利润（更正前）"), F("credit_impa_loss", "float", "N", "信用减值损失"), F("net_expo_hedging_benefits", "float", "N", "净敞口套期收益"), F("oth_impair_loss_assets", "float", "N", "其他资产减值损失"), F("total_opcost", "float", "N", "营业总成本（二）数据口径不包括“信用减值损失”及“资产减值损失”"), F("amodcost_fin_assets", "float", "N", "以摊余成本计量的金融资产终止确认收益"), F("oth_income", "float", "N", "其他收益"), F("asset_disp_income", "float", "N", "资产处置收益"), F("continued_net_profit", "float", "N", "持续经营净利润"), F("end_net_profit", "float", "N", "终止经营净利润"), F("update_flag", "str", "Y", "更新标识") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "balancesheet", "balancesheet", 36, "资产负债表", "财务数据",
            "获取资产负债表数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "股票代码"), F("ann_date", "str", "N", "公告日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "公告日开始日期"), F("end_date", "str", "N", "公告日结束日期"), F("period", "str", "N", "报告期(每个季度最后一天的日期，比如20171231表示年报，20170630半年报，20170930三季报)"), F("report_type", "str", "N", "报告类型：见下方详细说明"), F("comp_type", "str", "N", "公司类型：1一般工商业 2银行 3保险 4证券 7多元金融") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("ann_date", "str", "Y", "公告日期"), F("f_ann_date", "str", "Y", "实际公告日期"), F("end_date", "str", "Y", "报告期"), F("report_type", "str", "Y", "报表类型"), F("comp_type", "str", "Y", "公司类型(1一般工商业2银行3保险4证券7多元金融)"), F("end_type", "str", "Y", "报告期类型"), F("total_share", "float", "Y", "期末总股本（股）"), F("cap_rese", "float", "Y", "资本公积金"), F("undistr_porfit", "float", "Y", "未分配利润"), F("surplus_rese", "float", "Y", "盈余公积金"), F("special_rese", "float", "Y", "专项储备"), F("money_cap", "float", "Y", "货币资金"), F("trad_asset", "float", "Y", "交易性金融资产"), F("notes_receiv", "float", "Y", "应收票据"), F("accounts_receiv", "float", "Y", "应收账款"), F("oth_receiv", "float", "Y", "其他应收款"), F("prepayment", "float", "Y", "预付款项"), F("div_receiv", "float", "Y", "应收股利"), F("int_receiv", "float", "Y", "应收利息"), F("inventories", "float", "Y", "存货"), F("amor_exp", "float", "Y", "待摊费用"), F("nca_within_1y", "float", "Y", "一年内到期的非流动资产"), F("sett_rsrv", "float", "Y", "结算备付金"), F("loanto_oth_bank_fi", "float", "Y", "拆出资金"), F("premium_receiv", "float", "Y", "应收保费"), F("reinsur_receiv", "float", "Y", "应收分保账款"), F("reinsur_res_receiv", "float", "Y", "应收分保合同准备金"), F("pur_resale_fa", "float", "Y", "买入返售金融资产"), F("oth_cur_assets", "float", "Y", "其他流动资产"), F("total_cur_assets", "float", "Y", "流动资产合计"), F("fa_avail_for_sale", "float", "Y", "可供出售金融资产"), F("htm_invest", "float", "Y", "持有至到期投资"), F("lt_eqt_invest", "float", "Y", "长期股权投资"), F("invest_real_estate", "float", "Y", "投资性房地产"), F("time_deposits", "float", "Y", "定期存款"), F("oth_assets", "float", "Y", "其他资产"), F("lt_rec", "float", "Y", "长期应收款"), F("fix_assets", "float", "Y", "固定资产"), F("cip", "float", "Y", "在建工程"), F("const_materials", "float", "Y", "工程物资"), F("fixed_assets_disp", "float", "Y", "固定资产清理"), F("produc_bio_assets", "float", "Y", "生产性生物资产"), F("oil_and_gas_assets", "float", "Y", "油气资产"), F("intan_assets", "float", "Y", "无形资产"), F("r_and_d", "float", "Y", "研发支出"), F("goodwill", "float", "Y", "商誉"), F("lt_amor_exp", "float", "Y", "长期待摊费用"), F("defer_tax_assets", "float", "Y", "递延所得税资产"), F("decr_in_disbur", "float", "Y", "发放贷款及垫款"), F("oth_nca", "float", "Y", "其他非流动资产"), F("total_nca", "float", "Y", "非流动资产合计"), F("cash_reser_cb", "float", "Y", "现金及存放中央银行款项"), F("depos_in_oth_bfi", "float", "Y", "存放同业和其它金融机构款项"), F("prec_metals", "float", "Y", "贵金属"), F("deriv_assets", "float", "Y", "衍生金融资产"), F("rr_reins_une_prem", "float", "Y", "应收分保未到期责任准备金"), F("rr_reins_outstd_cla", "float", "Y", "应收分保未决赔款准备金"), F("rr_reins_lins_liab", "float", "Y", "应收分保寿险责任准备金"), F("rr_reins_lthins_liab", "float", "Y", "应收分保长期健康险责任准备金"), F("refund_depos", "float", "Y", "存出保证金"), F("ph_pledge_loans", "float", "Y", "保户质押贷款"), F("refund_cap_depos", "float", "Y", "存出资本保证金"), F("indep_acct_assets", "float", "Y", "独立账户资产"), F("client_depos", "float", "Y", "其中：客户资金存款"), F("client_prov", "float", "Y", "其中：客户备付金"), F("transac_seat_fee", "float", "Y", "其中:交易席位费"), F("invest_as_receiv", "float", "Y", "应收款项类投资"), F("total_assets", "float", "Y", "资产总计"), F("lt_borr", "float", "Y", "长期借款"), F("st_borr", "float", "Y", "短期借款"), F("cb_borr", "float", "Y", "向中央银行借款"), F("depos_ib_deposits", "float", "Y", "吸收存款及同业存放"), F("loan_oth_bank", "float", "Y", "拆入资金"), F("trading_fl", "float", "Y", "交易性金融负债"), F("notes_payable", "float", "Y", "应付票据"), F("acct_payable", "float", "Y", "应付账款"), F("adv_receipts", "float", "Y", "预收款项"), F("sold_for_repur_fa", "float", "Y", "卖出回购金融资产款"), F("comm_payable", "float", "Y", "应付手续费及佣金"), F("payroll_payable", "float", "Y", "应付职工薪酬"), F("taxes_payable", "float", "Y", "应交税费"), F("int_payable", "float", "Y", "应付利息"), F("div_payable", "float", "Y", "应付股利"), F("oth_payable", "float", "Y", "其他应付款"), F("acc_exp", "float", "Y", "预提费用"), F("deferred_inc", "float", "Y", "递延收益"), F("st_bonds_payable", "float", "Y", "应付短期债券"), F("payable_to_reinsurer", "float", "Y", "应付分保账款"), F("rsrv_insur_cont", "float", "Y", "保险合同准备金"), F("acting_trading_sec", "float", "Y", "代理买卖证券款"), F("acting_uw_sec", "float", "Y", "代理承销证券款"), F("non_cur_liab_due_1y", "float", "Y", "一年内到期的非流动负债"), F("oth_cur_liab", "float", "Y", "其他流动负债"), F("total_cur_liab", "float", "Y", "流动负债合计"), F("bond_payable", "float", "Y", "应付债券"), F("lt_payable", "float", "Y", "长期应付款"), F("specific_payables", "float", "Y", "专项应付款"), F("estimated_liab", "float", "Y", "预计负债"), F("defer_tax_liab", "float", "Y", "递延所得税负债"), F("defer_inc_non_cur_liab", "float", "Y", "递延收益-非流动负债"), F("oth_ncl", "float", "Y", "其他非流动负债"), F("total_ncl", "float", "Y", "非流动负债合计"), F("depos_oth_bfi", "float", "Y", "同业和其它金融机构存放款项"), F("deriv_liab", "float", "Y", "衍生金融负债"), F("depos", "float", "Y", "吸收存款"), F("agency_bus_liab", "float", "Y", "代理业务负债"), F("oth_liab", "float", "Y", "其他负债"), F("prem_receiv_adva", "float", "Y", "预收保费"), F("depos_received", "float", "Y", "存入保证金"), F("ph_invest", "float", "Y", "保户储金及投资款"), F("reser_une_prem", "float", "Y", "未到期责任准备金"), F("reser_outstd_claims", "float", "Y", "未决赔款准备金"), F("reser_lins_liab", "float", "Y", "寿险责任准备金"), F("reser_lthins_liab", "float", "Y", "长期健康险责任准备金"), F("indept_acc_liab", "float", "Y", "独立账户负债"), F("pledge_borr", "float", "Y", "其中:质押借款"), F("indem_payable", "float", "Y", "应付赔付款"), F("policy_div_payable", "float", "Y", "应付保单红利"), F("total_liab", "float", "Y", "负债合计"), F("treasury_share", "float", "Y", "减:库存股"), F("ordin_risk_reser", "float", "Y", "一般风险准备"), F("forex_differ", "float", "Y", "外币报表折算差额"), F("invest_loss_unconf", "float", "Y", "未确认的投资损失"), F("minority_int", "float", "Y", "少数股东权益"), F("total_hldr_eqy_exc_min_int", "float", "Y", "股东权益合计(不含少数股东权益)"), F("total_hldr_eqy_inc_min_int", "float", "Y", "股东权益合计(含少数股东权益)"), F("total_liab_hldr_eqy", "float", "Y", "负债及股东权益总计"), F("lt_payroll_payable", "float", "Y", "长期应付职工薪酬"), F("oth_comp_income", "float", "Y", "其他综合收益"), F("oth_eqt_tools", "float", "Y", "其他权益工具"), F("oth_eqt_tools_p_shr", "float", "Y", "其他权益工具(优先股)"), F("lending_funds", "float", "Y", "融出资金"), F("acc_receivable", "float", "Y", "应收款项"), F("st_fin_payable", "float", "Y", "应付短期融资款"), F("payables", "float", "Y", "应付款项"), F("hfs_assets", "float", "Y", "持有待售的资产"), F("hfs_sales", "float", "Y", "持有待售的负债"), F("cost_fin_assets", "float", "Y", "以摊余成本计量的金融资产"), F("fair_value_fin_assets", "float", "Y", "以公允价值计量且其变动计入其他综合收益的金融资产"), F("cip_total", "float", "Y", "在建工程(合计)(元)"), F("oth_pay_total", "float", "Y", "其他应付款(合计)(元)"), F("long_pay_total", "float", "Y", "长期应付款(合计)(元)"), F("debt_invest", "float", "Y", "债权投资(元)"), F("oth_debt_invest", "float", "Y", "其他债权投资(元)"), F("oth_eq_invest", "float", "N", "其他权益工具投资(元)"), F("oth_illiq_fin_assets", "float", "N", "其他非流动金融资产(元)"), F("oth_eq_ppbond", "float", "N", "其他权益工具:永续债(元)"), F("receiv_financing", "float", "N", "应收款项融资"), F("use_right_assets", "float", "N", "使用权资产"), F("lease_liab", "float", "N", "租赁负债"), F("contract_assets", "float", "Y", "合同资产"), F("contract_liab", "float", "Y", "合同负债"), F("accounts_receiv_bill", "float", "Y", "应收票据及应收账款"), F("accounts_pay", "float", "Y", "应付票据及应付账款"), F("oth_rcv_total", "float", "Y", "其他应收款(合计)（元）"), F("fix_assets_total", "float", "Y", "固定资产(合计)(元)"), F("update_flag", "str", "Y", "更新标识") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cashflow", "cashflow", 44, "现金流量表", "财务数据",
            "获取现金流量表数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "股票代码"), F("ann_date", "str", "N", "公告日期（YYYYMMDD格式，下同）"), F("f_ann_date", "str", "N", "实际公告日期"), F("start_date", "str", "N", "公告日开始日期"), F("end_date", "str", "N", "公告日结束日期"), F("period", "str", "N", "报告期(每个季度最后一天的日期，比如20171231表示年报，20170630半年报，20170930三季报)"), F("report_type", "str", "N", "报告类型：见下方详细说明"), F("comp_type", "str", "N", "公司类型：1一般工商业 2银行 3保险 4证券 7多元金融"), F("is_calc", "int", "N", "是否计算报表") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("ann_date", "str", "Y", "公告日期"), F("f_ann_date", "str", "Y", "实际公告日期"), F("end_date", "str", "Y", "报告期"), F("comp_type", "str", "Y", "公司类型(1一般工商业2银行3保险4证券7多元金融)"), F("report_type", "str", "Y", "报表类型"), F("end_type", "str", "Y", "报告期类型"), F("net_profit", "float", "Y", "净利润"), F("finan_exp", "float", "Y", "财务费用"), F("c_fr_sale_sg", "float", "Y", "销售商品、提供劳务收到的现金"), F("recp_tax_rends", "float", "Y", "收到的税费返还"), F("n_depos_incr_fi", "float", "Y", "客户存款和同业存放款项净增加额"), F("n_incr_loans_cb", "float", "Y", "向中央银行借款净增加额"), F("n_inc_borr_oth_fi", "float", "Y", "向其他金融机构拆入资金净增加额"), F("prem_fr_orig_contr", "float", "Y", "收到原保险合同保费取得的现金"), F("n_incr_insured_dep", "float", "Y", "保户储金净增加额"), F("n_reinsur_prem", "float", "Y", "收到再保业务现金净额"), F("n_incr_disp_tfa", "float", "Y", "处置交易性金融资产净增加额"), F("ifc_cash_incr", "float", "Y", "收取利息和手续费净增加额"), F("n_incr_disp_faas", "float", "Y", "处置可供出售金融资产净增加额"), F("n_incr_loans_oth_bank", "float", "Y", "拆入资金净增加额"), F("n_cap_incr_repur", "float", "Y", "回购业务资金净增加额"), F("c_fr_oth_operate_a", "float", "Y", "收到其他与经营活动有关的现金"), F("c_inf_fr_operate_a", "float", "Y", "经营活动现金流入小计"), F("c_paid_goods_s", "float", "Y", "购买商品、接受劳务支付的现金"), F("c_paid_to_for_empl", "float", "Y", "支付给职工以及为职工支付的现金"), F("c_paid_for_taxes", "float", "Y", "支付的各项税费"), F("n_incr_clt_loan_adv", "float", "Y", "客户贷款及垫款净增加额"), F("n_incr_dep_cbob", "float", "Y", "存放央行和同业款项净增加额"), F("c_pay_claims_orig_inco", "float", "Y", "支付原保险合同赔付款项的现金"), F("pay_handling_chrg", "float", "Y", "支付手续费的现金"), F("pay_comm_insur_plcy", "float", "Y", "支付保单红利的现金"), F("oth_cash_pay_oper_act", "float", "Y", "支付其他与经营活动有关的现金"), F("st_cash_out_act", "float", "Y", "经营活动现金流出小计"), F("n_cashflow_act", "float", "Y", "经营活动产生的现金流量净额"), F("oth_recp_ral_inv_act", "float", "Y", "收到其他与投资活动有关的现金"), F("c_disp_withdrwl_invest", "float", "Y", "收回投资收到的现金"), F("c_recp_return_invest", "float", "Y", "取得投资收益收到的现金"), F("n_recp_disp_fiolta", "float", "Y", "处置固定资产、无形资产和其他长期资产收回的现金净额"), F("n_recp_disp_sobu", "float", "Y", "处置子公司及其他营业单位收到的现金净额"), F("stot_inflows_inv_act", "float", "Y", "投资活动现金流入小计"), F("c_pay_acq_const_fiolta", "float", "Y", "购建固定资产、无形资产和其他长期资产支付的现金"), F("c_paid_invest", "float", "Y", "投资支付的现金"), F("n_disp_subs_oth_biz", "float", "Y", "取得子公司及其他营业单位支付的现金净额"), F("oth_pay_ral_inv_act", "float", "Y", "支付其他与投资活动有关的现金"), F("n_incr_pledge_loan", "float", "Y", "质押贷款净增加额"), F("stot_out_inv_act", "float", "Y", "投资活动现金流出小计"), F("n_cashflow_inv_act", "float", "Y", "投资活动产生的现金流量净额"), F("c_recp_borrow", "float", "Y", "取得借款收到的现金"), F("proc_issue_bonds", "float", "Y", "发行债券收到的现金"), F("oth_cash_recp_ral_fnc_act", "float", "Y", "收到其他与筹资活动有关的现金"), F("stot_cash_in_fnc_act", "float", "Y", "筹资活动现金流入小计"), F("free_cashflow", "float", "Y", "企业自由现金流量"), F("c_prepay_amt_borr", "float", "Y", "偿还债务支付的现金"), F("c_pay_dist_dpcp_int_exp", "float", "Y", "分配股利、利润或偿付利息支付的现金"), F("incl_dvd_profit_paid_sc_ms", "float", "Y", "其中:子公司支付给少数股东的股利、利润"), F("oth_cashpay_ral_fnc_act", "float", "Y", "支付其他与筹资活动有关的现金"), F("stot_cashout_fnc_act", "float", "Y", "筹资活动现金流出小计"), F("n_cash_flows_fnc_act", "float", "Y", "筹资活动产生的现金流量净额"), F("eff_fx_flu_cash", "float", "Y", "汇率变动对现金的影响"), F("n_incr_cash_cash_equ", "float", "Y", "现金及现金等价物净增加额"), F("c_cash_equ_beg_period", "float", "Y", "期初现金及现金等价物余额"), F("c_cash_equ_end_period", "float", "Y", "期末现金及现金等价物余额"), F("c_recp_cap_contrib", "float", "Y", "吸收投资收到的现金"), F("incl_cash_rec_saims", "float", "Y", "其中:子公司吸收少数股东投资收到的现金"), F("uncon_invest_loss", "float", "Y", "未确认投资损失"), F("prov_depr_assets", "float", "Y", "加:资产减值准备"), F("depr_fa_coga_dpba", "float", "Y", "固定资产折旧、油气资产折耗、生产性生物资产折旧"), F("amort_intang_assets", "float", "Y", "无形资产摊销"), F("lt_amort_deferred_exp", "float", "Y", "长期待摊费用摊销"), F("decr_deferred_exp", "float", "Y", "待摊费用减少"), F("incr_acc_exp", "float", "Y", "预提费用增加"), F("loss_disp_fiolta", "float", "Y", "处置固定、无形资产和其他长期资产的损失"), F("loss_scr_fa", "float", "Y", "固定资产报废损失"), F("loss_fv_chg", "float", "Y", "公允价值变动损失"), F("invest_loss", "float", "Y", "投资损失"), F("decr_def_inc_tax_assets", "float", "Y", "递延所得税资产减少"), F("incr_def_inc_tax_liab", "float", "Y", "递延所得税负债增加"), F("decr_inventories", "float", "Y", "存货的减少"), F("decr_oper_payable", "float", "Y", "经营性应收项目的减少"), F("incr_oper_payable", "float", "Y", "经营性应付项目的增加"), F("others", "float", "Y", "其他"), F("im_net_cashflow_oper_act", "float", "Y", "经营活动产生的现金流量净额(间接法)"), F("conv_debt_into_cap", "float", "Y", "债务转为资本"), F("conv_copbonds_due_within_1y", "float", "Y", "一年内到期的可转换公司债券"), F("fa_fnc_leases", "float", "Y", "融资租入固定资产"), F("im_n_incr_cash_equ", "float", "Y", "现金及现金等价物净增加额(间接法)"), F("net_dism_capital_add", "float", "Y", "拆出资金净增加额"), F("net_cash_rece_sec", "float", "Y", "代理买卖证券收到的现金净额(元)"), F("credit_impa_loss", "float", "Y", "信用减值损失"), F("use_right_asset_dep", "float", "Y", "使用权资产折旧"), F("oth_loss_asset", "float", "Y", "其他资产减值损失"), F("end_bal_cash", "float", "Y", "现金的期末余额"), F("beg_bal_cash", "float", "Y", "减:现金的期初余额"), F("end_bal_cash_equ", "float", "Y", "加:现金等价物的期末余额"), F("beg_bal_cash_equ", "float", "Y", "减:现金等价物的期初余额"), F("update_flag", "str", "Y", "更新标志(1最新）") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "forecast", "forecast", 45, "业绩预告", "财务数据",
            "获取业绩预告数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "股票代码(二选一)"), F("ann_date", "str", "N", "公告日期 (二选一)"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期"), F("period", "str", "N", "报告期(每个季度最后一天的日期，比如20171231表示年报，20170630半年报，20170930三季报)"), F("type", "str", "N", "预告类型(预增/预减/扭亏/首亏/续亏/续盈/略增/略减)") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("ann_date", "str", "Y", "公告日期"), F("end_date", "str", "Y", "报告期"), F("type", "str", "Y", "业绩预告类型(预增/预减/扭亏/首亏/续亏/续盈/略增/略减)"), F("p_change_min", "float", "Y", "预告净利润变动幅度下限（%）"), F("p_change_max", "float", "Y", "预告净利润变动幅度上限（%）"), F("net_profit_min", "float", "Y", "预告净利润下限（万元）"), F("net_profit_max", "float", "Y", "预告净利润上限（万元）"), F("last_parent_net", "float", "Y", "上年同期归属母公司净利润"), F("first_ann_date", "str", "Y", "首次公告日"), F("summary", "str", "Y", "业绩预告摘要"), F("change_reason", "str", "Y", "业绩变动原因") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "express", "express", 46, "业绩快报", "财务数据",
            "获取业绩快报数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "股票代码"), F("ann_date", "str", "N", "公告日期"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期"), F("period", "str", "N", "报告期(每个季度最后一天的日期,比如20171231表示年报，20170630半年报，20170930三季报)") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("ann_date", "str", "Y", "公告日期"), F("end_date", "str", "Y", "报告期"), F("revenue", "float", "Y", "营业收入(元)"), F("operate_profit", "float", "Y", "营业利润(元)"), F("total_profit", "float", "Y", "利润总额(元)"), F("n_income", "float", "Y", "净利润(元)"), F("total_assets", "float", "Y", "总资产(元)"), F("total_hldr_eqy_exc_min_int", "float", "Y", "股东权益合计(不含少数股东权益)(元)"), F("diluted_eps", "float", "Y", "每股收益(摊薄)(元)"), F("diluted_roe", "float", "Y", "净资产收益率(摊薄)(%)"), F("yoy_net_profit", "float", "Y", "去年同期修正后净利润"), F("bps", "float", "Y", "每股净资产"), F("yoy_sales", "float", "N", "同比增长率:营业收入"), F("yoy_op", "float", "N", "同比增长率:营业利润"), F("yoy_tp", "float", "N", "同比增长率:利润总额"), F("yoy_dedu_np", "float", "N", "同比增长率:归属母公司股东的净利润"), F("yoy_eps", "float", "N", "同比增长率:基本每股收益"), F("yoy_roe", "float", "N", "同比增减:加权平均净资产收益率"), F("growth_assets", "float", "N", "比年初增长率:总资产"), F("yoy_equity", "float", "N", "比年初增长率:归属母公司的股东权益"), F("growth_bps", "float", "N", "比年初增长率:归属于母公司股东的每股净资产"), F("or_last_year", "float", "N", "去年同期营业收入"), F("op_last_year", "float", "N", "去年同期营业利润"), F("tp_last_year", "float", "N", "去年同期利润总额"), F("np_last_year", "float", "N", "去年同期净利润"), F("eps_last_year", "float", "N", "去年同期每股收益"), F("open_net_assets", "float", "N", "期初净资产"), F("open_bps", "float", "N", "期初每股净资产"), F("perf_summary", "str", "N", "业绩简要说明"), F("is_audit", "int", "N", "是否审计： 1是 0否"), F("remark", "str", "N", "备注") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "dividend", "dividend", 103, "分红送股数据", "财务数据",
            "获取分红送股数据数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("ann_date", "str", "N", "公告日"), F("record_date", "str", "N", "股权登记日期"), F("ex_date", "str", "N", "除权除息日"), F("imp_ann_date", "str", "N", "实施公告日"), F("div_proc", "str", "N", "实施进度") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("end_date", "str", "Y", "分红年度"), F("ann_date", "str", "Y", "公告日(预案，决案)"), F("div_proc", "str", "Y", "实施进度"), F("stk_div", "float", "Y", "每股送转"), F("stk_bo_rate", "float", "Y", "每股送股比例（股）"), F("stk_co_rate", "float", "Y", "每股转增比例（股）"), F("cash_div", "float", "Y", "每股分红（税后）（元）"), F("cash_div_tax", "float", "Y", "每股分红（税前）（元）"), F("record_date", "str", "Y", "股权登记日"), F("ex_date", "str", "Y", "除权除息日"), F("pay_date", "str", "Y", "派息日"), F("div_listdate", "str", "Y", "红股上市日"), F("imp_ann_date", "str", "Y", "实施公告日"), F("base_date", "str", "N", "基准日"), F("base_share", "float", "N", "基准股本（万）") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fina_indicator", "fina_indicator", 79, "财务指标数据", "财务数据",
            "获取财务指标数据数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "TS股票代码,e.g. 600001.SH/000001.SZ"), F("ann_date", "str", "N", "公告日期"), F("start_date", "str", "N", "报告期开始日期"), F("end_date", "str", "N", "报告期结束日期"), F("period", "str", "N", "报告期(每个季度最后一天的日期,比如20171231表示年报)") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("ann_date", "str", "Y", "公告日期"), F("end_date", "str", "Y", "报告期"), F("eps", "float", "Y", "基本每股收益"), F("dt_eps", "float", "Y", "稀释每股收益"), F("total_revenue_ps", "float", "Y", "每股营业总收入"), F("revenue_ps", "float", "Y", "每股营业收入"), F("capital_rese_ps", "float", "Y", "每股资本公积"), F("surplus_rese_ps", "float", "Y", "每股盈余公积"), F("undist_profit_ps", "float", "Y", "每股未分配利润"), F("extra_item", "float", "Y", "非经常性损益"), F("profit_dedt", "float", "Y", "扣除非经常性损益后的净利润（扣非净利润）"), F("gross_margin", "float", "Y", "毛利"), F("current_ratio", "float", "Y", "流动比率"), F("quick_ratio", "float", "Y", "速动比率"), F("cash_ratio", "float", "Y", "保守速动比率"), F("invturn_days", "float", "N", "存货周转天数"), F("arturn_days", "float", "N", "应收账款周转天数"), F("inv_turn", "float", "N", "存货周转率"), F("ar_turn", "float", "Y", "应收账款周转率"), F("ca_turn", "float", "Y", "流动资产周转率"), F("fa_turn", "float", "Y", "固定资产周转率"), F("assets_turn", "float", "Y", "总资产周转率"), F("op_income", "float", "Y", "经营活动净收益"), F("valuechange_income", "float", "N", "价值变动净收益"), F("interst_income", "float", "N", "利息费用"), F("daa", "float", "N", "折旧与摊销"), F("ebit", "float", "Y", "息税前利润"), F("ebitda", "float", "Y", "息税折旧摊销前利润"), F("fcff", "float", "Y", "企业自由现金流量"), F("fcfe", "float", "Y", "股权自由现金流量"), F("current_exint", "float", "Y", "无息流动负债"), F("noncurrent_exint", "float", "Y", "无息非流动负债"), F("interestdebt", "float", "Y", "带息债务"), F("netdebt", "float", "Y", "净债务"), F("tangible_asset", "float", "Y", "有形资产"), F("working_capital", "float", "Y", "营运资金"), F("networking_capital", "float", "Y", "营运流动资本"), F("invest_capital", "float", "Y", "全部投入资本"), F("retained_earnings", "float", "Y", "留存收益"), F("diluted2_eps", "float", "Y", "期末摊薄每股收益"), F("bps", "float", "Y", "每股净资产"), F("ocfps", "float", "Y", "每股经营活动产生的现金流量净额"), F("retainedps", "float", "Y", "每股留存收益"), F("cfps", "float", "Y", "每股现金流量净额"), F("ebit_ps", "float", "Y", "每股息税前利润"), F("fcff_ps", "float", "Y", "每股企业自由现金流量"), F("fcfe_ps", "float", "Y", "每股股东自由现金流量"), F("netprofit_margin", "float", "Y", "销售净利率"), F("grossprofit_margin", "float", "Y", "销售毛利率"), F("cogs_of_sales", "float", "Y", "销售成本率"), F("expense_of_sales", "float", "Y", "销售期间费用率"), F("profit_to_gr", "float", "Y", "净利润/营业总收入"), F("saleexp_to_gr", "float", "Y", "销售费用/营业总收入"), F("adminexp_of_gr", "float", "Y", "管理费用/营业总收入"), F("finaexp_of_gr", "float", "Y", "财务费用/营业总收入"), F("impai_ttm", "float", "Y", "资产减值损失/营业总收入"), F("gc_of_gr", "float", "Y", "营业总成本/营业总收入"), F("op_of_gr", "float", "Y", "营业利润/营业总收入"), F("ebit_of_gr", "float", "Y", "息税前利润/营业总收入"), F("roe", "float", "Y", "净资产收益率"), F("roe_waa", "float", "Y", "加权平均净资产收益率"), F("roe_dt", "float", "Y", "净资产收益率(扣除非经常损益)"), F("roa", "float", "Y", "总资产报酬率"), F("npta", "float", "Y", "总资产净利润"), F("roic", "float", "Y", "投入资本回报率"), F("roe_yearly", "float", "Y", "年化净资产收益率"), F("roa2_yearly", "float", "Y", "年化总资产报酬率"), F("roe_avg", "float", "N", "平均净资产收益率(增发条件)"), F("opincome_of_ebt", "float", "N", "经营活动净收益/利润总额"), F("investincome_of_ebt", "float", "N", "价值变动净收益/利润总额"), F("n_op_profit_of_ebt", "float", "N", "营业外收支净额/利润总额"), F("tax_to_ebt", "float", "N", "所得税/利润总额"), F("dtprofit_to_profit", "float", "N", "扣除非经常损益后的净利润/净利润"), F("salescash_to_or", "float", "N", "销售商品提供劳务收到的现金/营业收入"), F("ocf_to_or", "float", "N", "经营活动产生的现金流量净额/营业收入"), F("ocf_to_opincome", "float", "N", "经营活动产生的现金流量净额/经营活动净收益"), F("capitalized_to_da", "float", "N", "资本支出/折旧和摊销"), F("debt_to_assets", "float", "Y", "资产负债率"), F("assets_to_eqt", "float", "Y", "权益乘数"), F("dp_assets_to_eqt", "float", "Y", "权益乘数(杜邦分析)"), F("ca_to_assets", "float", "Y", "流动资产/总资产"), F("nca_to_assets", "float", "Y", "非流动资产/总资产"), F("tbassets_to_totalassets", "float", "Y", "有形资产/总资产"), F("int_to_talcap", "float", "Y", "带息债务/全部投入资本"), F("eqt_to_talcapital", "float", "Y", "归属于母公司的股东权益/全部投入资本"), F("currentdebt_to_debt", "float", "Y", "流动负债/负债合计"), F("longdeb_to_debt", "float", "Y", "非流动负债/负债合计"), F("ocf_to_shortdebt", "float", "Y", "经营活动产生的现金流量净额/流动负债"), F("debt_to_eqt", "float", "Y", "产权比率"), F("eqt_to_debt", "float", "Y", "归属于母公司的股东权益/负债合计"), F("eqt_to_interestdebt", "float", "Y", "归属于母公司的股东权益/带息债务"), F("tangibleasset_to_debt", "float", "Y", "有形资产/负债合计"), F("tangasset_to_intdebt", "float", "Y", "有形资产/带息债务"), F("tangibleasset_to_netdebt", "float", "Y", "有形资产/净债务"), F("ocf_to_debt", "float", "Y", "经营活动产生的现金流量净额/负债合计"), F("ocf_to_interestdebt", "float", "N", "经营活动产生的现金流量净额/带息债务"), F("ocf_to_netdebt", "float", "N", "经营活动产生的现金流量净额/净债务"), F("ebit_to_interest", "float", "N", "已获利息倍数(EBIT/利息费用)"), F("longdebt_to_workingcapital", "float", "N", "长期债务与营运资金比率"), F("ebitda_to_debt", "float", "N", "息税折旧摊销前利润/负债合计"), F("turn_days", "float", "Y", "营业周期"), F("roa_yearly", "float", "Y", "年化总资产净利率"), F("roa_dp", "float", "Y", "总资产净利率(杜邦分析)"), F("fixed_assets", "float", "Y", "固定资产合计"), F("profit_prefin_exp", "float", "N", "扣除财务费用前营业利润"), F("non_op_profit", "float", "N", "非营业利润"), F("op_to_ebt", "float", "N", "营业利润／利润总额"), F("nop_to_ebt", "float", "N", "非营业利润／利润总额"), F("ocf_to_profit", "float", "N", "经营活动产生的现金流量净额／营业利润"), F("cash_to_liqdebt", "float", "N", "货币资金／流动负债"), F("cash_to_liqdebt_withinterest", "float", "N", "货币资金／带息流动负债"), F("op_to_liqdebt", "float", "N", "营业利润／流动负债"), F("op_to_debt", "float", "N", "营业利润／负债合计"), F("roic_yearly", "float", "N", "年化投入资本回报率"), F("total_fa_trun", "float", "N", "固定资产合计周转率"), F("profit_to_op", "float", "Y", "利润总额／营业收入"), F("q_opincome", "float", "N", "经营活动单季度净收益"), F("q_investincome", "float", "N", "价值变动单季度净收益"), F("q_dtprofit", "float", "N", "扣除非经常损益后的单季度净利润"), F("q_eps", "float", "N", "每股收益(单季度)"), F("q_netprofit_margin", "float", "N", "销售净利率(单季度)"), F("q_gsprofit_margin", "float", "N", "销售毛利率(单季度)"), F("q_exp_to_sales", "float", "N", "销售期间费用率(单季度)"), F("q_profit_to_gr", "float", "N", "净利润／营业总收入(单季度)"), F("q_saleexp_to_gr", "float", "Y", "销售费用／营业总收入 (单季度)"), F("q_adminexp_to_gr", "float", "N", "管理费用／营业总收入 (单季度)"), F("q_finaexp_to_gr", "float", "N", "财务费用／营业总收入 (单季度)"), F("q_impair_to_gr_ttm", "float", "N", "资产减值损失／营业总收入(单季度)"), F("q_gc_to_gr", "float", "Y", "营业总成本／营业总收入 (单季度)"), F("q_op_to_gr", "float", "N", "营业利润／营业总收入(单季度)"), F("q_roe", "float", "Y", "净资产收益率(单季度)"), F("q_dt_roe", "float", "Y", "净资产单季度收益率(扣除非经常损益)"), F("q_npta", "float", "Y", "总资产净利润(单季度)"), F("q_opincome_to_ebt", "float", "N", "经营活动净收益／利润总额(单季度)"), F("q_investincome_to_ebt", "float", "N", "价值变动净收益／利润总额(单季度)"), F("q_dtprofit_to_profit", "float", "N", "扣除非经常损益后的净利润／净利润(单季度)"), F("q_salescash_to_or", "float", "N", "销售商品提供劳务收到的现金／营业收入(单季度)"), F("q_ocf_to_sales", "float", "Y", "经营活动产生的现金流量净额／营业收入(单季度)"), F("q_ocf_to_or", "float", "N", "经营活动产生的现金流量净额／经营活动净收益(单季度)"), F("basic_eps_yoy", "float", "Y", "基本每股收益同比增长率(%)"), F("dt_eps_yoy", "float", "Y", "稀释每股收益同比增长率(%)"), F("cfps_yoy", "float", "Y", "每股经营活动产生的现金流量净额同比增长率(%)"), F("op_yoy", "float", "Y", "营业利润同比增长率(%)"), F("ebt_yoy", "float", "Y", "利润总额同比增长率(%)"), F("netprofit_yoy", "float", "Y", "归属母公司股东的净利润同比增长率(%)"), F("dt_netprofit_yoy", "float", "Y", "归属母公司股东的净利润-扣除非经常损益同比增长率(%)"), F("ocf_yoy", "float", "Y", "经营活动产生的现金流量净额同比增长率(%)"), F("roe_yoy", "float", "Y", "净资产收益率(摊薄)同比增长率(%)"), F("bps_yoy", "float", "Y", "每股净资产相对年初增长率(%)"), F("assets_yoy", "float", "Y", "资产总计相对年初增长率(%)"), F("eqt_yoy", "float", "Y", "归属母公司的股东权益相对年初增长率(%)"), F("tr_yoy", "float", "Y", "营业总收入同比增长率(%)"), F("or_yoy", "float", "Y", "营业收入同比增长率(%)"), F("q_gr_yoy", "float", "N", "营业总收入同比增长率(%)(单季度)"), F("q_gr_qoq", "float", "N", "营业总收入环比增长率(%)(单季度)"), F("q_sales_yoy", "float", "Y", "营业收入同比增长率(%)(单季度)"), F("q_sales_qoq", "float", "N", "营业收入环比增长率(%)(单季度)"), F("q_op_yoy", "float", "N", "营业利润同比增长率(%)(单季度)"), F("q_op_qoq", "float", "Y", "营业利润环比增长率(%)(单季度)"), F("q_profit_yoy", "float", "N", "净利润同比增长率(%)(单季度)"), F("q_profit_qoq", "float", "N", "净利润环比增长率(%)(单季度)"), F("q_netprofit_yoy", "float", "N", "归属母公司股东的净利润同比增长率(%)(单季度)"), F("q_netprofit_qoq", "float", "N", "归属母公司股东的净利润环比增长率(%)(单季度)"), F("equity_yoy", "float", "Y", "净资产同比增长率"), F("rd_exp", "float", "N", "研发投入合计"), F("update_flag", "str", "N", "更新标识") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fina_audit", "fina_audit", 80, "财务审计意见", "财务数据",
            "获取财务审计意见数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "股票代码"), F("ann_date", "str", "N", "公告日期"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期"), F("period", "str", "N", "报告期(每个季度最后一天的日期,比如20171231表示年报)") },
            new[] { F("ts_code", "str", "TS股票代码", "ts_code"), F("ann_date", "str", "公告日期", "ann_date"), F("end_date", "str", "报告期", "end_date"), F("audit_result", "str", "审计结果", "audit_result"), F("audit_fees", "float", "审计总费用（元）", "audit_fees"), F("audit_agency", "str", "会计事务所", "audit_agency"), F("audit_sign", "str", "签字会计师", "audit_sign") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fina_mainbz", "fina_mainbz", 81, "主营业务构成", "财务数据",
            "获取主营业务构成数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "股票代码"), F("period", "str", "N", "报告期(每个季度最后一天的日期,比如20171231表示年报)"), F("type", "str", "N", "类型：P-按产品 D-按地区 I-按行业 S-销售模式（请输入大写字母）"), F("start_date", "str", "N", "报告期开始日期"), F("end_date", "str", "N", "报告期结束日期") },
            new[] { F("ts_code", "str", "TS代码", "ts_code"), F("end_date", "str", "报告期", "end_date"), F("bz_item", "str", "主营业务来源", "bz_item"), F("bz_code", "str", "主营业务来源类型（P-按产品 D-按地区 I-按行业）", "bz_code"), F("bz_sales", "float", "主营业务收入(元)", "bz_sales"), F("bz_profit", "float", "主营业务利润(元)", "bz_profit"), F("bz_cost", "float", "主营业务成本(元)", "bz_cost"), F("curr_type", "str", "货币代码（CNY）", "curr_type"), F("update_flag", "str", "是否更新", "update_flag") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "disclosure_date", "disclosure_date", 162, "财报披露日期表", "财务数据",
            "获取财报披露日期表数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS股票代码"), F("end_date", "str", "N", "财报周期（每个季度最后一天的日期，比如20181231表示2018年年报，20180630表示中报)"), F("pre_date", "str", "N", "计划披露日期"), F("ann_date", "str", "N", "最新披露公告日"), F("actual_date", "str", "N", "实际披露日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("ann_date", "str", "Y", "最新披露公告日"), F("end_date", "str", "Y", "报告期"), F("pre_date", "str", "Y", "预计披露日期"), F("actual_date", "str", "Y", "实际披露日期"), F("modify_date", "str", "N", "披露日期修正记录") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_shock", "stk_shock", 451, "个股异常波动", "参考数据",
            "获取个股异常波动数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "股票代码（可以通过stock_basic获取）示例:000001.SZ"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式）示例:20260312"), F("start_date", "str", "N", "开始日期（YYYYMMDD格式）示例:20260312"), F("end_date", "str", "N", "结束日期（YYYYMMDD格式）示例:20260312") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "公告日期"), F("name", "str", "Y", "股票名称"), F("trade_market", "str", "Y", "交易所"), F("reason", "str", "Y", "异常说明"), F("period", "str", "Y", "异常期间") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_high_shock", "stk_high_shock", 452, "个股严重异常波动", "参考数据",
            "获取个股严重异常波动数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "股票代码（可以通过stock_basic获取）示例:000001.SZ"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式）示例:20260312"), F("start_date", "str", "N", "开始日期（YYYYMMDD格式）示例:20260312"), F("end_date", "str", "N", "结束日期（YYYYMMDD格式）示例:20260312") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "公告日期"), F("name", "str", "Y", "股票名称"), F("trade_market", "str", "Y", "交易所"), F("reason", "str", "Y", "异常说明"), F("period", "str", "Y", "异常期间") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_alert", "stk_alert", 453, "交易所重点提示证券", "参考数据",
            "获取交易所重点提示证券数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "股票代码（可以通过stock_basic获取）示例:000001.SZ"), F("trade_date", "str", "N", "交易所重点提示起始日期（YYYYMMDD格式）示例:20260312"), F("start_date", "str", "N", "开始日期（YYYYMMDD格式）示例:20260312"), F("end_date", "str", "N", "结束日期（YYYYMMDD格式）示例:20260312") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("start_date", "str", "Y", "交易所重点提示起始日期"), F("end_date", "str", "Y", "交易所重点提示参考截至日期"), F("type", "str", "Y", "提示类型") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "top10_holders", "top10_holders", 61, "前十大股东", "参考数据",
            "获取前十大股东数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "TS代码"), F("period", "str", "N", "报告期（YYYYMMDD格式，一般为每个季度最后一天）"), F("ann_date", "str", "N", "公告日期"), F("start_date", "str", "N", "报告期开始日期"), F("end_date", "str", "N", "报告期结束日期") },
            new[] { F("ts_code", "str", "TS股票代码", "ts_code"), F("ann_date", "str", "公告日期", "ann_date"), F("end_date", "str", "报告期", "end_date"), F("holder_name", "str", "股东名称", "holder_name"), F("hold_amount", "float", "持有数量（股）", "hold_amount"), F("hold_ratio", "float", "占总股本比例(%)", "hold_ratio"), F("hold_float_ratio", "float", "占流通股本比例(%)", "hold_float_ratio"), F("hold_change", "float", "持股变动", "hold_change"), F("holder_type", "str", "股东类型", "holder_type") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "top10_floatholders", "top10_floatholders", 62, "前十大流通股东", "参考数据",
            "获取前十大流通股东数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "TS代码"), F("period", "str", "N", "报告期（YYYYMMDD格式，一般为每个季度最后一天）"), F("ann_date", "str", "N", "公告日期"), F("start_date", "str", "N", "报告期开始日期"), F("end_date", "str", "N", "报告期结束日期") },
            new[] { F("ts_code", "str", "TS股票代码", "ts_code"), F("ann_date", "str", "公告日期", "ann_date"), F("end_date", "str", "报告期", "end_date"), F("holder_name", "str", "股东名称", "holder_name"), F("hold_amount", "float", "持有数量（股）", "hold_amount"), F("hold_ratio", "float", "占总股本比例(%)", "hold_ratio"), F("hold_float_ratio", "float", "占流通股本比例(%)", "hold_float_ratio"), F("hold_change", "float", "持股变动（0表示不变，空值表示 新进）", "hold_change"), F("holder_type", "str", "股东类型", "holder_type") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "pledge_stat", "pledge_stat", 110, "股权质押统计数据", "参考数据",
            "获取股权质押统计数据数据。", "1000 积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("end_date", "str", "N", "截止日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("end_date", "str", "Y", "截止日期"), F("pledge_count", "int", "Y", "质押次数"), F("unrest_pledge", "float", "Y", "无限售股质押数量（万）"), F("rest_pledge", "float", "Y", "限售股份质押数量（万）"), F("total_share", "float", "Y", "总股本（万股）"), F("pledge_ratio", "float", "Y", "质押比例（%）") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "pledge_detail", "pledge_detail", 111, "股权质押明细数据", "参考数据",
            "获取股权质押明细数据数据。", "1000 积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("ann_date", "str", "N", "公告日期"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("ann_date", "str", "Y", "公告日期"), F("holder_name", "str", "Y", "股东名称"), F("pledge_amount", "float", "Y", "质押数量（万股）"), F("start_date", "str", "Y", "质押开始日期"), F("end_date", "str", "Y", "质押结束日期"), F("is_release", "str", "Y", "是否已解押"), F("release_date", "str", "Y", "解押日期"), F("pledgor", "str", "Y", "质押方"), F("holding_amount", "float", "Y", "持股总数（万股）"), F("pledged_amount", "float", "Y", "质押总数（万股）"), F("p_total_ratio", "float", "Y", "本次质押占总股本比例"), F("h_total_ratio", "float", "Y", "持股总数占总股本比例"), F("is_buyback", "str", "Y", "是否回购（0否 1是）") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "repurchase", "repurchase", 124, "股票回购", "参考数据",
            "获取股票回购数据。", "2000积分",
            new[] { F("ann_date", "str", "N", "公告日期（任意填参数，如果都不填，单次默认返回2000条）"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("ann_date", "str", "Y", "公告日期"), F("end_date", "str", "Y", "截止日期"), F("proc", "str", "Y", "进度"), F("exp_date", "str", "Y", "过期日期"), F("vol", "float", "Y", "回购数量"), F("amount", "float", "Y", "回购金额"), F("high_limit", "float", "Y", "回购最高价"), F("low_limit", "float", "Y", "回购最低价") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "share_float", "share_float", 160, "限售股解禁", "参考数据",
            "获取限售股解禁数据。", "5000积分",
            new[] { F("ts_code", "str", "Y", "TS股票代码(ts_code和ann_date必填一项)"), F("ann_date", "str", "N", "公告日期（日期格式：YYYYMMDD，下同）"), F("float_date", "str", "N", "解禁日期"), F("start_date", "str", "N", "解禁开始日期"), F("end_date", "str", "N", "解禁结束日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("ann_date", "str", "Y", "公告日期"), F("float_date", "str", "Y", "解禁日期"), F("float_share", "float", "Y", "流通股份(股)"), F("float_ratio", "float", "Y", "流通股份占总股本比率(%)"), F("holder_name", "str", "Y", "股东名称"), F("share_type", "str", "Y", "股份类型") },
            "ts_code,ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "block_trade", "block_trade", 161, "大宗交易", "参考数据",
            "获取大宗交易数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码（股票代码和日期至少输入一个参数）"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("trade_date", "str", "Y", "交易日历"), F("price", "float", "Y", "成交价"), F("vol", "float", "Y", "成交量（万股）"), F("amount", "float", "Y", "成交金额（万元）"), F("buyer", "str", "Y", "买方营业部"), F("seller", "str", "Y", "卖方营业部") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_account", "stk_account", 164, "股票开户数据（停）", "参考数据",
            "获取股票开户数据（停）数据。", "600积分",
            new[] { F("date", "str", "N", "日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("date", "str", "Y", "统计周期"), F("weekly_new", "float", "Y", "本周新增（万）"), F("total", "float", "Y", "期末总账户数（万）"), F("weekly_hold", "float", "Y", "本周持仓账户数（万）"), F("weekly_trade", "float", "Y", "本周参与交易账户数（万）") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_holdernumber", "stk_holdernumber", 166, "股东人数", "参考数据",
            "获取股东人数数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS股票代码"), F("ann_date", "str", "N", "公告日期"), F("enddate", "str", "N", "截止日期"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期") },
            new[] { F("ts_code", "str", "Y", "TS股票代码"), F("ann_date", "str", "Y", "公告日期"), F("end_date", "str", "Y", "截止日期"), F("holder_num", "int", "Y", "股东户数") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_holdertrade", "stk_holdertrade", 175, "股东增减持", "参考数据",
            "获取股东增减持数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS股票代码"), F("ann_date", "str", "N", "公告日期"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期"), F("trade_type", "str", "N", "交易类型IN增持DE减持"), F("holder_type", "str", "N", "股东类型C公司P个人G高管") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("ann_date", "str", "Y", "公告日期"), F("holder_name", "str", "Y", "股东名称"), F("holder_type", "str", "Y", "股东类型G高管P个人C公司"), F("in_de", "str", "Y", "类型IN增持DE减持"), F("change_vol", "float", "Y", "变动数量"), F("change_ratio", "float", "Y", "占流通比例（%）"), F("after_share", "float", "Y", "变动后持股"), F("after_ratio", "float", "Y", "变动后占流通比例（%）"), F("avg_price", "float", "Y", "平均价格"), F("total_share", "float", "Y", "持股总数"), F("begin_date", "str", "N", "增减持开始日期"), F("close_date", "str", "N", "增减持结束日期"), F("cur_stage", "str", "N", "进程(预案)") },
            "ts_code,ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_seasoned", "stk_seasoned", 494, "股票增发", "参考数据",
            "获取股票增发数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS股票代码"), F("ann_date", "str", "N", "公告日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("ann_date", "str", "Y", "公告日期"), F("first_ann_date", "str", "Y", "首次发布公告日期"), F("proj_info_source", "str", "Y", "信息来源"), F("board_approval_dt", "str", "Y", "董事会审议通过并公告日期"), F("sh_approval_dt", "str", "Y", "股东大会决议公告日期"), F("sasac_approval_dt", "str", "Y", "国资委通过公告日"), F("csrc_approval_dt", "str", "Y", "证监会批准公告日"), F("fo_type", "str", "Y", "增发类别:公开;非公开"), F("fo_stock_type", "str", "Y", "增发A股类型"), F("cur_stage", "str", "Y", "进程:意向;董事会预案;监管审批;实施;终止"), F("valid_st_dt", "str", "Y", "预案有效期起始日期"), F("valid_end_dt", "str", "Y", "预案有效期截止日期"), F("plan_chg_type", "str", "Y", "方案变动类型 方案调整 增发变更 推迟 终止"), F("plan_chg_ann_dt", "str", "Y", "方案变动公告日期"), F("pricing_method", "str", "Y", "定价方式 估值定价 协商定价 市价参考 询价方式投 限价约束"), F("pricing_base_dt", "str", "Y", "定价基准日"), F("price_basis", "str", "Y", "价格制定依据"), F("fo_vol_high", "str", "Y", "预计发行量上限（股）"), F("fo_vol_low", "str", "Y", "预计发行量下限（股）"), F("fo_price_high", "float", "Y", "预计发行价上限（元）"), F("fo_price_low", "float", "Y", "预计发行价下限（元）"), F("fo_price_ratio", "float", "Y", "预计价格相对基准价格比例（%）"), F("fo_raise_total", "float", "Y", "预计募集资金总额（元）"), F("fo_purpose", "str", "Y", "增发目的"), F("fo_investor", "str", "Y", "预计发行对象"), F("sub_method", "str", "Y", "认购方式 纯现金 资产类 其他"), F("fo_price_act", "float", "Y", "发行价（元）"), F("fo_vol_act", "str", "Y", "发行量（股）"), F("fo_raise_total_act", "float", "Y", "募集资金总额（元）"), F("fo_raise_net_act", "float", "Y", "募集资金净额（元）"), F("fo_exp_total", "float", "Y", "发行费用总额（元）"), F("uw_fee", "float", "Y", "承销保荐费（元）"), F("fo_exp_audit", "float", "Y", "审计费（元）"), F("fo_exp_legal", "float", "Y", "律师费（元）"), F("fo_exp_inst", "float", "Y", "中介机构费（元）"), F("fo_exp_pub", "float", "Y", "上网发行费（元）"), F("fo_exp_reg", "float", "Y", "股票登记费（元）"), F("fo_exp_other", "float", "Y", "其他费用（元）"), F("fo_exp_per_share", "float", "Y", "每股发行费（元）"), F("issue_obj_type", "str", "Y", "发行对象类型 全体投资者 大股东及大股东关联方 机构投资者 自然人"), F("pe_issue", "float", "Y", "增发市盈率（按增发前总股本）"), F("pub_plac_qty", "str", "Y", "网上发行股数(股）"), F("onl_pch_vol", "str", "Y", "网上发行有效申购数量（股）"), F("onl_pch_num", "str", "Y", "网上发行有效申购户数（户）"), F("onl_pch_excess", "float", "Y", "网上发行超额认购倍数"), F("onl_winning_rate", "float", "Y", "网上发行中签率（%）"), F("inst_plac_qty", "str", "Y", "专业机构配售股数（股）"), F("inst_sub_eff_total", "str", "Y", "专业机构有效申购总量（股）"), F("inst_sub_eff_cnt", "str", "Y", "专业机构有效申购户数（户）"), F("inst_oversub_times", "float", "Y", "专业机构超额认购倍数（倍）"), F("a_inv_plac_qty", "str", "Y", "A类投资者配售股数（股）"), F("b_inv_plac_qty", "str", "Y", "B类投资者配售股数（股）"), F("old_sh_pre_plac_qty", "str", "Y", "老股东优先配售股数（股）"), F("old_sh_pre_plac_ratio", "float", "Y", "老股东优先配售比例 %"), F("clw_between_inst_pub", "str", "Y", "网上网下回拨股数(股)"), F("prospectus_pub_dt", "str", "Y", "募集说明书对外披露日期"), F("offer_intent_pub_dt", "str", "Y", "发行意向文件披露日期"), F("apply_date", "str", "Y", "申购日"), F("old_sh_pre_plac_dt", "str", "Y", "老股东优先配售日期"), F("onl_issue_date", "str", "Y", "网上发行日期"), F("uw_start_dt", "str", "Y", "承销期起始日"), F("uw_end_dt", "str", "Y", "承销期截止日"), F("uw_mode", "str", "Y", "承销方式 券商包销 非包销代销 上市公司自销"), F("new_share_list_dt", "str", "Y", "新增股份上市日期"), F("list_circ_qty", "str", "Y", "本次上市流通股数（股）"), F("right_reg_dt", "str", "Y", "股权登记日"), F("ex_right_dt", "str", "Y", "除权日"), F("update_flag", "str", "Y", "更新标识 默认为0 有更新时为1") },
            "ts_code,ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "report_rc", "report_rc", 292, "券商盈利预测数据", "特色数据",
            "获取券商盈利预测数据数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("report_date", "str", "N", "报告日期"), F("start_date", "str", "N", "报告开始日期"), F("end_date", "str", "N", "报告结束日期") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("report_date", "str", "Y", "研报日期"), F("report_title", "str", "Y", "报告标题"), F("report_type", "str", "Y", "报告类型"), F("classify", "str", "Y", "报告分类"), F("org_name", "str", "Y", "机构名称"), F("author_name", "str", "Y", "作者"), F("quarter", "str", "Y", "预测报告期"), F("op_rt", "float", "Y", "预测营业收入（万元）"), F("op_pr", "float", "Y", "预测营业利润（万元）"), F("tp", "float", "Y", "预测利润总额（万元）"), F("np", "float", "Y", "预测净利润（万元）"), F("eps", "float", "Y", "预测每股收益（元）"), F("pe", "float", "Y", "预测市盈率"), F("rd", "float", "Y", "预测股息率"), F("roe", "float", "Y", "预测净资产收益率"), F("ev_ebitda", "float", "Y", "预测EV/EBITDA"), F("rating", "str", "Y", "卖方评级"), F("max_price", "float", "Y", "预测最高目标价"), F("min_price", "float", "Y", "预测最低目标价"), F("imp_dg", "str", "N", "机构关注度"), F("create_time", "datetime", "N", "TS数据更新时间") },
            "ts_code,report_date", "report_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cyq_perf", "cyq_perf", 293, "每日筹码及胜率", "特色数据",
            "获取每日筹码及胜率数据。", "5000积分",
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("his_low", "float", "Y", "历史最低价"), F("his_high", "float", "Y", "历史最高价"), F("cost_5pct", "float", "Y", "5分位成本"), F("cost_15pct", "float", "Y", "15分位成本"), F("cost_50pct", "float", "Y", "50分位成本"), F("cost_85pct", "float", "Y", "85分位成本"), F("cost_95pct", "float", "Y", "95分位成本"), F("weight_avg", "float", "Y", "加权平均成本"), F("winner_rate", "float", "Y", "胜率") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cyq_chips", "cyq_chips", 294, "每日筹码分布", "特色数据",
            "获取每日筹码分布数据。", "5000积分",
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("price", "float", "Y", "成本价格"), F("percent", "float", "Y", "价格占比（%）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_nineturn", "stk_nineturn", 364, "神奇九转指标", "特色数据",
            "获取神奇九转指标数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期 （格式：YYYY-MM-DD HH:MM:SS)"), F("freq", "str", "N", "频率(日daily)"), F("start_date", "str", "N", "开始时间"), F("end_date", "str", "N", "结束时间") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_date", "datetime", "Y", "交易日期"), F("freq", "str", "Y", "频率(日daily)"), F("open", "float", "Y", "开盘价"), F("high", "float", "Y", "最高价"), F("low", "float", "Y", "最低价"), F("close", "float", "Y", "收盘价"), F("vol", "float", "Y", "成交量"), F("amount", "float", "Y", "成交额"), F("up_count", "float", "Y", "上九转计数"), F("down_count", "float", "Y", "下九转计数"), F("nine_up_turn", "str", "Y", "是否上九转)+9表示上九转"), F("nine_down_turn", "str", "Y", "是否下九转-9表示下九转") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_ah_comparison", "stk_ah_comparison", 399, "AH股比价", "特色数据",
            "获取AH股比价数据。", "5000积分",
            new[] { F("hk_code", "str", "N", "港股股票代码（xxxxx.HK)"), F("ts_code", "str", "N", "A股票代码(xxxxxx.SH/SZ/BJ)"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("hk_code", "str", "Y", "港股股票代码"), F("ts_code", "str", "Y", "A股股票代码"), F("trade_date", "str", "Y", "交易日期"), F("hk_name", "str", "Y", "港股股票名称"), F("hk_pct_chg", "float", "Y", "港股股票涨跌幅"), F("hk_close", "float", "Y", "港股股票收盘价"), F("name", "str", "Y", "A股股票名称"), F("close", "float", "Y", "A股股票收盘价"), F("pct_chg", "float", "Y", "A股股票涨跌幅"), F("ah_comparison", "float", "Y", "比价(A/H)"), F("ah_premium", "float", "Y", "溢价(A/H)%") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_surv", "stk_surv", 275, "机构调研数据", "特色数据",
            "获取机构调研数据数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "调研日期"), F("start_date", "str", "N", "调研开始日期"), F("end_date", "str", "N", "调研结束日期") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("surv_date", "str", "Y", "调研日期"), F("fund_visitors", "str", "Y", "机构参与人员"), F("rece_place", "str", "Y", "接待地点"), F("rece_mode", "str", "Y", "接待方式"), F("rece_org", "str", "Y", "接待的公司"), F("org_type", "str", "Y", "接待公司类型"), F("comp_rece", "str", "Y", "上市公司接待人员"), F("content", "None", "N", "调研内容") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "broker_recommend", "broker_recommend", 267, "券商月度金股", "特色数据",
            "获取券商月度金股数据。", "积分接口",
            new[] { F("month", "str", "Y", "月度（YYYYMM）") },
            new[] { F("month", "str", "Y", "月度"), F("broker", "str", "Y", "券商"), F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票简称") },
            "ts_code,month", "month",
            AlreadyExists: false),

        new TushareApiSpec(
            "margin", "margin", 58, "融资融券交易汇总", "两融及转融通",
            "获取融资融券交易汇总数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("exchange_id", "str", "N", "交易所代码（SSE上交所SZSE深交所BSE北交所）") },
            new[] { F("trade_date", "str", "交易日期", "trade_date"), F("exchange_id", "str", "交易所代码（SSE上交所SZSE深交所BSE北交所）", "exchange_id"), F("rzye", "float", "融资余额(元)", "rzye"), F("rzmre", "float", "融资买入额(元)", "rzmre"), F("rzche", "float", "融资偿还额(元)", "rzche"), F("rqye", "float", "融券余额(元)", "rqye"), F("rqmcl", "float", "融券卖出量(股,份,手)", "rqmcl"), F("rzrqye", "float", "融资融券余额(元)", "rzrqye"), F("rqyl", "float", "融券余量(股,份,手)", "rqyl") },
            "exchange_id,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "margin_detail", "margin_detail", 59, "融资融券交易明细", "两融及转融通",
            "获取融资融券交易明细数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD，下同）"), F("ts_code", "str", "N", "TS代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "交易日期", "trade_date"), F("ts_code", "str", "TS股票代码", "ts_code"), F("name", "str", "股票名称 （20190910后有数据）", "name"), F("rzye", "float", "融资余额(元)", "rzye"), F("rqye", "float", "融券余额(元)", "rqye"), F("rzmre", "float", "融资买入额(元)", "rzmre"), F("rqyl", "float", "融券余量（股）", "rqyl"), F("rzche", "float", "融资偿还额(元)", "rzche"), F("rqchl", "float", "融券偿还量(股)", "rqchl"), F("rqmcl", "float", "融券卖出量(股,份,手)", "rqmcl"), F("rzrqye", "float", "融资融券余额(元)", "rzrqye") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "margin_secs", "margin_secs", 326, "融资融券标的（盘前）", "两融及转融通",
            "获取融资融券标的（盘前）数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "标的代码"), F("trade_date", "str", "N", "交易日"), F("exchange", "str", "N", "交易所（SSE上交所 SZSE深交所 BSE北交所）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "标的代码"), F("name", "str", "Y", "标的名称"), F("exchange", "str", "Y", "交易所") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "slb_sec", "slb_sec", 332, "转融券交易汇总(停）", "两融及转融通",
            "获取转融券交易汇总(停）数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("ts_code", "str", "N", "股票代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("ope_inv", "float", "Y", "期初余量(万股)"), F("lent_qnt", "float", "Y", "转融券融出数量(万股)"), F("cls_inv", "float", "Y", "期末余量(万股)"), F("end_bal", "float", "Y", "期末余额(万元)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "slb_len", "slb_len", 331, "转融资交易汇总", "两融及转融通",
            "获取转融资交易汇总数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ob", "float", "Y", "期初余额(亿元)"), F("auc_amount", "float", "Y", "竞价成交金额(亿元)"), F("repo_amount", "float", "Y", "再借成交金额(亿元)"), F("repay_amount", "float", "Y", "偿还金额(亿元)"), F("cb", "float", "Y", "期末余额(亿元)") },
            "trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "slb_sec_detail", "slb_sec_detail", 333, "转融券交易明细(停）", "两融及转融通",
            "获取转融券交易明细(停）数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("ts_code", "str", "N", "股票代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("tenor", "str", "Y", "期 限(天)"), F("fee_rate", "float", "Y", "融出费率(%)"), F("lent_qnt", "float", "Y", "转融券融出数量(万股)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "slb_len_mm", "slb_len_mm", 334, "做市借券交易汇总(停）", "两融及转融通",
            "获取做市借券交易汇总(停）数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("ts_code", "str", "N", "股票代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("ope_inv", "float", "Y", "期初余量(万股)"), F("lent_qnt", "float", "Y", "融出数量(万股)"), F("cls_inv", "float", "Y", "期末余量(万股)"), F("end_bal", "float", "Y", "期末余额(万元)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "margin_mkt_d", "margin_mkt_d", 539, "融资融券市场每日统计", "两融及转融通",
            "获取融资融券市场每日统计数据。", "6000积分",
            new[] { F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("fin_balance", "float", "Y", "融资余额（亿）"), F("sec_balance", "float", "Y", "融券余额（亿）"), F("total_balance", "float", "Y", "融资融券余额（亿）"), F("balance_ratio", "float", "Y", "两融余额占A股流通市值比重(%)"), F("fin_buy_amt", "float", "Y", "融资买入额（亿）"), F("sec_sell_amt", "float", "Y", "融券卖出额（亿）"), F("total_trade_amt", "float", "Y", "融资融券交易额（亿）"), F("trade_amt_ratio", "float", "Y", "两融交易额占A股交易额比重（原值，小数）"), F("broker_num", "str", "Y", "证券公司数量（家）"), F("branch_num", "str", "Y", "营业部数量（家）"), F("individual_investor_num", "str", "Y", "个人投资者数量（万名）"), F("institution_investor_num", "str", "Y", "机构投资者数量（家）"), F("trading_investor_num", "str", "Y", "参与交易的投资者数量（名）"), F("debt_investor_num", "str", "Y", "有融资融券负债的投资者数量（名）"), F("collateral_sec_mcap", "float", "Y", "可充抵保证金证券市值（亿元）"), F("collateral_cash", "float", "Y", "担保资金（亿元）"), F("collateral_total", "float", "Y", "担保物总价值（亿元）"), F("maintenance_ratio", "float", "Y", "平均维持担保比例（原值，小数）") },
            "trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "margin_mkt_m", "margin_mkt_m", 540, "融资融券市场月度统计", "两融及转融通",
            "获取融资融券市场月度统计数据。", "6000积分",
            new[] { F("month", "str", "N", "月度（格式：YYYYMM）"), F("start_month", "str", "N", "起始月度（格式：YYYYMM）"), F("end_month", "str", "N", "结束月度（格式：YYYYMM）") },
            new[] { F("month", "str", "Y", "统计月份：YYYYMM"), F("tgt_sec_cnt", "str", "Y", "标的证券数量（只）"), F("rzmre", "float", "Y", "融资买入金额（亿元）"), F("rq_mre_amt", "float", "Y", "融券卖出金额（亿元）"), F("rzrq_mre_amt", "float", "Y", "融资融券交易金额（亿元）"), F("rzye", "float", "Y", "融资余额（亿元）"), F("rqye", "float", "Y", "融券余额（亿元）"), F("rzrqye", "float", "Y", "融资融券余额合计（亿元）"), F("broker_cnt", "str", "Y", "证券公司家数（家）"), F("dept_cnt", "str", "Y", "营业部数量（家）"), F("end_acct_cnt", "float", "Y", "期末账户数（户）"), F("new_acct_cnt", "float", "Y", "本期新开户数（户）"), F("margin_stk_val", "float", "Y", "可充抵保证金证券市值-股票（亿元）"), F("margin_bond_fund", "float", "Y", "可充抵保证金证券市值-债券基金及其他（亿元）"), F("margin_sec_val", "float", "Y", "可充抵保证金证券市值-小计（亿元）"), F("margin_cash", "float", "Y", "担保资金（亿元）"), F("margin_other_val", "float", "Y", "其他担保物价值（亿元）"), F("margin_total_val", "float", "Y", "担保物合计（亿元）"), F("avg_maint_ratio", "float", "Y", "全市场平均维持担保比例（%）") },
            "month", "month",
            AlreadyExists: false),

        new TushareApiSpec(
            "margin_coll", "margin_coll", 541, "融资融券担保券统计", "两融及转融通",
            "获取融资融券担保券统计数据。", "6000积分",
            new[] { F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD，下同）"), F("ts_code", "str", "Y", "股票代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "统计日期，YYYYMMDD"), F("ts_code", "str", "Y", "股票代码"), F("seq_no", "int", "Y", "序号"), F("name", "str", "Y", "股票名称"), F("pre_qty", "float", "Y", "上一交易日担保证券数量（万股）"), F("change_qty", "float", "Y", "当日担保证券数量变动（万股）"), F("qty", "float", "Y", "当日担保证券数量（万股）"), F("guar_mcap", "float", "Y", "担保证券市值（亿元）"), F("total_mcap", "float", "Y", "证券总市值（亿元）"), F("guar_ratio", "float", "Y", "担保证券市值占该证券总市值比重（%）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "moneyflow", "moneyflow", 170, "个股资金流向", "资金流向数据",
            "获取个股资金流向数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "股票代码 （股票和时间参数至少输入一个）"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("trade_date", "str", "Y", "交易日期"), F("buy_sm_vol", "int", "Y", "小单买入量（手）"), F("buy_sm_amount", "float", "Y", "小单买入金额（万元）"), F("sell_sm_vol", "int", "Y", "小单卖出量（手）"), F("sell_sm_amount", "float", "Y", "小单卖出金额（万元）"), F("buy_md_vol", "int", "Y", "中单买入量（手）"), F("buy_md_amount", "float", "Y", "中单买入金额（万元）"), F("sell_md_vol", "int", "Y", "中单卖出量（手）"), F("sell_md_amount", "float", "Y", "中单卖出金额（万元）"), F("buy_lg_vol", "int", "Y", "大单买入量（手）"), F("buy_lg_amount", "float", "Y", "大单买入金额（万元）"), F("sell_lg_vol", "int", "Y", "大单卖出量（手）"), F("sell_lg_amount", "float", "Y", "大单卖出金额（万元）"), F("buy_elg_vol", "int", "Y", "特大单买入量（手）"), F("buy_elg_amount", "float", "Y", "特大单买入金额（万元）"), F("sell_elg_vol", "int", "Y", "特大单卖出量（手）"), F("sell_elg_amount", "float", "Y", "特大单卖出金额（万元）"), F("net_mf_vol", "int", "Y", "净流入量（手）（北交所不提供该字段）"), F("net_mf_amount", "float", "Y", "净流入额（万元）（北交所不提供该字段）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "moneyflow_ths", "moneyflow_ths", 348, "个股资金流向（THS）", "资金流向数据",
            "获取个股资金流向（THS）数据。", "24 积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("pct_change", "float", "Y", "涨跌幅"), F("latest", "float", "Y", "最新价"), F("net_amount", "float", "Y", "资金净流入(万元)"), F("net_d5_amount", "float", "Y", "5日主力净额(万元)"), F("buy_lg_amount", "float", "Y", "今日大单净流入额(万元)"), F("buy_lg_amount_rate", "float", "Y", "今日大单净流入占比(%)"), F("buy_md_amount", "float", "Y", "今日中单净流入额(万元)"), F("buy_md_amount_rate", "float", "Y", "今日中单净流入占比(%)"), F("buy_sm_amount", "float", "Y", "今日小单净流入额(万元)"), F("buy_sm_amount_rate", "float", "Y", "今日小单净流入占比(%)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "moneyflow_dc", "moneyflow_dc", 349, "个股资金流向（DC）", "资金流向数据",
            "获取个股资金流向（DC）数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("pct_change", "float", "Y", "涨跌幅"), F("close", "float", "Y", "最新价"), F("net_amount", "float", "Y", "今日主力净流入额（万元）"), F("net_amount_rate", "float", "Y", "今日主力净流入净占比（%）"), F("buy_elg_amount", "float", "Y", "今日超大单净流入额（万元）"), F("buy_elg_amount_rate", "float", "Y", "今日超大单净流入占比（%）"), F("buy_lg_amount", "float", "Y", "今日大单净流入额（万元）"), F("buy_lg_amount_rate", "float", "Y", "今日大单净流入占比（%）"), F("buy_md_amount", "float", "Y", "今日中单净流入额（万元）"), F("buy_md_amount_rate", "float", "Y", "今日中单净流入占比（%）"), F("buy_sm_amount", "float", "Y", "今日小单净流入额（万元）"), F("buy_sm_amount_rate", "float", "Y", "今日小单净流入占比（%）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "moneyflow_cnt_ths", "moneyflow_cnt_ths", 371, "板块资金流向（THS)", "资金流向数据",
            "获取板块资金流向（THS)数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "板块代码"), F("trade_date", "str", "N", "交易日期(格式：YYYYMMDD，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "板块代码"), F("name", "str", "Y", "板块名称"), F("lead_stock", "str", "Y", "领涨股票名称"), F("close_price", "float", "Y", "最新价"), F("pct_change", "float", "Y", "行业涨跌幅"), F("industry_index", "float", "Y", "板块指数点位"), F("company_num", "int", "Y", "公司数量"), F("pct_change_stock", "float", "Y", "领涨股涨跌幅"), F("net_buy_amount", "float", "Y", "流入资金(亿元)"), F("net_sell_amount", "float", "Y", "流出资金(亿元)"), F("net_amount", "float", "Y", "净额(亿元)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "moneyflow_ind_ths", "moneyflow_ind_ths", 343, "行业资金流向（THS）", "资金流向数据",
            "获取行业资金流向（THS）数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "代码"), F("trade_date", "str", "N", "交易日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "板块代码"), F("industry", "str", "Y", "板块名称"), F("lead_stock", "str", "Y", "领涨股票名称"), F("close", "float", "Y", "收盘指数"), F("pct_change", "float", "Y", "指数涨跌幅"), F("company_num", "int", "Y", "公司数量"), F("pct_change_stock", "float", "Y", "领涨股涨跌幅"), F("close_price", "float", "Y", "领涨股最新价"), F("net_buy_amount", "float", "Y", "流入资金(亿元)"), F("net_sell_amount", "float", "Y", "流出资金(亿元)"), F("net_amount", "float", "Y", "净额(亿元)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "moneyflow_ind_dc", "moneyflow_ind_dc", 344, "板块资金流向（DC）", "资金流向数据",
            "获取板块资金流向（DC）数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("content_type", "str", "N", "资金类型(行业、概念、地域)") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("content_type", "str", "Y", "数据类型"), F("ts_code", "str", "Y", "DC板块代码（行业、概念、地域）"), F("name", "str", "Y", "板块名称"), F("pct_change", "float", "Y", "板块涨跌幅（%）"), F("close", "float", "Y", "板块最新指数"), F("net_amount", "float", "Y", "今日主力净流入 净额（元）"), F("net_amount_rate", "float", "Y", "今日主力净流入净占比%"), F("buy_elg_amount", "float", "Y", "今日超大单净流入 净额（元）"), F("buy_elg_amount_rate", "float", "Y", "今日超大单净流入 净占比%"), F("buy_lg_amount", "float", "Y", "今日大单净流入 净额（元）"), F("buy_lg_amount_rate", "float", "Y", "今日大单净流入 净占比%"), F("buy_md_amount", "float", "Y", "今日中单净流入 净额（元）"), F("buy_md_amount_rate", "float", "Y", "今日中单净流入 净占比%"), F("buy_sm_amount", "float", "Y", "今日小单净流入 净额（元）"), F("buy_sm_amount_rate", "float", "Y", "今日小单净流入 净占比%"), F("buy_sm_amount_stock", "str", "Y", "今日主力净流入最大股"), F("rank", "int", "Y", "序号") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "moneyflow_mkt_dc", "moneyflow_mkt_dc", 345, "大盘资金流向（DC）", "资金流向数据",
            "获取大盘资金流向（DC）数据。", "120积分",
            new[] { F("trade_date", "str", "N", "交易日期(YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("close_sh", "float", "Y", "上证收盘价（点）"), F("pct_change_sh", "float", "Y", "上证涨跌幅(%)"), F("close_sz", "float", "Y", "深证收盘价（点）"), F("pct_change_sz", "float", "Y", "深证涨跌幅(%)"), F("net_amount", "float", "Y", "今日主力净流入 净额（元）"), F("net_amount_rate", "float", "Y", "今日主力净流入净占比%"), F("buy_elg_amount", "float", "Y", "今日超大单净流入 净额（元）"), F("buy_elg_amount_rate", "float", "Y", "今日超大单净流入 净占比%"), F("buy_lg_amount", "float", "Y", "今日大单净流入 净额（元）"), F("buy_lg_amount_rate", "float", "Y", "今日大单净流入 净占比%"), F("buy_md_amount", "float", "Y", "今日中单净流入 净额（元）"), F("buy_md_amount_rate", "float", "Y", "今日中单净流入 净占比%"), F("buy_sm_amount", "float", "Y", "今日小单净流入 净额（元）"), F("buy_sm_amount_rate", "float", "Y", "今日小单净流入 净占比%") },
            "trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "top_list", "top_list", 106, "龙虎榜每日统计单", "打板专题数据",
            "获取龙虎榜每日统计单数据。", "2000积分",
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "N", "股票代码") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "TS代码"), F("name", "str", "Y", "名称"), F("close", "float", "Y", "收盘价"), F("pct_change", "float", "Y", "涨跌幅（%）"), F("turnover_rate", "float", "Y", "换手率（%）"), F("amount", "float", "Y", "总成交额（元）"), F("l_sell", "float", "Y", "龙虎榜卖出额（元）"), F("l_buy", "float", "Y", "龙虎榜买入额（元）"), F("l_amount", "float", "Y", "龙虎榜成交额（元）"), F("net_amount", "float", "Y", "龙虎榜净买入额（元）"), F("net_rate", "float", "Y", "龙虎榜净买额占比（%）"), F("amount_rate", "float", "Y", "龙虎榜成交额占比（%）"), F("float_values", "float", "Y", "当日流通市值（元）"), F("reason", "str", "Y", "上榜理由") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "top_inst", "top_inst", 107, "龙虎榜机构交易单", "打板专题数据",
            "获取龙虎榜机构交易单数据。", "5000积分",
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "N", "TS代码") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "TS代码"), F("exalter", "str", "Y", "营业部名称"), F("side", "str", "Y", "买卖类型0：买入金额最大的前5名， 1：卖出金额最大的前5名"), F("buy", "float", "Y", "买入额（元）"), F("buy_rate", "float", "Y", "买入占总成交比例（%）"), F("sell", "float", "Y", "卖出额（元）"), F("sell_rate", "float", "Y", "卖出占总成交比例（%）"), F("net_buy", "float", "Y", "净成交额（元）"), F("reason", "str", "Y", "上榜理由") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "limit_list_ths", "limit_list_ths", 355, "THS涨跌停榜单", "打板专题数据",
            "获取THS涨跌停榜单数据。", "8000积分",
            new[] { F("trade_date", "str", "N", "交易日期"), F("ts_code", "str", "N", "股票代码"), F("limit_type", "str", "N", "涨停池、连扳池、冲刺涨停、炸板池、跌停池，默认：涨停池"), F("market", "str", "N", "HS-沪深主板 GEM-创业板 STAR-科创板"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "股票代码"), F("name", "str", "Y", "股票名称"), F("price", "float", "Y", "收盘价(元)"), F("pct_chg", "float", "Y", "涨跌幅%"), F("open_num", "int", "Y", "打开次数"), F("lu_desc", "str", "Y", "涨停原因"), F("limit_type", "str", "Y", "板单类别"), F("tag", "str", "Y", "涨停标签"), F("status", "str", "Y", "涨停状态（N连板、一字板）"), F("first_lu_time", "str", "N", "首次涨停时间"), F("last_lu_time", "str", "N", "最后涨停时间"), F("first_ld_time", "str", "N", "首次跌停时间"), F("last_ld_time", "str", "N", "最后跌停时间"), F("limit_order", "float", "Y", "封单量(元|个)"), F("limit_amount", "float", "Y", "封单额(元|个)"), F("turnover_rate", "float", "Y", "换手率%"), F("free_float", "float", "Y", "实际流通(元|个)"), F("lu_limit_order", "float", "Y", "最大封单(元|个)"), F("limit_up_suc_rate", "float", "Y", "近一年涨停封板率"), F("turnover", "float", "Y", "成交额"), F("rise_rate", "float", "N", "涨速"), F("sum_float", "float", "N", "总市值（亿元）"), F("market_type", "str", "Y", "股票类型：HS沪深主板、GEM创业板、STAR科创板") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "limit_list_d", "limit_list_d", 298, "涨跌停和炸板数据", "打板专题数据",
            "获取涨跌停和炸板数据数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期"), F("ts_code", "str", "N", "股票代码"), F("limit_type", "str", "N", "涨跌停类型（U涨停D跌停Z炸板）"), F("exchange", "str", "N", "交易所（SH上交所SZ深交所BJ北交所）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "股票代码"), F("industry", "str", "Y", "所属行业"), F("name", "str", "Y", "股票名称"), F("close", "float", "Y", "收盘价"), F("pct_chg", "float", "Y", "涨跌幅（%）"), F("amount", "float", "Y", "成交额（元）"), F("limit_amount", "float", "Y", "板上成交金额(元，成交价格为该股票跌停价的所有成交额的总和，涨停无此数据)"), F("float_mv", "float", "Y", "流通市值(元）"), F("total_mv", "float", "Y", "总市值（元）"), F("turnover_ratio", "float", "Y", "换手率(%)"), F("fd_amount", "float", "Y", "封单金额（元，以涨停价买入挂单的资金总量）"), F("first_time", "str", "Y", "首次封板时间（跌停无此数据-个股第一次触及涨停的时间）"), F("last_time", "str", "Y", "最后封板时间（个股最后一次触及涨跌停的时间）"), F("open_times", "int", "Y", "炸板次数(跌停为开板次数)"), F("up_stat", "str", "Y", "涨停统计（N/T T天有N次涨停）"), F("limit_times", "int", "Y", "连板数（个股连续封板数量）"), F("limit", "str", "Y", "D跌停U涨停Z炸板") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "limit_step", "limit_step", 356, "涨停股票连板天梯", "打板专题数据",
            "获取涨停股票连板天梯数据。", "8000积分",
            new[] { F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD，下同）"), F("ts_code", "str", "N", "股票代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("nums", "str", "N", "连板次数，支持多个输入，例如nums='2,3'") },
            new[] { F("ts_code", "str", "Y", "代码"), F("name", "str", "Y", "名称"), F("trade_date", "str", "Y", "交易日期"), F("nums", "str", "Y", "连板次数") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "limit_cpt_list", "limit_cpt_list", 357, "涨停最强板块统计", "打板专题数据",
            "获取涨停最强板块统计数据。", "8000积分",
            new[] { F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD，下同）"), F("ts_code", "str", "N", "板块代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "板块代码"), F("name", "str", "Y", "板块名称"), F("trade_date", "str", "Y", "交易日期"), F("days", "int", "Y", "上榜天数"), F("up_stat", "str", "Y", "连板高度"), F("cons_nums", "int", "Y", "连板家数"), F("up_nums", "int", "Y", "涨停家数"), F("pct_chg", "float", "Y", "涨跌幅%"), F("rank", "str", "Y", "板块热点排名") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "ths_index", "ths_index", 259, "THS概念板块分类", "打板专题数据",
            "获取THS概念板块分类数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "指数代码"), F("exchange", "str", "N", "市场类型A-a股 HK-港股 US-美股"), F("type", "str", "N", "指数类型 N-概念指数 I-行业指数 R-地域指数 S-特色指数 ST-风格指数 TH-主题指数 BB-宽基指数") },
            new[] { F("ts_code", "str", "Y", "代码"), F("name", "str", "Y", "名称"), F("count", "int", "Y", "成分个数"), F("exchange", "str", "Y", "交易所"), F("list_date", "str", "Y", "上市日期"), F("type", "str", "Y", "N概念指数S特色指数") },
            "ts_code,exchange", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "ths_daily", "ths_daily", 260, "THS概念板块行情", "打板专题数据",
            "获取THS概念板块行情数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "板块指数代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS指数代码"), F("trade_date", "str", "Y", "交易日"), F("close", "float", "Y", "收盘点位"), F("open", "float", "Y", "开盘点位"), F("high", "float", "Y", "最高点位"), F("low", "float", "Y", "最低点位"), F("pre_close", "float", "Y", "昨日收盘点"), F("avg_price", "float", "Y", "平均价"), F("change", "float", "Y", "涨跌点位"), F("pct_change", "float", "Y", "涨跌幅"), F("vol", "float", "Y", "成交量（手）"), F("turnover_rate", "float", "Y", "换手率（%）"), F("total_mv", "float", "N", "总市值（元）"), F("float_mv", "float", "N", "流通市值（元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "ths_member", "ths_member", 261, "THS概念板块成分", "打板专题数据",
            "获取THS概念板块成分数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "板块指数代码"), F("con_code", "str", "N", "股票代码") },
            new[] { F("ts_code", "str", "Y", "指数代码"), F("con_code", "str", "Y", "股票代码"), F("con_name", "str", "Y", "股票名称"), F("weight", "float", "N", "权重(暂无)"), F("in_date", "str", "N", "纳入日期(暂无)"), F("out_date", "str", "N", "剔除日期(暂无)"), F("is_new", "str", "N", "是否最新Y是N否") },
            "ts_code,con_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "dc_index", "dc_index", 362, "DC概念板块分类", "打板专题数据",
            "获取DC概念板块分类数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "指数代码（支持多个代码同时输入，用逗号分隔）"), F("name", "str", "N", "板块名称（例如：人形机器人）"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("idx_type", "str", "Y", "板块类型(行业板块、概念板块、地域板块)") },
            new[] { F("ts_code", "str", "Y", "概念代码"), F("trade_date", "str", "Y", "交易日期"), F("name", "str", "Y", "概念名称"), F("leading", "str", "Y", "领涨股票名称"), F("leading_code", "str", "Y", "领涨股票代码"), F("pct_change", "float", "Y", "涨跌幅"), F("leading_pct", "float", "Y", "领涨股票涨跌幅"), F("total_mv", "float", "Y", "总市值（万元）"), F("turnover_rate", "float", "Y", "换手率"), F("up_num", "int", "Y", "上涨家数"), F("down_num", "int", "Y", "下降家数"), F("idx_type", "str", "Y", "板块类型(行业板块、概念板块、地域板块)"), F("level", "str", "Y", "行业层级") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "dc_member", "dc_member", 363, "DC概念板块成分", "打板专题数据",
            "获取DC概念板块成分数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "板块指数代码"), F("con_code", "str", "N", "成分股票代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式）"), F("start_date", "str", "N", "开始日期（YYYYMMDD格式）"), F("end_date", "str", "N", "结束日期（YYYYMMDD格式）") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "概念代码"), F("con_code", "str", "Y", "成分代码"), F("name", "str", "Y", "成分股名称") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "dc_daily", "dc_daily", 382, "DC概念板块行情", "打板专题数据",
            "获取DC概念板块行情数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "板块代码（格式：xxxxx.DC)"), F("trade_date", "str", "N", "交易日期(格式：YYYYMMDD下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("idx_type", "str", "N", "板块类型： 概念板块、行业板块、地域板块") },
            new[] { F("ts_code", "str", "Y", "板块代码"), F("trade_date", "str", "Y", "交易日"), F("close", "float", "Y", "收盘点位"), F("open", "float", "Y", "开盘点位"), F("high", "float", "Y", "最高点位"), F("low", "float", "Y", "最低点位"), F("change", "float", "Y", "涨跌点位"), F("pct_change", "float", "Y", "涨跌幅"), F("vol", "float", "Y", "成交量(股)"), F("amount", "float", "Y", "成交额(元)"), F("swing", "float", "Y", "振幅"), F("turnover_rate", "float", "Y", "换手率"), F("category", "str", "Y", "分类板块") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "hm_list", "hm_list", 311, "市场游资最全名录", "打板专题数据",
            "获取市场游资最全名录数据。", "500积分",
            new[] { F("name", "str", "N", "游资名称") },
            new[] { F("name", "str", "Y", "游资名称"), F("desc", "str", "Y", "说明"), F("orgs", "None", "Y", "关联机构") },
            "name,desc", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "hm_detail", "hm_detail", 312, "游资交易每日明细", "打板专题数据",
            "获取游资交易每日明细数据。", "10000积分",
            new[] { F("trade_date", "str", "N", "交易日期(YYYYMMDD)"), F("ts_code", "str", "N", "股票代码"), F("hm_name", "str", "N", "游资名称"), F("start_date", "str", "N", "开始日期(YYYYMMDD)"), F("end_date", "str", "N", "结束日期(YYYYMMDD)") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "股票代码"), F("ts_name", "str", "Y", "股票名称"), F("buy_amount", "float", "Y", "买入金额（元）"), F("sell_amount", "float", "Y", "卖出金额（元）"), F("net_amount", "float", "Y", "净买卖（元）"), F("hm_name", "str", "Y", "游资名称"), F("hm_orgs", "str", "Y", "关联机构（一般为营业部或机构专用）"), F("tag", "str", "N", "标签") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "ths_hot", "ths_hot", 320, "THS热榜", "打板专题数据",
            "获取THS热榜数据。", "6000积分",
            new[] { F("trade_date", "str", "N", "交易日期"), F("ts_code", "str", "N", "TS代码"), F("market", "str", "N", "热榜类型(热股、ETF、可转债、行业板块、概念板块、期货、港股、热基、美股)"), F("is_new", "str", "N", "是否最新（默认Y，如果为N则为盘中和盘后阶段采集，具体时间可参考rank_time字段，状态N每2小时更新一次，状态Y更新时间为22：30）") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("data_type", "str", "Y", "数据类型"), F("ts_code", "str", "Y", "股票代码"), F("ts_name", "str", "Y", "股票名称"), F("rank", "int", "Y", "排行"), F("pct_change", "float", "Y", "涨跌幅%"), F("current_price", "float", "Y", "当前价格"), F("concept", "str", "Y", "标签"), F("rank_reason", "str", "Y", "上榜解读"), F("hot", "float", "Y", "热度值"), F("rank_time", "str", "Y", "排行榜获取时间") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "dc_hot", "dc_hot", 321, "DC热榜", "打板专题数据",
            "获取DC热榜数据。", "8000积分",
            new[] { F("trade_date", "str", "N", "交易日期"), F("ts_code", "str", "N", "TS代码"), F("market", "str", "N", "类型(A股市场、ETF基金、港股市场、美股市场)"), F("hot_type", "str", "N", "热点类型(人气榜、飙升榜)"), F("is_new", "str", "N", "是否最新（默认Y，如果为N则为盘中和盘后阶段采集，具体时间可参考rank_time字段，状态N每2小时更新一次，状态Y更新时间为22：30）") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("data_type", "str", "Y", "数据类型"), F("ts_code", "str", "Y", "股票代码"), F("ts_name", "str", "Y", "股票名称"), F("rank", "int", "Y", "排行或者热度"), F("pct_change", "float", "Y", "涨跌幅%"), F("current_price", "float", "Y", "当前价"), F("rank_time", "str", "Y", "排行榜获取时间") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "tdx_index", "tdx_index", 376, "TDX概念板块分类", "打板专题数据",
            "获取TDX概念板块分类数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "板块代码：xxxxxx.TDX"), F("trade_date", "str", "N", "交易日期(格式：YYYYMMDD）"), F("idx_type", "str", "N", "板块类型：概念板块、行业板块、风格板块、地区板块") },
            new[] { F("ts_code", "str", "Y", "板块代码"), F("trade_date", "str", "Y", "交易日期"), F("name", "str", "Y", "板块名称"), F("idx_type", "str", "Y", "板块类型"), F("idx_count", "int", "Y", "成分个数"), F("total_share", "float", "Y", "总股本(亿)"), F("float_share", "float", "Y", "流通股(亿)"), F("total_mv", "float", "Y", "总市值(亿)"), F("float_mv", "float", "Y", "流通市值(亿)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "tdx_member", "tdx_member", 377, "TDX概念板块成分", "打板专题数据",
            "获取TDX概念板块成分数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "板块代码：xxxxxx.TDX"), F("con_code", "str", "N", "成分股票代码"), F("trade_date", "str", "N", "交易日期：（YYYYMMDD格式）"), F("start_date", "str", "N", "开始日期：（YYYYMMDD格式）"), F("end_date", "str", "N", "结束日期：（YYYYMMDD格式）") },
            new[] { F("ts_code", "str", "Y", "板块代码"), F("trade_date", "str", "Y", "交易日期"), F("con_code", "str", "Y", "成分股票代码"), F("con_name", "str", "Y", "成分股票名称") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "tdx_daily", "tdx_daily", 378, "TDX概念板块行情", "打板专题数据",
            "获取TDX概念板块行情数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "板块代码：xxxxxx.TDX"), F("trade_date", "str", "N", "交易日期，格式YYYYMMDD,下同"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "板块代码"), F("trade_date", "str", "Y", "交易日期"), F("close", "float", "Y", "收盘点位"), F("open", "float", "Y", "开盘点位"), F("high", "float", "Y", "最高点位"), F("low", "float", "Y", "最低点位"), F("pre_close", "float", "Y", "昨日收盘点"), F("change", "float", "Y", "涨跌点位"), F("pct_change", "float", "Y", "涨跌幅%"), F("vol", "float", "Y", "成交量（手）"), F("amount", "float", "Y", "成交额（万元）, 对于期货指数，该字段存储持仓量"), F("rise", "str", "Y", "收盘涨速%"), F("vol_ratio", "float", "Y", "量比"), F("turnover_rate", "float", "Y", "换手%"), F("swing", "float", "Y", "振幅%"), F("up_num", "int", "Y", "上涨家数"), F("down_num", "int", "Y", "下跌家数"), F("limit_up_num", "int", "Y", "涨停家数"), F("limit_down_num", "int", "Y", "跌停家数"), F("lu_days", "int", "Y", "连涨天数"), F("mtd", "float", "Y", "月初至今%"), F("ytd", "float", "Y", "年初至今%"), F("pe", "str", "Y", "市盈率"), F("pb", "str", "Y", "市净率"), F("float_mv", "float", "Y", "流通市值(亿)"), F("ab_total_mv", "float", "Y", "AB股总市值（亿）"), F("float_share", "float", "Y", "流通股(亿)"), F("total_share", "float", "Y", "总股本(亿)"), F("bm_buy_net", "float", "Y", "主买净额(元)"), F("bm_buy_ratio", "float", "Y", "主买占比%"), F("bm_net", "float", "Y", "主力净额"), F("bm_ratio", "float", "Y", "主力占比%") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "kpl_list", "kpl_list", 347, "榜单数据（KP）", "打板专题数据",
            "获取榜单数据（KP）数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期"), F("tag", "str", "N", "板单类型（涨停/炸板/跌停/自然涨停/竞价，默认为涨停)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "代码"), F("name", "str", "Y", "名称"), F("trade_date", "str", "Y", "交易时间"), F("lu_time", "str", "Y", "涨停时间"), F("ld_time", "str", "Y", "跌停时间"), F("open_time", "str", "Y", "开板时间"), F("last_time", "str", "Y", "最后涨停时间"), F("lu_desc", "str", "Y", "涨停原因"), F("tag", "str", "Y", "标签"), F("theme", "str", "Y", "板块"), F("net_change", "float", "Y", "主力净额(元)"), F("bid_amount", "float", "Y", "竞价成交额(元)"), F("status", "str", "Y", "状态（N连板）"), F("bid_change", "float", "Y", "竞价净额"), F("bid_turnover", "float", "Y", "竞价换手%"), F("lu_bid_vol", "float", "Y", "涨停委买额"), F("pct_chg", "float", "Y", "涨跌幅%"), F("bid_pct_chg", "float", "Y", "竞价涨幅%"), F("rt_pct_chg", "float", "Y", "实时涨幅%"), F("limit_order", "float", "Y", "封单"), F("amount", "float", "Y", "成交额"), F("turnover_rate", "float", "Y", "换手率%"), F("free_float", "float", "Y", "实际流通"), F("lu_limit_order", "float", "Y", "最大封单") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "kpl_concept_cons", "kpl_concept_cons", 351, "题材成分（KP）", "打板专题数据",
            "获取题材成分（KP）数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD格式）"), F("ts_code", "str", "N", "题材代码（xxxxxx.KP格式）"), F("con_code", "str", "N", "成分代码（xxxxxx.SH格式）") },
            new[] { F("ts_code", "str", "Y", "题材ID"), F("name", "str", "Y", "题材名称"), F("con_name", "str", "Y", "股票名称"), F("con_code", "str", "Y", "股票代码"), F("trade_date", "str", "Y", "交易日期"), F("desc", "str", "Y", "描述"), F("hot_num", "int", "Y", "人气值") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "etf_basic", "etf_basic", 385, "ETF基本信息", "ETF专题",
            "获取ETF基本信息数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "ETF代码（带.SZ/.SH后缀的6位数字，如：159526.SZ）"), F("index_code", "str", "N", "跟踪指数代码"), F("list_date", "str", "N", "上市日期（格式：YYYYMMDD）"), F("list_status", "str", "N", "上市状态（L上市 D退市 P待上市）"), F("exchange", "str", "N", "交易所（SH上交所 SZ深交所）"), F("mgr", "str", "N", "管理人（简称，e.g.华夏基金)") },
            new[] { F("ts_code", "str", "Y", "基金交易代码"), F("csname", "str", "Y", "ETF中文简称"), F("extname", "str", "Y", "ETF扩位简称(对应交易所简称)"), F("cname", "str", "Y", "基金中文全称"), F("index_code", "str", "Y", "ETF基准指数代码"), F("index_name", "str", "Y", "ETF基准指数中文全称"), F("setup_date", "str", "Y", "设立日期（格式：YYYYMMDD）"), F("list_date", "str", "Y", "上市日期（格式：YYYYMMDD）"), F("list_status", "str", "Y", "存续状态（L上市 D退市 P待上市）"), F("exchange", "str", "Y", "交易所（上交所SH 深交所SZ）"), F("mgr_name", "str", "Y", "基金管理人简称"), F("custod_name", "str", "Y", "基金托管人名称"), F("mgt_fee", "float", "Y", "基金管理人收取的费用"), F("etf_type", "str", "Y", "基金投资通道类型（境内、QDII）"), F("etflof", "str", "N", "ETF或LOF型基金") },
            "ts_code,index_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "etf_index", "etf_index", 386, "ETF跟踪指数", "ETF专题",
            "获取ETF跟踪指数数据。", "8000积分",
            new[] { F("ts_code", "str", "N", "指数代码"), F("pub_date", "str", "N", "发布日期（格式：YYYYMMDD）"), F("base_date", "str", "N", "指数基期（格式：YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "指数代码"), F("indx_name", "str", "Y", "指数全称"), F("indx_csname", "str", "Y", "指数简称"), F("pub_party_name", "str", "Y", "指数发布机构"), F("pub_date", "str", "Y", "指数发布日期"), F("base_date", "str", "Y", "指数基日"), F("bp", "float", "Y", "指数基点(点)"), F("adj_circle", "str", "Y", "指数成份证券调整周期") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_daily", "fund_daily", 127, "ETF日线行情", "ETF专题",
            "获取ETF日线行情数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "基金代码"), F("trade_date", "str", "N", "交易日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("trade_date", "str", "Y", "交易日期"), F("open", "float", "Y", "开盘价(元)"), F("high", "float", "Y", "最高价(元)"), F("low", "float", "Y", "最低价(元)"), F("close", "float", "Y", "收盘价(元)"), F("pre_close", "float", "Y", "昨收盘价(元)"), F("change", "float", "Y", "涨跌额(元)"), F("pct_chg", "float", "Y", "涨跌幅(%)"), F("vol", "float", "Y", "成交量(手)"), F("amount", "float", "Y", "成交额(千元)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_adj", "fund_adj", 199, "ETF复权因子", "ETF专题",
            "获取ETF复权因子数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS基金代码（支持多只基金输入）"), F("trade_date", "str", "N", "交易日期（格式：yyyymmdd，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("offset", "str", "N", "开始行数"), F("limit", "str", "N", "最大行数") },
            new[] { F("ts_code", "str", "Y", "ts基金代码"), F("trade_date", "str", "Y", "交易日期"), F("adj_factor", "float", "Y", "复权因子") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "etf_limit", "etf_limit", 491, "ETF每日涨跌停价格", "ETF专题",
            "获取ETF每日涨跌停价格数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "合约代码"), F("pre_close", "float", "N", "昨日收盘价"), F("up_limit", "float", "Y", "涨停价"), F("down_limit", "float", "Y", "跌停价"), F("asset_type", "str", "N", "类型 ETF"), F("exchange", "str", "N", "交易所：SSE/SZSE") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_factor_pro", "fund_factor_pro", 359, "技术面因子(专业版)", "ETF专题",
            "获取技术面因子(专业版)数据。", "8000积分",
            new[] { F("ts_code", "str", "N", "基金代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("trade_date", "str", "N", "交易日期") },
            new[] { F("ts_code", "str", "N", "基金代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("trade_date", "str", "N", "交易日期") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "etf_share_size", "etf_share_size", 408, "ETF份额规模", "ETF专题",
            "获取ETF份额规模数据。", "8000积分",
            new[] { F("ts_code", "str", "N", "基金代码 （可从ETF基础信息接口提取）"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("exchange", "str", "N", "交易所（SSE上交所 SZSE深交所）") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "ETF代码"), F("etf_name", "str", "Y", "基金名称"), F("total_share", "float", "Y", "总份额（万份）"), F("total_size", "float", "Y", "总规模（万元）"), F("nav", "float", "N", "基金份额净值(元)"), F("close", "float", "N", "收盘价（元）"), F("exchange", "str", "Y", "交易所（SSE上交所 SZSE深交所 BSE北交所）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "etf_sh_cons", "etf_sh_cons", 471, "每日篮子组合(沪市PCF）", "ETF专题",
            "获取每日篮子组合(沪市PCF）数据。", "8000积分",
            new[] { F("ts_code", "str", "N", "板块代码"), F("trade_date", "str", "N", "交易日期(YYYYMMDD)"), F("con_code", "str", "N", "成分股票代码"), F("start_date", "str", "N", "开始日期(YYYYMMDD)"), F("end_date", "str", "N", "结束日期(YYYYMMDD)") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "ETF代码"), F("con_code", "str", "Y", "成分代码"), F("con_name", "str", "Y", "成分名称"), F("qty", "int", "Y", "股票数量(股)"), F("sub_flag", "str", "Y", "现金替代标志：允许;必须"), F("cpr", "float", "Y", "申购现金替代溢价比率（%）"), F("rdr", "float", "Y", "赎回现金替代折价比率（%）"), F("sca", "float", "Y", "替代金额(人民币元)"), F("exchange", "str", "Y", "交易所代码 HK港交所 SH上交所 SZ深交所 OTH其他 BJ北交所 IB银行间 SGEX上海黄金交易所") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "etf_sz_cons", "etf_sz_cons", 472, "每日篮子组合(深市PCF）", "ETF专题",
            "获取每日篮子组合(深市PCF）数据。", "8000积分",
            new[] { F("ts_code", "str", "N", "板块代码"), F("trade_date", "str", "N", "交易日期(YYYYMMDD)"), F("con_code", "str", "N", "成分股票代码"), F("start_date", "str", "N", "开始日期(YYYYMMDD)"), F("end_date", "str", "N", "结束日期(YYYYMMDD)") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "ETF代码"), F("con_code", "str", "Y", "成分代码"), F("con_name", "str", "Y", "成分名称"), F("qty", "int", "Y", "股票数量(股)"), F("sub_flag", "str", "Y", "现金替代标志：允许;必须"), F("cpr", "float", "Y", "申购现金替代保证金率（%）"), F("rdr", "float", "Y", "赎回现金替代保证金率（%）"), F("sub_cc", "float", "Y", "申购替代金额(人民币元)"), F("red_cc", "float", "Y", "赎回替代金额(人民币元)"), F("exchange", "str", "Y", "交易所代码  HK港交所 SH上交所 SZ深交所 OTH其他 BJ北交所 IB银行间 SGEX上海黄金交易所") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "etf_bs_sh_detail", "etf_bs_sh_detail", 535, "ETF申赎清单明细(沪市)", "ETF专题",
            "获取ETF申赎清单明细(沪市)数据。", "8000积分",
            new[] { F("trade_date", "str", "N", "交易日日期（格式：YYYYMMDD）"), F("ts_code", "str", "N", "ETF代码"), F("start_date", "str", "N", "开始交易日（格式：YYYYMMDD）"), F("end_date", "str", "N", "结束交易日（格式：YYYYMMDD）") },
            new[] { F("ann_date", "str", "Y", "披露日期（格式：YYYYMMDD）"), F("trade_date", "str", "Y", "交易日日期（格式：YYYYMMDD）"), F("ts_code", "str", "Y", "ETF代码"), F("etf_name", "str", "Y", "基金名称"), F("comp_name", "str", "Y", "基金管理公司名称"), F("pre_cash_component", "str", "Y", "现金差额(元)"), F("navpercu", "str", "Y", "最小申购、赎回单位净值(元)"), F("nav", "float", "Y", "基金份额净值(元)"), F("estimated_cash_component", "float", "Y", "预估现金差额"), F("max_cash_ratio", "float", "Y", "现金替代比例上限(%)"), F("creation_limit", "str", "Y", "申购上限"), F("redemption_limit", "str", "Y", "赎回上限"), F("publish_iopv", "str", "Y", "是否需要公布IOPV"), F("creation_redemption_unit", "int", "Y", "最小申购、赎回单位(份)"), F("creation_redemption", "str", "Y", "申购赎回的允许情况"), F("etf_class", "str", "Y", "ETF分类：01沪市单市场股票ETF、02债券ETF、03跨市场股票ETF、05货币ETF、06黄金ETF、08沪港深ETF、09科创板ETF、31科创创业ETF、32科创债ETF、33港股通ETF、37其他债券/可转债ETF") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "etf_bs_sz_detail", "etf_bs_sz_detail", 536, "ETF申赎清单明细(深市)", "ETF专题",
            "获取ETF申赎清单明细(深市)数据。", "8000积分",
            new[] { F("trade_date", "str", "N", "交易日日期（格式：YYYYMMDD）"), F("ts_code", "str", "N", "ETF代码"), F("start_date", "str", "N", "开始交易日（格式：YYYYMMDD）"), F("end_date", "str", "N", "结束交易日（格式：YYYYMMDD）") },
            new[] { F("ann_date", "str", "Y", "披露日期（格式：YYYYMMDD）"), F("trade_date", "str", "Y", "交易日日期（格式：YYYYMMDD）"), F("ts_code", "str", "Y", "ETF代码"), F("etf_name", "str", "Y", "基金名称"), F("comp_name", "str", "Y", "基金管理公司名称"), F("pre_cash_component", "str", "Y", "现金差额(元)"), F("navpercu", "str", "Y", "最小申购、赎回单位净值(元)"), F("nav", "float", "Y", "基金份额净值(元)"), F("estimated_cash_component", "float", "Y", "预估现金差额"), F("max_cash_ratio", "float", "Y", "现金替代比例上限(%)"), F("creation_limit", "str", "Y", "申购上限"), F("redemption_limit", "str", "Y", "赎回上限"), F("publish_iopv", "str", "Y", "是否需要公布IOPV"), F("creation_redemption_unit", "int", "Y", "最小申购、赎回单位(份)"), F("creation_redemption", "str", "Y", "申购赎回的允许情况") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "index_basic", "index_basic", 94, "指数基本信息", "指数专题",
            "获取指数基本信息数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS指数代码"), F("symbol", "str", "N", "指数代码，支持多值输入，如000300,000001"), F("name", "str", "N", "指数简称"), F("market", "str", "N", "交易所或服务商(默认SSE，详见下方说明)"), F("publisher", "str", "N", "发布商"), F("category", "str", "N", "指数类别") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("name", "str", "Y", "简称"), F("fullname", "str", "N", "指数全称"), F("market", "str", "Y", "市场"), F("publisher", "str", "Y", "发布方"), F("index_type", "str", "N", "指数风格"), F("category", "str", "Y", "指数类别"), F("base_date", "str", "Y", "基期"), F("base_point", "float", "Y", "基点"), F("list_date", "str", "Y", "发布日期"), F("weight_rule", "str", "N", "加权方式"), F("desc", "str", "N", "描述"), F("exp_date", "str", "N", "终止日期") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "index_daily", "index_daily", 95, "指数日线行情", "指数专题",
            "获取指数日线行情数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "指数代码，来源指数基础信息接口"), F("trade_date", "str", "N", "交易日期 （日期格式：YYYYMMDD，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS指数代码"), F("trade_date", "str", "Y", "交易日"), F("close", "float", "Y", "收盘点位"), F("open", "float", "Y", "开盘点位"), F("high", "float", "Y", "最高点位"), F("low", "float", "Y", "最低点位"), F("pre_close", "float", "Y", "昨日收盘点"), F("change", "float", "Y", "涨跌点"), F("pct_chg", "float", "Y", "涨跌幅（%）"), F("vol", "float", "Y", "成交量（手）"), F("amount", "float", "Y", "成交额（千元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "index_weekly", "index_weekly", 171, "指数周线行情", "指数专题",
            "获取指数周线行情数据。", "600积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS指数代码"), F("trade_date", "str", "Y", "交易日"), F("close", "float", "Y", "收盘点位"), F("open", "float", "Y", "开盘点位"), F("high", "float", "Y", "最高点位"), F("low", "float", "Y", "最低点位"), F("pre_close", "float", "Y", "昨日收盘点"), F("change", "float", "Y", "涨跌点位"), F("pct_chg", "float", "Y", "涨跌幅"), F("vol", "float", "Y", "成交量（手）"), F("amount", "float", "Y", "成交额（千元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "index_monthly", "index_monthly", 172, "指数月线行情", "指数专题",
            "获取指数月线行情数据。", "600积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS指数代码"), F("trade_date", "str", "Y", "交易日"), F("close", "float", "Y", "收盘点位"), F("open", "float", "Y", "开盘点位"), F("high", "float", "Y", "最高点位"), F("low", "float", "Y", "最低点位"), F("pre_close", "float", "Y", "昨日收盘点"), F("change", "float", "Y", "涨跌点位"), F("pct_chg", "float", "Y", "涨跌幅"), F("vol", "float", "Y", "成交量（手）"), F("amount", "float", "Y", "成交额（千元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "index_weight", "index_weight", 96, "指数成分和权重", "指数专题",
            "获取指数成分和权重数据。", "2000积分",
            new[] { F("index_code", "str", "Y", "指数代码，来源指数基础信息接口"), F("trade_date", "str", "N", "交易日期（格式YYYYMMDD，下同）"), F("start_date", "str", "N", "开始交易日期（格式YYYYMMDD，下同）"), F("end_date", "str", "N", "结束交易日期（格式YYYYMMDD，下同）") },
            new[] { F("index_code", "str", "Y", "指数代码"), F("con_code", "str", "Y", "成分代码"), F("trade_date", "str", "Y", "交易日期"), F("weight", "float", "Y", "权重（%）") },
            "index_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "index_dailybasic", "index_dailybasic", 128, "大盘指数每日指标", "指数专题",
            "获取大盘指数每日指标数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期 （格式：YYYYMMDD，比如20181018，下同）"), F("ts_code", "str", "N", "TS代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("trade_date", "str", "Y", "交易日期"), F("total_mv", "float", "Y", "当日总市值（元）"), F("float_mv", "float", "Y", "当日流通市值（元）"), F("total_share", "float", "Y", "当日总股本（股）"), F("float_share", "float", "Y", "当日流通股本（股）"), F("free_share", "float", "Y", "当日自由流通股本（股）"), F("turnover_rate", "float", "Y", "换手率"), F("turnover_rate_f", "float", "Y", "换手率(基于自由流通股本)"), F("pe", "float", "Y", "市盈率（MV_TOTALV/∑最新年报归母普通股东净利润）"), F("pe_ttm", "float", "Y", "市盈率TTM（最新价除以最近4个季度的每股收益）"), F("pb", "float", "Y", "市净率（MV_TOTALV/∑最新归母普通股东权益）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "index_classify", "index_classify", 181, "申万行业分类", "指数专题",
            "获取申万行业分类数据。", "2000积分",
            new[] { F("index_code", "str", "N", "指数代码"), F("level", "str", "N", "行业分级（L1/L2/L3）"), F("parent_code", "str", "N", "父级代码（一级为0）"), F("src", "str", "N", "指数来源（SW2014：申万2014年版本，SW2021：申万2021年版本）") },
            new[] { F("index_code", "str", "Y", "指数代码"), F("industry_name", "str", "Y", "行业名称"), F("parent_code", "str", "Y", "父级代码"), F("level", "str", "Y", "行业层级"), F("industry_code", "str", "Y", "行业代码"), F("is_pub", "str", "Y", "是否发布了指数"), F("src", "str", "N", "行业分类（SW申万）") },
            "index_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "index_member_all", "index_member_all", 335, "申万行业成分（分级）", "指数专题",
            "获取申万行业成分（分级）数据。", "2000积分",
            new[] { F("l1_code", "str", "N", "一级行业代码"), F("l2_code", "str", "N", "二级行业代码"), F("l3_code", "str", "N", "三级行业代码"), F("ts_code", "str", "N", "股票代码"), F("is_new", "str", "N", "是否最新（默认为“Y是”）") },
            new[] { F("l1_code", "str", "Y", "一级行业代码"), F("l1_name", "str", "Y", "一级行业名称"), F("l2_code", "str", "Y", "二级行业代码"), F("l2_name", "str", "Y", "二级行业名称"), F("l3_code", "str", "Y", "三级行业代码"), F("l3_name", "str", "Y", "三级行业名称"), F("ts_code", "str", "Y", "成分股票代码"), F("name", "str", "Y", "成分股票名称"), F("in_date", "str", "Y", "纳入日期"), F("out_date", "str", "Y", "剔除日期"), F("is_new", "str", "Y", "是否最新Y是N否") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "sw_daily", "sw_daily", 327, "申万日线行情", "指数专题",
            "获取申万日线行情数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "行业代码"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "指数代码"), F("trade_date", "str", "Y", "交易日期"), F("name", "str", "Y", "指数名称"), F("open", "float", "Y", "开盘点位"), F("low", "float", "Y", "最低点位"), F("high", "float", "Y", "最高点位"), F("close", "float", "Y", "收盘点位"), F("change", "float", "Y", "涨跌点位"), F("pct_change", "float", "Y", "涨跌幅"), F("vol", "float", "Y", "成交量（万股）"), F("amount", "float", "Y", "成交额（万元）"), F("pe", "float", "Y", "市盈率"), F("pb", "float", "Y", "市净率"), F("float_mv", "float", "Y", "流通市值（万元）"), F("total_mv", "float", "Y", "总市值（万元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "sw_mins", "sw_mins", 469, "SW历史分钟", "指数专题",
            "获取SW历史分钟数据。", "积分接口",
            new[] { F("ts_code", "str", "Y", "指数代码"), F("freq", "str", "Y", "分钟频度（1min/5min/15min/30min/60min）"), F("start_date", "datetime", "N", "开始日期 格式：2023-08-25 09:00:00"), F("end_date", "datetime", "N", "结束时间 格式：2023-08-25 19:00:00") },
            new[] { F("ts_code", "str", "Y", "指数代码"), F("trade_time", "str", "Y", "交易时间"), F("open", "float", "Y", "开盘点数"), F("close", "float", "Y", "收盘点数"), F("high", "float", "Y", "最高点数"), F("low", "float", "Y", "最低点数"), F("amount", "float", "Y", "成交金额（元）"), F("vol", "float", "Y", "成交量（股）") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "ci_index_member", "ci_index_member", 373, "中信行业成分", "指数专题",
            "获取中信行业成分数据。", "5000积分",
            new[] { F("l1_code", "str", "N", "一级行业代码"), F("l2_code", "str", "N", "二级行业代码"), F("l3_code", "str", "N", "三级行业代码"), F("ts_code", "str", "N", "股票代码"), F("is_new", "str", "N", "是否最新（默认为“Y是”）") },
            new[] { F("l1_code", "str", "Y", "一级行业代码"), F("l1_name", "str", "Y", "一级行业名称"), F("l2_code", "str", "Y", "二级行业代码"), F("l2_name", "str", "Y", "二级行业名称"), F("l3_code", "str", "Y", "三级行业代码"), F("l3_name", "str", "Y", "三级行业名称"), F("ts_code", "str", "Y", "成分股票代码"), F("name", "str", "Y", "成分股票名称"), F("in_date", "str", "Y", "纳入日期"), F("out_date", "str", "Y", "剔除日期"), F("is_new", "str", "Y", "是否最新Y是N否") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "ci_daily", "ci_daily", 308, "中信行业指数日行情", "指数专题",
            "获取中信行业指数日行情数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "行业代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "指数代码"), F("trade_date", "str", "Y", "交易日期"), F("open", "float", "Y", "开盘点位"), F("low", "float", "Y", "最低点位"), F("high", "float", "Y", "最高点位"), F("close", "float", "Y", "收盘点位"), F("pre_close", "float", "Y", "昨日收盘点位"), F("change", "float", "Y", "涨跌点位"), F("pct_change", "float", "Y", "涨跌幅"), F("vol", "float", "Y", "成交量（万股）"), F("amount", "float", "Y", "成交额（万元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "ci_index_weight_d", "ci_index_weight_d", 518, "中信指数日度成分权重", "指数专题",
            "获取中信指数日度成分权重数据。", "10000积分",
            new[] { F("ts_code", "str", "N", "指数代码(例如：CI005001.CI)(ts_code,trade_date必填一个)"), F("con_code", "str", "N", "股票成分代码"), F("index_type", "str", "N", "指数类别：l1:一级行业指数;l2:二级行业指数;l3:三级行业指数"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式）"), F("start_date", "str", "N", "开始日期（YYYYMMDD格式）"), F("end_date", "str", "N", "结束日期（YYYYMMDD格式）") },
            new[] { F("ts_code", "str", "Y", "指数代码"), F("con_code", "str", "Y", "成分代码"), F("trade_date", "str", "Y", "交易日期（YYYYMMDD格式）"), F("index_type", "str", "Y", "指数类别：l1:一级行业指数;l2:二级行业指数;l3:三级行业指数;"), F("weight", "float", "Y", "权重") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "index_global", "index_global", 211, "国际主要指数", "指数专题",
            "获取国际主要指数数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "TS指数代码，见下表"), F("trade_date", "str", "N", "交易日期，YYYYMMDD格式，下同"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS指数代码"), F("trade_date", "str", "Y", "交易日"), F("open", "float", "Y", "开盘点位"), F("close", "float", "Y", "收盘点位"), F("high", "float", "Y", "最高点位"), F("low", "float", "Y", "最低点位"), F("pre_close", "float", "Y", "昨日收盘点"), F("change", "float", "Y", "涨跌点位"), F("pct_chg", "float", "Y", "涨跌幅"), F("swing", "float", "Y", "振幅"), F("vol", "float", "Y", "成交量 （大部分无此项数据）"), F("amount", "float", "N", "成交额 （大部分无此项数据）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "idx_factor_pro", "idx_factor_pro", 358, "指数技术面因子(专业版)", "指数专题",
            "获取指数技术面因子(专业版)数据。", "8000积分",
            new[] { F("ts_code", "str", "N", "指数代码(大盘指数 申万指数 中信指数)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("trade_date", "str", "N", "交易日期") },
            new[] { F("ts_code", "str", "N", "指数代码(大盘指数 申万指数 中信指数)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("trade_date", "str", "N", "交易日期") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "daily_info", "daily_info", 215, "沪深市场每日交易统计", "指数专题",
            "获取沪深市场每日交易统计数据。", "600积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("ts_code", "str", "N", "板块代码（请参阅下方列表）"), F("exchange", "str", "N", "股票市场（SH上交所 SZ深交所）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("fields", "str", "N", "指定提取字段") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "市场代码"), F("ts_name", "str", "Y", "市场名称"), F("com_count", "int", "Y", "挂牌数"), F("total_share", "float", "Y", "总股本（亿股）"), F("float_share", "float", "Y", "流通股本（亿股）"), F("total_mv", "float", "Y", "总市值（亿元）"), F("float_mv", "float", "Y", "流通市值（亿元）"), F("amount", "float", "Y", "交易金额（亿元）"), F("vol", "float", "Y", "成交量（亿股）"), F("trans_count", "int", "Y", "成交笔数（万笔）"), F("pe", "float", "Y", "平均市盈率"), F("tr", "float", "Y", "换手率（％），注：深交所暂无此列"), F("exchange", "str", "Y", "交易所（SH上交所 SZ深交所）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "sz_daily_info", "sz_daily_info", 268, "深圳市场每日交易情况", "指数专题",
            "获取深圳市场每日交易情况数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("ts_code", "str", "N", "板块代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "trade_date"), F("ts_code", "str", "Y", "市场类型"), F("count", "int", "Y", "股票个数"), F("amount", "float", "Y", "成交金额"), F("vol", "int", "Y", "成交量"), F("total_share", "float", "Y", "总股本"), F("total_mv", "float", "Y", "总市值"), F("float_share", "float", "Y", "流通股票"), F("float_mv", "float", "Y", "流通市值") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "vix_index", "vix_index", 498, "美股恐慌指数行情", "指数专题",
            "获取美股恐慌指数行情数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期(格式：YYYYMMDD，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("high", "str", "Y", "最高价"), F("low", "str", "Y", "最低价"), F("open", "str", "Y", "开盘价"), F("close", "str", "Y", "收盘价"), F("pct_change", "str", "Y", "涨跌幅") },
            "trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "idx_anns", "idx_anns", 460, "指数公司公告", "指数专题",
            "获取指数公司公告数据。", "6000积分",
            new[] { F("ann_date", "str", "N", "公告日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期"), F("src", "str", "N", "信息来源（中证指数、国证指数、恒生指数、华证指数）") },
            new[] { F("ann_date", "str", "Y", "公告日期"), F("title", "str", "Y", "标题"), F("url", "str", "Y", "链接"), F("source", "str", "Y", "来源"), F("type", "str", "Y", "类型(指数发布、指数修订、指数更名、其他）") },
            "ann_date,type", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_basic", "fund_basic", 19, "基金列表", "公募基金",
            "获取基金列表数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "基金代码"), F("market", "str", "N", "交易市场: E场内 O场外（默认E）"), F("status", "str", "N", "存续状态 D摘牌/已到期 I发行 L已上市/存续中") },
            new[] { F("ts_code", "str", "Y", "基金代码"), F("name", "str", "Y", "简称"), F("management", "str", "Y", "管理人"), F("custodian", "str", "Y", "托管人"), F("fund_type", "str", "Y", "投资类型"), F("found_date", "str", "Y", "成立日期"), F("due_date", "str", "Y", "到期日期"), F("list_date", "str", "Y", "上市时间"), F("issue_date", "str", "Y", "发行日期"), F("delist_date", "str", "Y", "退市日期"), F("issue_amount", "float", "Y", "发行份额(亿)"), F("m_fee", "float", "Y", "管理费"), F("c_fee", "float", "Y", "托管费"), F("duration_year", "float", "Y", "存续期"), F("p_value", "float", "Y", "面值"), F("min_amount", "float", "Y", "起点金额(万元)"), F("exp_return", "float", "Y", "预期收益率"), F("benchmark", "str", "Y", "业绩比较基准"), F("status", "str", "Y", "存续状态D摘牌/已到期 I发行 L已上市/存续中"), F("invest_type", "str", "Y", "投资风格"), F("type", "str", "Y", "基金类型"), F("trustee", "str", "Y", "受托人"), F("purc_startdate", "str", "Y", "日常申购起始日"), F("redm_startdate", "str", "Y", "日常赎回起始日"), F("market", "str", "Y", "E场内O场外") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_company", "fund_company", 118, "基金管理人", "公募基金",
            "获取基金管理人数据。", "1500积分",
            new[] { F("name", "str", "Y", "基金公司名称"), F("shortname", "str", "Y", "简称"), F("short_enname", "str", "N", "英文缩写"), F("province", "str", "Y", "省份"), F("city", "str", "Y", "城市"), F("address", "str", "Y", "注册地址"), F("phone", "str", "Y", "电话"), F("office", "str", "Y", "办公地址"), F("website", "str", "Y", "公司网址"), F("chairman", "str", "Y", "法人代表"), F("manager", "str", "Y", "总经理"), F("reg_capital", "float", "Y", "注册资本"), F("setup_date", "str", "Y", "成立日期"), F("end_date", "str", "Y", "公司终止日期"), F("employees", "float", "Y", "员工总数"), F("main_business", "str", "Y", "主要产品及业务"), F("org_code", "str", "Y", "组织机构代码"), F("credit_code", "str", "Y", "统一社会信用代码") },
            new[] { F("name", "str", "Y", "基金公司名称"), F("shortname", "str", "Y", "简称"), F("short_enname", "str", "N", "英文缩写"), F("province", "str", "Y", "省份"), F("city", "str", "Y", "城市"), F("address", "str", "Y", "注册地址"), F("phone", "str", "Y", "电话"), F("office", "str", "Y", "办公地址"), F("website", "str", "Y", "公司网址"), F("chairman", "str", "Y", "法人代表"), F("manager", "str", "Y", "总经理"), F("reg_capital", "float", "Y", "注册资本"), F("setup_date", "str", "Y", "成立日期"), F("end_date", "str", "Y", "公司终止日期"), F("employees", "float", "Y", "员工总数"), F("main_business", "str", "Y", "主要产品及业务"), F("org_code", "str", "Y", "组织机构代码"), F("credit_code", "str", "Y", "统一社会信用代码") },
            "end_date,name", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_manager", "fund_manager", 208, "基金经理", "公募基金",
            "获取基金经理数据。", "500积分",
            new[] { F("ts_code", "str", "N", "基金代码，支持多只基金，逗号分隔"), F("ann_date", "str", "N", "公告日期，格式：YYYYMMDD"), F("name", "str", "N", "基金经理姓名"), F("offset", "intint", "N", "开始行数"), F("limit", "int", "N", "每页行数") },
            new[] { F("ts_code", "str", "Y", "基金代码"), F("ann_date", "str", "Y", "公告日期"), F("name", "str", "Y", "基金经理姓名"), F("gender", "str", "Y", "性别 F:女 M:男"), F("birth_year", "str", "Y", "出生年份"), F("edu", "str", "Y", "学历"), F("nationality", "str", "Y", "国籍"), F("begin_date", "str", "Y", "任职日期"), F("end_date", "str", "Y", "离任日期"), F("resume", "str", "Y", "简历") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "mkt_idx_bmk", "mkt_idx_bmk", 462, "基金业绩基准", "公募基金",
            "获取基金业绩基准数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "指数代码"), F("bmk_type", "str", "N", "基准类型：策略指数、行业主题指数、行业主题指数、宽基指数"), F("bmk_level", "str", "N", "基准分类： 一类库、二类库") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("symbol", "str", "Y", "代码"), F("name", "str", "Y", "指数简称"), F("fullname", "str", "Y", "指数名称"), F("bmk_level", "str", "Y", "基准库分层 一类库、二类库"), F("bmk_type", "str", "Y", "基准类型 策略、宽基、行业主题"), F("bmk_src", "str", "Y", "指数编制机构"), F("idx_type", "str", "Y", "指数类型 策略类指数；规模类指数；主题类指数；综合类指数；行业类指数；风格类指数") },
            "ts_code,symbol", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_share", "fund_share", 207, "基金规模", "公募基金",
            "获取基金规模数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS基金代码"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("market", "str", "N", "市场代码（SH上交所 ，SZ深交所，O场外）") },
            new[] { F("ts_code", "str", "Y", "基金代码，支持多只基金同时提取，用逗号分隔"), F("trade_date", "str", "Y", "交易（变动）日期，格式YYYYMMDD"), F("fd_share", "float", "Y", "基金份额（万）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_nav", "fund_nav", 119, "基金净值", "公募基金",
            "获取基金净值数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS基金代码 （二选一）"), F("nav_date", "str", "N", "净值日期 （二选一）"), F("market", "str", "N", "E场内 O场外"), F("start_date", "str", "N", "净值开始日期"), F("end_date", "str", "N", "净值结束日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("ann_date", "str", "Y", "公告日期"), F("nav_date", "str", "Y", "净值日期"), F("unit_nav", "float", "Y", "单位净值"), F("accum_nav", "float", "Y", "累计净值"), F("accum_div", "float", "Y", "累计分红"), F("net_asset", "float", "Y", "资产净值"), F("total_netasset", "float", "N", "合计资产净值"), F("adj_nav", "float", "Y", "复权单位净值") },
            "ts_code,ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_div", "fund_div", 120, "基金分红", "公募基金",
            "获取基金分红数据。", "400积分",
            new[] { F("ann_date", "str", "N", "公告日（以下参数四选一）"), F("ex_date", "str", "N", "除息日"), F("pay_date", "str", "N", "派息日"), F("ts_code", "str", "N", "基金代码") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("ann_date", "str", "Y", "公告日期"), F("imp_anndate", "str", "Y", "分红实施公告日"), F("base_date", "str", "Y", "分配收益基准日"), F("div_proc", "str", "Y", "方案进度"), F("record_date", "str", "Y", "权益登记日"), F("ex_date", "str", "Y", "除息日"), F("pay_date", "str", "Y", "派息日"), F("earpay_date", "str", "Y", "收益支付日"), F("net_ex_date", "str", "Y", "净值除权日"), F("div_cash", "float", "Y", "每份基金份额派息(元)"), F("base_unit", "float", "Y", "基准基金份额(万份)"), F("ear_distr", "float", "Y", "可分配收益(元)"), F("ear_amount", "float", "Y", "收益分配金额(元)"), F("account_date", "str", "Y", "红利再投资到账日"), F("base_year", "str", "Y", "份额基准年度") },
            "ts_code,ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_portfolio", "fund_portfolio", 121, "基金持仓", "公募基金",
            "获取基金持仓数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "基金代码 (ts_code,ann_date,period至少输入一个参数)"), F("symbol", "str", "N", "股票代码"), F("ann_date", "str", "N", "公告日期（YYYYMMDD格式）"), F("period", "str", "N", "季度（每个季度最后一天的日期，比如20131231表示2013年年报）"), F("start_date", "str", "N", "报告期开始日期（YYYYMMDD格式）"), F("end_date", "str", "N", "报告期结束日期（YYYYMMDD格式）") },
            new[] { F("ts_code", "str", "Y", "TS基金代码"), F("ann_date", "str", "Y", "公告日期"), F("end_date", "str", "Y", "截止日期"), F("symbol", "str", "Y", "股票代码"), F("mkv", "float", "Y", "持有股票市值(元)"), F("amount", "float", "Y", "持有股票数量（股）"), F("stk_mkv_ratio", "float", "Y", "占股票市值比"), F("stk_float_ratio", "float", "Y", "占流通股本比例") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "csrc_fund_new", "csrc_fund_new", 537, "新发基金申报数据", "公募基金",
            "获取新发基金申报数据数据。", "5000积分",
            new[] { F("company", "str", "N", "基金公司"), F("report_date", "str", "N", "上报日期（格式：YYYYMMDD）"), F("start_date", "str", "N", "开始上报日期（格式：YYYYMMDD）"), F("end_date", "str", "N", "结束上报日期（格式：YYYYMMDD）") },
            new[] { F("title", "str", "Y", "基金申报标题"), F("company", "str", "Y", "基金公司名称"), F("fund_name", "str", "Y", "基金申报名称"), F("type", "str", "Y", "基金类型(ETF,FOF,指数增强,债券型,混合型,股票型,货币型,普通指数,QDII,ETF联接,REITs)"), F("report_date", "str", "Y", "上报日期"), F("status", "str", "Y", "状态(一次中止审查通知,一次书面反馈,一次恢复审查通知三次书面反馈,二次书面反馈,受理通知,接收书面回复,接收材料,接收补正材料,申请人主动撤销,行政许可决定书,补正通知)"), F("status_date", "str", "Y", "状态日期"), F("report_category", "str", "Y", "分类(变更注册,申请注册)"), F("has_license", "None", "Y", "是否持证") },
            "report_date,type", "report_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_basic", "fut_basic", 135, "合约信息", "期货数据",
            "获取合约信息数据。", "10000积分",
            new[] { F("exchange", "str", "Y", "交易所代码 CFFEX-中金所 DCE-大商所 CZCE-郑商所 SHFE-上期所 INE-上海国际能源交易中心 GFEX-广州期货交易所"), F("fut_type", "str", "N", "合约类型 (1 普通合约 2主力与连续合约 默认取全部)"), F("fut_code", "str", "N", "标准合约代码，如白银AG、AP鲜苹果等"), F("list_date", "str", "N", "上市开始日期(格式YYYYMMDD，从某日开始以来所有合约）") },
            new[] { F("ts_code", "str", "Y", "合约代码"), F("symbol", "str", "Y", "交易标识"), F("exchange", "str", "Y", "交易市场"), F("name", "str", "Y", "中文简称"), F("fut_code", "str", "Y", "合约产品代码"), F("multiplier", "float", "Y", "合约乘数(只适用于国债期货、指数期货)"), F("trade_unit", "str", "Y", "交易计量单位"), F("per_unit", "float", "Y", "交易单位(每手)"), F("quote_unit", "str", "Y", "报价单位"), F("quote_unit_desc", "str", "Y", "最小报价单位说明"), F("d_mode_desc", "str", "Y", "交割方式说明"), F("list_date", "str", "Y", "上市日期"), F("delist_date", "str", "Y", "最后交易日期"), F("d_month", "str", "Y", "交割月份"), F("last_ddate", "str", "Y", "最后交割日"), F("trade_time_desc", "str", "N", "交易时间说明") },
            "ts_code,fut_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_trade_cal", "fut_trade_cal", 467, "期货交易日历", "期货数据",
            "获取期货交易日历数据。", "2000积分",
            new[] { F("exchange", "str", "N", "交易所 SHFE 上期所 DCE 大商所 CFFEX中金所  CZCE郑商所 INE上海国际能源交易所"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("is_open", "int", "N", "是否交易 0休市 1交易") },
            new[] { F("exchange", "str", "Y", "交易所 同参数部分描述"), F("cal_date", "str", "Y", "日历日期"), F("is_open", "int", "Y", "是否交易 0休市 1交易"), F("pretrade_date", "str", "N", "上一个交易日") },
            "exchange,cal_date", "cal_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_daily", "fut_daily", 138, "期货日线行情", "期货数据",
            "获取期货日线行情数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期(YYYYMMDD格式，下同)"), F("ts_code", "str", "N", "合约代码"), F("exchange", "str", "N", "交易所代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS合约代码"), F("trade_date", "str", "Y", "交易日期"), F("pre_close", "float", "Y", "昨收盘价"), F("pre_settle", "float", "Y", "昨结算价"), F("open", "float", "Y", "开盘价"), F("high", "float", "Y", "最高价"), F("low", "float", "Y", "最低价"), F("close", "float", "Y", "收盘价"), F("settle", "float", "Y", "结算价"), F("change1", "float", "Y", "涨跌1 收盘价-昨结算价"), F("change2", "float", "Y", "涨跌2 结算价-昨结算价"), F("vol", "float", "Y", "成交量(手)"), F("amount", "float", "Y", "成交金额(万元)"), F("oi", "float", "Y", "持仓量(手)"), F("oi_chg", "float", "Y", "持仓量变化"), F("delv_settle", "float", "N", "交割结算价") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_daily_adj", "fut_daily_adj", 492, "期货复权行情", "期货数据",
            "获取期货复权行情数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD）"), F("ts_code", "str", "N", "合约代码"), F("exchange", "str", "N", "交易所代码(CFFEX,CZCE,DCE,GFEX,INE,SHFE)"), F("start_date", "str", "N", "开始日期（格式：YYYYMMDD）"), F("end_date", "str", "N", "结束日期（格式：YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("trade_date", "str", "Y", "交易代码"), F("pre_close", "float", "Y", "昨收盘价"), F("pre_settle", "float", "Y", "昨结算价"), F("open", "float", "Y", "开盘价"), F("high", "float", "Y", "最高价"), F("low", "float", "Y", "最低价"), F("close", "float", "Y", "收盘价"), F("settle", "float", "Y", "结算价"), F("change1", "float", "Y", "涨跌1,收盘价-昨结算价"), F("change2", "float", "Y", "涨跌2,结算价-昨结算价"), F("vol", "float", "Y", "成交量(手)"), F("amount", "float", "Y", "成交金额(万元)"), F("oi", "float", "Y", "持仓量(手)"), F("oi_chg", "float", "Y", "持仓量变化"), F("delv_settle", "float", "N", "交割结算价"), F("exchange", "str", "Y", "交易所") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_adjfactor", "fut_adjfactor", 499, "期货复权因子", "期货数据",
            "获取期货复权因子数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("ts_code", "str", "N", "合约代码"), F("exchange", "str", "N", "交易所代码"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("exchange", "str", "Y", "交易所"), F("trade_date", "str", "Y", "交易日（YYYYMMDD）"), F("adj_factor", "float", "Y", "累计复权因子") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_wsr", "fut_wsr", 140, "仓单日报", "期货数据",
            "获取仓单日报数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期"), F("symbol", "str", "N", "产品代码"), F("start_date", "str", "N", "开始日期(YYYYMMDD格式，下同)"), F("end_date", "str", "N", "结束日期"), F("exchange", "str", "N", "交易所代码") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("symbol", "str", "Y", "产品代码"), F("fut_name", "str", "Y", "产品名称"), F("warehouse", "str", "Y", "仓库名称"), F("wh_id", "str", "N", "仓库编号"), F("pre_vol", "int", "Y", "昨日仓单量"), F("vol", "int", "Y", "今日仓单量"), F("vol_chg", "int", "Y", "增减量"), F("area", "str", "N", "地区"), F("year", "str", "N", "年度"), F("grade", "str", "N", "等级"), F("brand", "str", "N", "品牌"), F("place", "str", "N", "产地"), F("pd", "int", "N", "升贴水"), F("is_ct", "str", "N", "是否折算仓单"), F("unit", "str", "Y", "单位"), F("exchange", "str", "N", "交易所"), F("fore_vol", "str", "N", "有效预报") },
            "exchange,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_settle", "fut_settle", 141, "每日结算参数", "期货数据",
            "获取每日结算参数数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期 （trade_date/ts_code至少需要输入一个参数）"), F("ts_code", "str", "N", "合约代码"), F("start_date", "str", "N", "开始日期(YYYYMMDD格式，下同)"), F("end_date", "str", "N", "结束日期"), F("exchange", "str", "N", "交易所代码") },
            new[] { F("ts_code", "str", "Y", "合约代码"), F("trade_date", "str", "Y", "交易日期"), F("settle", "float", "Y", "结算价"), F("trading_fee_rate", "float", "Y", "交易手续费率(%)"), F("trading_fee", "float", "Y", "交易手续费"), F("delivery_fee", "float", "Y", "交割手续费"), F("b_hedging_margin_rate", "float", "Y", "买套保交易保证金率(%)"), F("s_hedging_margin_rate", "float", "Y", "卖套保交易保证金率(%)"), F("long_margin_rate", "float", "Y", "买投机交易保证金率(%)"), F("short_margin_rate", "float", "Y", "卖投机交易保证金率(%)"), F("offset_today_fee", "float", "N", "平今仓手续率(%)"), F("exchange", "str", "N", "交易所"), F("fee_unit", "str", "N", "手续费单位"), F("fee_type", "str", "N", "手续费收取方式（绝对值、比例值）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "ft_mins", "ft_mins", 313, "历史分钟行情", "期货数据",
            "获取历史分钟行情数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "股票代码，e.g.CU2310.SHF"), F("freq", "str", "Y", "分钟频度（1min/5min/15min/30min/60min）"), F("start_date", "datetime", "N", "开始日期 格式：2023-08-25 09:00:00"), F("end_date", "datetime", "N", "结束时间 格式：2023-08-25 19:00:00") },
            new[] { F("ts_code", "str", "Y", "股票代码"), F("trade_time", "str", "Y", "交易时间"), F("open", "float", "Y", "开盘价（元）"), F("close", "float", "Y", "收盘价（元）"), F("high", "float", "Y", "最高价（元）"), F("low", "float", "Y", "最低价（元）"), F("vol", "int", "Y", "成交量（手）"), F("amount", "float", "Y", "成交金额（元）"), F("oi", "float", "Y", "持仓量（手）") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_holding", "fut_holding", 139, "每日持仓排名", "期货数据",
            "获取每日持仓排名数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "交易日期 （trade_date/symbol至少输入一个参数）"), F("symbol", "str", "N", "合约或产品代码"), F("start_date", "str", "N", "开始日期(YYYYMMDD格式，下同)"), F("end_date", "str", "N", "结束日期"), F("exchange", "str", "N", "交易所代码") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("symbol", "str", "Y", "合约代码或类型"), F("broker", "str", "Y", "期货公司会员简称"), F("vol", "int", "Y", "成交量"), F("vol_chg", "int", "Y", "成交量变化"), F("long_hld", "int", "Y", "持买仓量"), F("long_chg", "int", "Y", "持买仓量变化"), F("short_hld", "int", "Y", "持卖仓量"), F("short_chg", "int", "Y", "持卖仓量变化"), F("exchange", "str", "N", "交易所") },
            "exchange,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_index_daily", "fut_index_daily", 468, "南华期货指数日线行情", "期货数据",
            "获取南华期货指数日线行情数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "指数代码（南华期货指数以 .NH 结尾，具体请参考本文最下方）"), F("trade_date", "str", "N", "交易日期 （日期格式：YYYYMMDD，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "None", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS指数代码"), F("trade_date", "str", "Y", "交易日"), F("close", "float", "Y", "收盘点位"), F("open", "float", "Y", "开盘点位"), F("high", "float", "Y", "最高点位"), F("low", "float", "Y", "最低点位"), F("pre_close", "float", "Y", "昨日收盘点"), F("change", "float", "Y", "涨跌点"), F("pct_chg", "float", "Y", "涨跌幅"), F("vol", "float", "Y", "成交量（手）"), F("amount", "float", "Y", "成交额（千元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_inv_weekly", "fut_inv_weekly", 495, "期货交易所库存周报", "期货数据",
            "获取期货交易所库存周报数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("ts_code", "str", "N", "期货代码"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "期货代码"), F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("fut_name", "str", "Y", "品种名称"), F("exchange", "str", "Y", "交易所"), F("area", "str", "Y", "地区"), F("warehouse", "str", "Y", "仓库名称"), F("grade", "str", "Y", "品级/油种"), F("pre_total", "float", "Y", "上周库存小计"), F("pre_futures", "float", "Y", "上周库存期货"), F("cur_total", "float", "Y", "本周库存小计"), F("cur_futures", "float", "Y", "本周库存期货"), F("chg_total", "float", "Y", "库存增减小计"), F("chg_futures", "float", "Y", "库存增减期货"), F("pre_capacity", "float", "Y", "可用库容量上周"), F("cur_capacity", "float", "Y", "可用库容量本周"), F("chg_capacity", "float", "Y", "可用库容量增减"), F("unit", "str", "Y", "单位") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_rcpt_mat", "fut_rcpt_mat", 496, "标准仓单到期数量", "期货数据",
            "获取标准仓单到期数量数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("ts_code", "str", "N", "期货代码"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("exchange", "str", "Y", "交易所"), F("fut_code", "str", "Y", "期货代码"), F("fut_name", "str", "Y", "品种名称"), F("unit", "str", "Y", "单位"), F("cur_month", "float", "Y", "当月到期数量"), F("next_month", "float", "Y", "一个月到期数量"), F("next_two_month", "float", "Y", "两个月到期数量") },
            "fut_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_trade_param", "fut_trade_param", 497, "郑商所期货交易参数", "期货数据",
            "获取郑商所期货交易参数数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "期货代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "合约代码或类型"), F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("exchange", "str", "Y", "期货公司会员简称"), F("trade_unit", "str", "Y", "交易单位"), F("tick_size", "str", "Y", "最小变动价位"), F("pre_settle_price", "str", "Y", "上日结算价"), F("price_limit", "str", "Y", "涨跌停板幅度(%)"), F("position_limit", "str", "Y", "日持仓限额"), F("trade_limit", "str", "Y", "交易限额"), F("min_order_qty", "str", "Y", "最小开仓量下单量"), F("max_limit_order_qty", "str", "Y", "限价单最大下单量"), F("max_market_order_qty", "str", "Y", "市价单最大下单量") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_trade_param_cfx", "fut_trade_param_cfx", 500, "中金期货交易参数", "期货数据",
            "获取中金期货交易参数数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "期货代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "合约代码或类型"), F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("exchange", "str", "Y", "期货公司会员简称"), F("trade_type", "str", "Y", "交易类型"), F("trade_month", "str", "Y", "交易月份"), F("listing_date", "str", "Y", "上市日期"), F("product_id", "str", "Y", "产品id"), F("upper_limit", "str", "Y", "涨停板幅度(%)"), F("lower_limit", "str", "Y", "跌停板幅度(%)"), F("end_trade_date", "str", "Y", "最后交易日"), F("basis_price", "str", "Y", "挂盘基准价"), F("long_limit", "str", "Y", "持仓限额"), F("upper_limit_price", "str", "Y", "涨停板价位"), F("lower_limit_price", "str", "Y", "跌停板价位") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_trade_param_gfe", "fut_trade_param_gfe", 501, "广州期货交易参数", "期货数据",
            "获取广州期货交易参数数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "期货代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "合约代码或类型"), F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("exchange", "str", "Y", "期货公司会员简称"), F("trade_type", "str", "Y", "交易类型"), F("type", "str", "Y", "限仓模式"), F("spec_buy_rate", "float", "Y", "投机买保证金率(%)"), F("spec_buy", "float", "Y", "投机买保证金金额(元/手)"), F("hedge_buy_rate", "float", "Y", "套保买保证金率(%)"), F("hedge_buy", "float", "Y", "套保买保证金金额(元/手)"), F("rise_limit_rate", "float", "Y", "涨停板比例(%)"), F("rise_limit", "float", "Y", "涨停板价格(元)"), F("fall_limit", "float", "Y", "跌停板价格(元)"), F("agent_tot_buy_posi_quota", "float", "Y", "经纪会员总买持仓限额(手)"), F("self_tot_buy_posi_quota", "float", "Y", "自营总买持仓限额(手)"), F("client_buy_posi_quota", "float", "Y", "客户买持仓限额(手)"), F("self_tot_buy_ser_limit", "float", "Y", "自营总买限仓(手)"), F("client_buy_ser_limit", "float", "Y", "客户买限仓(手)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_trade_param_dce", "fut_trade_param_dce", 502, "大连商品交易所交易参数", "期货数据",
            "获取大连商品交易所交易参数数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "期货代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "合约代码或类型"), F("trade_date", "str", "Y", "交易日期（YYYYMMDD）"), F("exchange", "str", "Y", "期货公司会员简称"), F("trade_type", "str", "Y", "交易类型"), F("type", "str", "Y", "限仓模式"), F("spec_buy_rate", "float", "Y", "投机买保证金率(%)"), F("spec_buy", "float", "Y", "投机买保证金金额(元/手)"), F("hedge_buy_rate", "float", "Y", "套保买保证金率(%)"), F("hedge_buy", "float", "Y", "套保买保证金金额(元/手)"), F("rise_limit_rate", "float", "Y", "涨跌停板比例(%)"), F("rise_limit", "float", "Y", "涨停板价格(元)"), F("fall_limit", "float", "Y", "跌停板价格(元)"), F("self_tot_buy_posi_quota", "float", "Y", "非期货公司会员-期货"), F("client_buy_posi_quota", "float", "Y", "客户-持仓限额(手)-期货"), F("self_tot_buy_posi_quota_ser_limit", "float", "Y", "非期货公司会员-期权"), F("client_buy_posi_quota_ser_limit", "float", "Y", "客户-持仓限额(手)-期权"), F("fut_code_limit", "str", "Y", "合约限额"), F("variety_limit", "str", "Y", "品种限额") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_mapping", "fut_mapping", 189, "期货主力与连续合约", "期货数据",
            "获取期货主力与连续合约数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "合约代码"), F("trade_date", "str", "N", "交易日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "连续合约代码"), F("trade_date", "str", "Y", "起始日期"), F("mapping_ts_code", "str", "Y", "期货合约代码") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fut_weekly_detail", "fut_weekly_detail", 216, "期货主要品种交易周报", "期货数据",
            "获取期货主要品种交易周报数据。", "600积分",
            new[] { F("week", "str", "N", "周期（每年第几周，e.g. 202001 表示2020第1周）"), F("prd", "str", "N", "期货品种（支持多品种输入，逗号分隔）"), F("start_week", "str", "N", "开始周期"), F("end_week", "str", "N", "结束周期"), F("exchange", "str", "N", "交易所（请参考交易所说明）"), F("fields", "str", "N", "提取的字段，e.g. fields='prd,name,vol'") },
            new[] { F("exchange", "str", "Y", "交易所代码"), F("prd", "str", "Y", "期货品种代码"), F("name", "str", "Y", "品种名称"), F("vol", "int", "Y", "成交量（手）"), F("vol_yoy", "float", "Y", "同比增减（%）"), F("amount", "float", "Y", "成交金额（亿元）"), F("amout_yoy", "float", "Y", "同比增减（%）"), F("cumvol", "int", "Y", "年累计成交总量（手）"), F("cumvol_yoy", "float", "Y", "同比增减（%）"), F("cumamt", "float", "Y", "年累计成交金额（亿元）"), F("cumamt_yoy", "float", "Y", "同比增减（%）"), F("open_interest", "int", "Y", "持仓量（手）"), F("interest_wow", "float", "Y", "环比增减（%）"), F("mc_close", "float", "Y", "本周主力合约收盘价"), F("close_wow", "float", "Y", "环比涨跌（%）"), F("week", "str", "Y", "周期"), F("week_date", "str", "Y", "周日期") },
            "exchange", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "ft_limit", "ft_limit", 368, "期货合约涨跌停价格", "期货数据",
            "获取期货合约涨跌停价格数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "合约代码"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("cont", "str", "N", "合约代码（例如：cont='CU')"), F("exchange", "str", "N", "交易所代码 （例如：exchange='DCE')") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "TS股票代码"), F("name", "str", "Y", "合约名称"), F("up_limit", "float", "Y", "涨停价"), F("down_limit", "float", "Y", "跌停价"), F("m_ratio", "float", "Y", "最低交易保证金率（%）"), F("cont", "str", "Y", "合约代码"), F("exchange", "str", "Y", "交易所代码") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "sge_basic", "sge_basic", 284, "上海黄金基础信息", "现货数据",
            "获取上海黄金基础信息数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "合约代码 （支持多个，逗号分隔，不输入为获取全部）") },
            new[] { F("ts_code", "str", "Y", "品种代码"), F("ts_name", "str", "Y", "品种名称"), F("trade_type", "str", "Y", "交易类型"), F("t_unit", "float", "Y", "交易单位(克/手)"), F("p_unit", "float", "Y", "报价单位"), F("min_change", "float", "Y", "最小变动价位"), F("price_limit", "float", "Y", "每日价格最大波动限制"), F("min_vol", "int", "Y", "最小单笔报价量(手)"), F("max_vol", "int", "Y", "最大单笔报价量(手)"), F("trade_mode", "str", "Y", "交易期限"), F("margin_rate", "float", "Y", "保证金比例"), F("liq_rate", "float", "Y", "违约金比例(%)"), F("trade_time", "str", "Y", "交易时间"), F("list_date", "str", "Y", "上市日期") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "sge_daily", "sge_daily", 285, "上海黄金现货日行情", "现货数据",
            "获取上海黄金现货日行情数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "合约代码，可通过基础信息获得"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "现货合约代码"), F("trade_date", "str", "Y", "交易日"), F("close", "float", "Y", "收盘点(元/克)"), F("open", "float", "Y", "开盘点(元/克)"), F("high", "float", "Y", "最高点(元/克)"), F("low", "float", "Y", "最低点(元/克)"), F("price_avg", "float", "Y", "加权平均价(元/克)"), F("change", "float", "Y", "涨跌点位(元/克)"), F("pct_change", "float", "Y", "涨跌幅"), F("vol", "float", "Y", "成交量(千克)"), F("amount", "float", "Y", "成交金额(元)"), F("oi", "float", "Y", "市场持仓"), F("settle_vol", "float", "Y", "交收量"), F("settle_dire", "str", "Y", "持仓方向") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_undl", "opt_undl", 542, "期权品种", "期权数据",
            "获取期权品种数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "期权品种代码"), F("opt_status", "str", "N", "上市状态"), F("exchange", "str", "N", "交易所") },
            new[] { F("ts_code", "str", "Y", "期权品种"), F("undl_code", "str", "Y", "标的代码"), F("ulacode", "str", "Y", "原始品种码"), F("undl_name", "str", "Y", "标的名称"), F("opt_name", "str", "Y", "期权名称"), F("effect_date", "str", "Y", "生效日期 YYYYMMDD"), F("out_date", "str", "Y", "剔除日期 YYYYMMDD"), F("exchange", "str", "Y", "交易所:SSE上交所;SZSE深交所;CZCE 郑州商品交易所;SHFE 上海期货交易所;DCE 大连商品交易所;CFFEX 中国金融期货交易所"), F("call_put", "str", "Y", "合约类型：认购和认沽 认购 认沽"), F("opt_type", "str", "Y", "品种类型：股票期权 ETF期权 商品期货期权 股指期权"), F("contract_size", "float", "Y", "合约单位 (股指:元/点，ETF:份)"), F("order_unit", "str", "Y", "申报单位 报价单位"), F("expire_month_rule", "str", "Y", "到期月份规则"), F("strike_rule", "str", "Y", "行权价规则"), F("exercise_type", "str", "Y", "行权方式：欧式 美式 百慕大式"), F("settle_type", "str", "Y", "交割方式：实物交割 现金结算"), F("exercise_date_desc", "str", "Y", "行权日描述"), F("trade_time_desc", "str", "Y", "交易时间描述"), F("tick", "float", "Y", "最小报价单位"), F("price_limit_rule", "str", "Y", "涨跌幅限制规则"), F("opt_status", "str", "Y", "状态：L正常 P暂停 D终止"), F("contract_size_unit", "str", "Y", "合约单位：千克 吨 份 桶 克") },
            "ts_code,exchange", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_basic", "opt_basic", 158, "期权合约信息", "期权数据",
            "获取期权合约信息数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "TS期权代码"), F("exchange", "str", "N", "交易所代码 （包括上交所SSE等交易所）"), F("list_date", "str", "N", "上市交易日"), F("opt_code", "str", "N", "标准合约代码，OP+期货合约TS_CODE，如棕榈油2207合约，输入OPP2207.DCE"), F("call_put", "str", "N", "期权类型") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("symbol", "str", "Y", "交易代码"), F("exchange", "str", "Y", "交易市场"), F("name", "str", "Y", "合约名称"), F("per_unit", "str", "Y", "合约单位"), F("opt_code", "str", "Y", "标的合约代码"), F("opt_type", "str", "Y", "合约类型"), F("call_put", "str", "Y", "期权类型"), F("exercise_type", "str", "Y", "行权方式"), F("exercise_price", "float", "Y", "行权价格，经过除权除息调整"), F("opt_multiplier", "float", "Y", "合约单位，经过除权除息调整"), F("s_month", "str", "Y", "结算月"), F("maturity_date", "str", "Y", "到期日"), F("list_price", "float", "Y", "挂牌基准价"), F("list_date", "str", "Y", "开始交易日期"), F("delist_date", "str", "Y", "最后交易日期"), F("last_edate", "str", "Y", "最后行权日期"), F("last_ddate", "str", "Y", "最后交割日期"), F("quote_unit", "str", "Y", "报价单位"), F("min_price_chg", "str", "Y", "最小价格波幅") },
            "ts_code,exchange", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_daily", "opt_daily", 159, "期权日线行情", "期权数据",
            "获取期权日线行情数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS合约代码（输入代码或时间至少任意一个参数）"), F("trade_date", "str", "N", "交易日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("exchange", "str", "N", "交易所(SSE/SZSE/CFFEX/DCE/SHFE/CZCE）") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("trade_date", "str", "Y", "交易日期"), F("exchange", "str", "Y", "交易市场"), F("pre_settle", "float", "Y", "昨结算价"), F("pre_close", "float", "Y", "前收盘价"), F("open", "float", "Y", "开盘价"), F("high", "float", "Y", "最高价"), F("low", "float", "Y", "最低价"), F("close", "float", "Y", "收盘价"), F("settle", "float", "Y", "结算价"), F("vol", "float", "Y", "成交量(手)"), F("amount", "float", "Y", "成交金额(万元)"), F("oi", "float", "Y", "持仓量(手)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_factor", "opt_factor", 543, "期权风险指标日报", "期权数据",
            "获取期权风险指标日报数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "合约代码"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD）"), F("call_put", "str", "N", "期权类型:认购/认沽"), F("start_date", "str", "N", "开始日期（格式：YYYYMMDD）"), F("end_date", "str", "N", "结束日期（格式：YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "合约代码"), F("trade_date", "str", "Y", "交易日期（格式：YYYYMMDD）"), F("contract_name", "str", "Y", "合约简称"), F("contract_id", "str", "Y", "交易所合约编码"), F("symbol", "str", "Y", "交易代码"), F("call_put", "str", "Y", "期权类型：认购/认沽"), F("delta", "float", "Y", "Delta系数：标的价格变动对期权价格的影响"), F("gamma", "float", "Y", "Gamma系数：标的价格变动对Delta的变化率"), F("theta", "float", "Y", "Theta系数：时间流逝对期权价格的影响（通常为负）"), F("vega", "float", "Y", "Vega系数：隐含波动率变动对期权价格的影响"), F("rho", "float", "Y", "Rho系数：无风险利率变动对期权价格的影响") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_mkt_d", "opt_mkt_d", 544, "期权交易日报", "期权数据",
            "获取期权交易日报数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "标的代码"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD）"), F("exchange", "str", "N", "交易所:SSE上交所;SZSE深交所"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "标的代码"), F("trade_date", "str", "Y", "交易日期（格式：YYYYMMDD）"), F("underlying_name", "str", "Y", "标的名称"), F("exchange", "str", "Y", "交易所：SSE上交所 SZSE深交所"), F("contract_num", "str", "Y", "合约数量（仅上交所披露）"), F("total_amount", "float", "Y", "总成交额（万元）"), F("total_vol", "float", "Y", "总成交量（张）"), F("call_vol", "float", "Y", "认购成交量（张）"), F("put_vol", "float", "Y", "认沽成交量（张）"), F("put_call_vol_ratio", "float", "Y", "认沽认购成交比（%），PCR量比"), F("oi_total", "float", "Y", "未平仓合约总数（持仓总量）"), F("oi_call", "float", "Y", "未平仓认购量"), F("oi_put", "float", "Y", "未平仓认沽量"), F("put_call_oi_ratio", "float", "Y", "认沽认购未平仓比（%），深交所披露，上交所自算") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_mkt_m", "opt_mkt_m", 545, "期权交易月报", "期权数据",
            "获取期权交易月报数据。", "6000积分",
            new[] { F("month", "str", "N", "统计月份（格式：YYYYMM）"), F("ts_code", "str", "N", "标的代码"), F("exchange", "str", "N", "交易所:SSE上交所;SZSE深交所"), F("start_month", "str", "N", "起始月度"), F("end_month", "str", "N", "结束月度") },
            new[] { F("ts_code", "str", "Y", "合约代码"), F("month", "str", "Y", "统计月份（格式：YYYYMM）"), F("underlying_name", "str", "Y", "标的名称"), F("exchange", "str", "Y", "交易所：SSE上交所;SZSE深交所"), F("contract_num", "str", "Y", "合约数量（仅上交所披露）"), F("total_amount", "float", "Y", "总成交额（万元）"), F("total_vol", "float", "Y", "总成交量（张）"), F("call_vol", "float", "Y", "认购成交量（张）"), F("put_vol", "float", "Y", "认沽成交量（张）"), F("put_call_vol_ratio", "float", "Y", "认沽认购成交比（%），PCR量比"), F("oi_total", "float", "Y", "未平仓合约总数（持仓总量）"), F("oi_call", "float", "Y", "未平仓认购量"), F("oi_put", "float", "Y", "未平仓认沽量"), F("put_call_oi_ratio", "float", "Y", "认沽认购未平仓比（%），深交所披露，上交所自算") },
            "ts_code,month", "month",
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_vol_org", "opt_vol_org", 546, "期权经营机构交易", "期权数据",
            "获取期权经营机构交易数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "标的代码"), F("exchange", "str", "N", "交易所:SSE上交所;SZSE深交所"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD）"), F("start_date", "str", "N", "开始日期（格式：YYYYMMDD）"), F("end_date", "str", "N", "结束日期（格式：YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "标的代码"), F("trade_date", "str", "Y", "交易日期（格式：YYYYMMDD）"), F("underlying_name", "str", "Y", "标的名称"), F("exchange", "str", "Y", "交易所"), F("call_put", "str", "Y", "期权类型：认购/认沽"), F("total_trade_vol", "float", "Y", "该标的该类型总成交量(张)"), F("rank_no", "None", "Y", "名次：1~5"), F("org_name", "str", "Y", "期权经营机构名称"), F("trade_vol", "float", "Y", "机构交易量(张)"), F("vol_ratio", "float", "Y", "成交量占比(%)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_oi_org", "opt_oi_org", 547, "期权经营机构持仓", "期权数据",
            "获取期权经营机构持仓数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "标的代码"), F("exchange", "str", "N", "交易所:SSE上交所;SZSE深交所"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD）"), F("start_date", "str", "N", "开始日期（格式：YYYYMMDD）"), F("end_date", "str", "N", "结束日期（格式：YYYYMMDD）") },
            new[] { F("ts_code", "str", "Y", "标的代码"), F("trade_date", "str", "Y", "交易日期（格式：YYYYMMDD）"), F("underlying_name", "str", "Y", "标的名称"), F("exchange", "str", "Y", "交易所"), F("call_put", "str", "Y", "期权类型:认购/认沽"), F("total_hold_vol", "float", "Y", "总持仓量(张)"), F("rank_no", "str", "Y", "名次1-5"), F("org_name", "str", "Y", "期权经营机构名称"), F("hold_vol", "float", "Y", "机构持仓量(张)"), F("vol_ratio", "float", "Y", "持仓占比(%)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "opt_rank_org", "opt_rank_org", 548, "期权持仓排名", "期权数据",
            "获取期权持仓排名数据。", "6000积分",
            new[] { F("ts_code", "str", "N", "期权合约代码"), F("trade_date", "str", "N", "交易日期（格式：YYYYMMDD）"), F("start_date", "str", "N", "开始日期（格式：YYYYMMDD）"), F("end_date", "str", "N", "结束日期（格式：YYYYMMDD）"), F("undl_code", "str", "N", "品种代码") },
            new[] { F("ts_code", "str", "Y", "期权合约代码"), F("trade_date", "str", "Y", "交易日期（格式：YYYYMMDD）"), F("exchange", "str", "Y", "交易所:CFFEX"), F("stat_dim", "str", "Y", "统计维度:UNDERLYING/SERIES/CONTRACT"), F("opt_code", "str", "Y", "合约代码"), F("undl_code", "str", "Y", "品种代码"), F("contract_type", "str", "Y", "合约类型:合计/认购/认沽"), F("indicator_code", "str", "Y", "统计指标:成交量排名/持仓量排名/持买单量排名/持卖单量排名"), F("rank_no", "str", "Y", "会员排名;合计行为0"), F("member_name", "str", "Y", "会员简称"), F("indicator_value", "float", "Y", "统计量(手/张)"), F("change_value", "float", "Y", "比上交易日增减") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cb_daily", "cb_daily", 187, "可转债历史日线", "债券专题",
            "获取可转债历史日线数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("trade_date", "str", "N", "交易日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "转债代码"), F("trade_date", "str", "Y", "交易日期"), F("pre_close", "float", "Y", "昨收盘价(元)"), F("open", "float", "Y", "开盘价(元)"), F("high", "float", "Y", "最高价(元)"), F("low", "float", "Y", "最低价(元)"), F("close", "float", "Y", "收盘价(元)"), F("change", "float", "Y", "涨跌(元)"), F("pct_chg", "float", "Y", "涨跌幅(%)"), F("vol", "float", "Y", "成交量(手)"), F("amount", "float", "Y", "成交金额(万元)"), F("bond_value", "float", "N", "纯债价值"), F("bond_over_rate", "float", "N", "纯债溢价率(%)"), F("cb_value", "float", "N", "转股价值"), F("cb_over_rate", "float", "N", "转股溢价率(%)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cb_basic", "cb_basic", 185, "可转债基础信息", "债券专题",
            "获取可转债基础信息数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "转债代码"), F("list_date", "str", "N", "上市日期"), F("exchange", "str", "N", "上市交易所") },
            new[] { F("ts_code", "str", "Y", "转债代码"), F("bond_full_name", "str", "Y", "转债名称"), F("bond_short_name", "str", "Y", "转债简称"), F("cb_code", "str", "Y", "转股申报代码"), F("cb_type", "str", "Y", "转债类型: CB-可转债,EB-可交换债"), F("stk_code", "str", "Y", "正股代码"), F("stk_short_name", "str", "Y", "正股简称"), F("maturity", "float", "Y", "发行期限（年）"), F("par", "float", "Y", "面值"), F("issue_price", "float", "Y", "发行价格"), F("issue_size", "float", "Y", "发行总额（元）"), F("remain_size", "float", "Y", "债券余额（元）"), F("value_date", "str", "Y", "起息日期"), F("maturity_date", "str", "Y", "到期日期"), F("rate_type", "str", "Y", "利率类型"), F("coupon_rate", "float", "Y", "票面利率（%）"), F("add_rate", "float", "Y", "补偿利率（%）"), F("pay_per_year", "int", "Y", "年付息次数"), F("list_date", "str", "Y", "上市日期"), F("delist_date", "str", "Y", "摘牌日"), F("exchange", "str", "Y", "上市交易所"), F("conv_start_date", "str", "Y", "转股起始日"), F("conv_end_date", "str", "Y", "转股截止日"), F("conv_stop_date", "str", "Y", "停止转股日(提前到期)"), F("first_conv_price", "float", "Y", "初始转股价"), F("conv_price", "float", "Y", "最新转股价"), F("rate_clause", "str", "Y", "利率说明"), F("put_clause", "str", "N", "回售条款"), F("maturity_call_price", "float", "N", "到期赎回价格(含税)"), F("maturity_put_price", "float", "N", "到期赎回价格(含税)[更名停用，请使用maturity_call_price]"), F("call_clause", "str", "N", "赎回条款"), F("reset_clause", "str", "N", "特别向下修正条款"), F("conv_clause", "str", "N", "转股条款"), F("guarantor", "str", "N", "担保人"), F("guarantee_type", "str", "N", "担保方式"), F("issue_rating", "str", "N", "发行信用等级"), F("newest_rating", "str", "N", "最新信用等级"), F("rating_comp", "str", "N", "最新评级机构") },
            "ts_code,exchange", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "cb_issue", "cb_issue", 186, "可转债发行", "债券专题",
            "获取可转债发行数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("ann_date", "str", "N", "发行公告日"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期") },
            new[] { F("ts_code", "str", "Y", "转债代码"), F("ann_date", "str", "Y", "发行公告日"), F("res_ann_date", "str", "Y", "发行结果公告日"), F("plan_issue_size", "float", "Y", "计划发行总额（元）"), F("issue_size", "float", "Y", "发行总额（元）"), F("issue_price", "float", "Y", "发行价格"), F("issue_type", "str", "Y", "发行方式"), F("issue_cost", "float", "N", "发行费用（元）"), F("onl_code", "str", "Y", "网上申购代码"), F("onl_name", "str", "Y", "网上申购简称"), F("onl_date", "str", "Y", "网上发行日期"), F("onl_size", "float", "Y", "网上发行总额（张）"), F("onl_pch_vol", "float", "Y", "网上发行有效申购数量（张）"), F("onl_pch_num", "int", "Y", "网上发行有效申购户数"), F("onl_pch_excess", "float", "Y", "网上发行超额认购倍数"), F("onl_winning_rate", "float", "N", "网上发行中签率（%）"), F("shd_ration_code", "str", "Y", "老股东配售代码"), F("shd_ration_name", "str", "Y", "老股东配售简称"), F("shd_ration_date", "str", "Y", "老股东配售日"), F("shd_ration_record_date", "str", "Y", "老股东配售股权登记日"), F("shd_ration_pay_date", "str", "Y", "老股东配售缴款日"), F("shd_ration_price", "float", "Y", "老股东配售价格"), F("shd_ration_ratio", "float", "Y", "老股东配售比例"), F("shd_ration_size", "float", "Y", "老股东配售数量（张）"), F("shd_ration_vol", "float", "N", "老股东配售有效申购数量（张）"), F("shd_ration_num", "int", "N", "老股东配售有效申购户数"), F("shd_ration_excess", "float", "N", "老股东配售超额认购倍数"), F("offl_size", "float", "Y", "网下发行总额（张）"), F("offl_deposit", "float", "N", "网下发行定金比例（%）"), F("offl_pch_vol", "float", "N", "网下发行有效申购数量（张）"), F("offl_pch_num", "int", "N", "网下发行有效申购户数"), F("offl_pch_excess", "float", "N", "网下发行超额认购倍数"), F("offl_winning_rate", "float", "N", "网下发行中签率"), F("lead_underwriter", "str", "N", "主承销商"), F("lead_underwriter_vol", "float", "N", "主承销商包销数量（张）") },
            "ts_code,ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cb_call", "cb_call", 269, "可转债赎回信息", "债券专题",
            "获取可转债赎回信息数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "转债代码，支持多值输入"), F("ann_date", "str", "N", "公告日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期") },
            new[] { F("ts_code", "str", "Y", "转债代码"), F("call_type", "str", "Y", "赎回类型：到赎、强赎"), F("is_call", "str", "Y", "是否赎回：已满足强赎条件、公告提示强赎、公告实施强赎、公告到期赎回、公告不强赎"), F("ann_date", "str", "Y", "公告/提示日期"), F("call_date", "str", "Y", "赎回日期"), F("call_price", "float", "Y", "赎回价格(含税，元/张)"), F("call_price_tax", "float", "Y", "赎回价格(扣税，元/张)"), F("call_vol", "float", "Y", "赎回债券数量(张)"), F("call_amount", "float", "Y", "赎回金额(万元)"), F("payment_date", "str", "Y", "行权后款项到账日"), F("call_reg_date", "str", "Y", "赎回登记日") },
            "ts_code,ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cb_rate", "cb_rate", 305, "可转债票面利率", "债券专题",
            "获取可转债票面利率数据。", "5000积分",
            new[] { F("ts_code", "str", "Y", "转债代码，支持多值输入") },
            new[] { F("ts_code", "str", "Y", "转债代码"), F("rate_freq", "int", "N", "付息频率(次/年)"), F("rate_start_date", "str", "N", "付息开始日期"), F("rate_end_date", "str", "N", "付息结束日期"), F("coupon_rate", "float", "N", "票面利率(%)") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "top10_cb_holders", "top10_cb_holders", 459, "可转债十大持有人", "债券专题",
            "获取可转债十大持有人数据。", "5000积分",
            new[] { F("ts_code", "str", "Y", "TS代码，支持多值输入，如110059.SH,110060.SH"), F("period", "str", "N", "报告期（YYYYMMDD格式，年中和年报日期，如20240630,20251231）"), F("start_date", "str", "N", "报告期开始日期"), F("end_date", "str", "N", "报告期结束日期") },
            new[] { F("ts_code", "str", "Y", "转债代码"), F("end_date", "str", "Y", "报告期"), F("holder_rank", "int", "Y", "持有排名"), F("holder_name", "str", "Y", "持有人名称"), F("hold_amount", "float", "Y", "持有数量(万张)"), F("hold_ratio", "float", "Y", "持有比例(%)") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cb_factor_pro", "cb_factor_pro", 392, "可转债技术面因子(专业版)", "债券专题",
            "获取可转债技术面因子(专业版)数据。", "8000积分",
            new[] { F("ts_code", "str", "N", "可转债代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("trade_date", "str", "N", "交易日期") },
            new[] { F("ts_code", "str", "N", "可转债代码"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("trade_date", "str", "N", "交易日期") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cb_share", "cb_share", 247, "可转债转股结果", "债券专题",
            "获取可转债转股结果数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "转债代码，支持多值输入"), F("ann_date", "str", "Y", "公告日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "公告开始日期"), F("end_date", "str", "N", "公告结束日期") },
            new[] { F("ts_code", "str", "Y", "债券代码"), F("bond_short_name", "str", "Y", "债券简称"), F("publish_date", "str", "Y", "公告日期"), F("end_date", "str", "Y", "统计截止日期"), F("issue_size", "float", "Y", "可转债发行总额"), F("convert_price_initial", "float", "Y", "初始转换价格"), F("convert_price", "float", "Y", "本次转换价格"), F("convert_val", "float", "Y", "本次转股金额"), F("convert_vol", "float", "Y", "本次转股数量"), F("convert_ratio", "float", "Y", "本次转股比例"), F("acc_convert_val", "float", "Y", "累计转股金额"), F("acc_convert_vol", "float", "Y", "累计转股数量"), F("acc_convert_ratio", "float", "Y", "累计转股比例"), F("remain_size", "float", "Y", "可转债剩余金额"), F("total_shares", "float", "Y", "转股后总股本") },
            "ts_code,end_date", "end_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cb_rating", "cb_rating", 458, "可转债债券评级", "债券专题",
            "获取可转债债券评级数据。", "2000积分",
            new[] { F("ts_code", "str", "Y", "转债代码，支持多值输入") },
            new[] { F("ts_code", "str", "Y", "转债代码"), F("ann_date", "str", "Y", "评级发布日期"), F("rating_date", "str", "Y", "评级日期"), F("rating_com_name", "str", "Y", "评级机构"), F("rating_way", "str", "Y", "评级方式"), F("rating_type", "str", "Y", "评级类别"), F("rating", "str", "Y", "信用等级"), F("rating_outlook", "str", "Y", "评级展望") },
            "ts_code,ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "repo_daily", "repo_daily", 256, "债券回购日行情", "债券专题",
            "获取债券回购日行情数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("trade_date", "str", "N", "交易日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("trade_date", "str", "Y", "交易日期"), F("repo_maturity", "str", "Y", "期限品种"), F("pre_close", "float", "Y", "前收盘(%)"), F("open", "float", "Y", "开盘价(%)"), F("high", "float", "Y", "最高价(%)"), F("low", "float", "Y", "最低价(%)"), F("close", "float", "Y", "收盘价(%)"), F("weight", "float", "Y", "加权价(%)"), F("weight_r", "float", "Y", "加权价(利率债)(%)"), F("amount", "float", "Y", "成交金额(万元)"), F("num", "int", "Y", "成交笔数(笔)") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "bc_otcqt", "bc_otcqt", 322, "柜台流通式债券报价", "债券专题",
            "获取柜台流通式债券报价数据。", "500积分",
            new[] { F("trade_date", "str", "N", "交易日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("ts_code", "str", "N", "TS代码"), F("bank", "str", "N", "报价机构") },
            new[] { F("trade_date", "str", "N", "报价日期"), F("qt_time", "str", "N", "报价时间"), F("bank", "str", "N", "报价机构"), F("ts_code", "str", "N", "债券编码"), F("name", "str", "N", "债券简称"), F("maturity", "str", "N", "期限"), F("remain_maturity", "str", "N", "剩余期限"), F("bond_type", "str", "N", "债券类型"), F("coupon_rate", "float", "N", "票面利率（%）"), F("buy_price", "float", "N", "投资者买入全价"), F("sell_price", "float", "N", "投资者卖出全价"), F("buy_yield", "float", "N", "投资者买入到期收益率（%）"), F("sell_yield", "float", "N", "投资者卖出到期收益率（%）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "bc_bestotcqt", "bc_bestotcqt", 323, "柜台流通式债券最优报价", "债券专题",
            "获取柜台流通式债券最优报价数据。", "500积分",
            new[] { F("trade_date", "str", "N", "报价日期(YYYYMMDD格式，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("ts_code", "str", "N", "TS代码") },
            new[] { F("trade_date", "str", "N", "报价日期"), F("ts_code", "str", "N", "债券编码"), F("name", "str", "N", "债券简称"), F("remain_maturity", "str", "N", "剩余期限"), F("bond_type", "str", "N", "债券类型"), F("best_buy_bank", "str", "N", "最优报买价方"), F("best_buy_yield", "float", "N", "投资者最优买入价到期收益率（%）"), F("best_buy_price", "float", "Y", "投资者最优买入全价"), F("best_sell_bank", "str", "N", "最优卖报价方"), F("best_sell_yield", "float", "N", "投资者最优卖出价到期收益率（%）"), F("best_sell_price", "float", "Y", "投资者最优卖出全价") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "bond_blk", "bond_blk", 271, "大宗交易", "债券专题",
            "获取大宗交易数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "债券代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "债券代码"), F("name", "str", "Y", "债券名称"), F("price", "float", "Y", "成交价（元）"), F("vol", "float", "Y", "累计成交数量（万股/万份/万张/万手）"), F("amount", "float", "Y", "累计成交金额（万元）") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "bond_blk_detail", "bond_blk_detail", 272, "大宗交易明细", "债券专题",
            "获取大宗交易明细数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "债券代码"), F("trade_date", "str", "N", "交易日期（YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("ts_code", "str", "Y", "债券代码"), F("name", "str", "Y", "债券名称"), F("price", "float", "Y", "成交价（元）"), F("vol", "float", "Y", "成交数量（万股/万份/万张/万手）"), F("amount", "float", "Y", "成交金额（万元）"), F("buy_dp", "str", "Y", "买方营业部"), F("sell_dp", "str", "Y", "卖方营业部") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "eco_cal", "eco_cal", 233, "全球财经事件", "债券专题",
            "获取全球财经事件数据。", "2000积分",
            new[] { F("date", "str", "N", "日期（YYYYMMDD格式）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("currency", "str", "N", "货币代码"), F("country", "str", "N", "国家（比如：中国、美国）"), F("event", "str", "N", "事件 （支持模糊匹配： *非农*）") },
            new[] { F("date", "str", "Y", "日期"), F("time", "str", "Y", "时间"), F("currency", "str", "Y", "货币代码"), F("country", "str", "Y", "国家"), F("event", "str", "Y", "经济事件"), F("value", "str", "Y", "今值"), F("pre_value", "str", "Y", "前值"), F("fore_value", "str", "Y", "预测值") },
            "date,currency", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fx_midrate", "fx_midrate", 517, "人民币汇率中间价", "外汇数据",
            "获取人民币汇率中间价数据。", "2000积分",
            new[] { F("trade_date", "str", "N", "日期（格式：YYYYMMDD，下同）"), F("ts_code", "str", "N", "货币对（例如：CNYUSD，具体列表参考下面详细说明）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("trade_date", "str", "Y", "日期，YYYYMMDD，对应官网「日期」"), F("ts_code", "str", "Y", "币对：直接标价为外币+CNY（如USDCNY，单位：人民币/100外币）；间接标价为CNY+外币（如CNYMYR，单位：外币/100人民币）"), F("mid_rate", "float", "Y", "汇率中间价，官网原值；单位随TS_CODE标价规则") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fx_obasic", "fx_obasic", 178, "外汇基础信息（海外）", "外汇数据",
            "获取外汇基础信息（海外）数据。", "2000积分",
            new[] { F("exchange", "str", "N", "交易商"), F("classify", "str", "N", "分类"), F("ts_code", "str", "N", "TS代码") },
            new[] { F("ts_code", "str", "Y", "外汇代码"), F("name", "str", "Y", "名称"), F("classify", "str", "Y", "分类"), F("exchange", "str", "Y", "交易商"), F("min_unit", "float", "Y", "最小交易单位"), F("max_unit", "float", "Y", "最大交易单位"), F("pip", "float", "Y", "点"), F("pip_cost", "float", "Y", "点值"), F("traget_spread", "float", "Y", "目标差价"), F("min_stop_distance", "float", "Y", "最小止损距离（点子）"), F("trading_hours", "str", "Y", "交易时间"), F("break_time", "str", "Y", "休市时间") },
            "ts_code,exchange", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "fx_daily", "fx_daily", 179, "外汇日线行情", "外汇数据",
            "获取外汇日线行情数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("trade_date", "str", "N", "交易日期（GMT，日期是格林尼治时间，比北京时间晚一天）"), F("start_date", "str", "N", "开始日期（GMT）"), F("end_date", "str", "N", "结束日期（GMT）"), F("exchange", "str", "N", "交易商，目前只有FXCM") },
            new[] { F("ts_code", "str", "Y", "外汇代码"), F("trade_date", "str", "Y", "交易日期"), F("bid_open", "float", "Y", "买入开盘价"), F("bid_close", "float", "Y", "买入收盘价"), F("bid_high", "float", "Y", "买入最高价"), F("bid_low", "float", "Y", "买入最低价"), F("ask_open", "float", "Y", "卖出开盘价"), F("ask_close", "float", "Y", "卖出收盘价"), F("ask_high", "float", "Y", "卖出最高价"), F("ask_low", "float", "Y", "卖出最低价"), F("tick_qty", "int", "Y", "报价笔数"), F("exchange", "str", "N", "交易商") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fx_reserves", "fx_reserves", 520, "外汇储备", "外汇数据",
            "获取外汇储备数据。", "5000积分",
            new[] { F("month", "str", "N", "月份（格式：YYYYMM）"), F("start_date", "str", "N", "开始月份（格式：YYYYMM）"), F("end_date", "str", "N", "结束月份（格式：YYYYMM）") },
            new[] { F("month", "str", "Y", "统计月份，YYYYMM，如202601"), F("ann_date", "str", "Y", "公告/发布日期，YYYYMMDD"), F("fc_res_usd", "float", "Y", "外汇储备，单位：亿美元"), F("fc_res_sdr", "float", "Y", "外汇储备，单位：亿SDR"), F("usd_sdr", "float", "Y", "当月USD/SDR折算汇率，来源IMF") },
            "ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "gold_reserves", "gold_reserves", 521, "黄金储备", "外汇数据",
            "获取黄金储备数据。", "5000积分",
            new[] { F("month", "str", "N", "月份（格式：YYYYMM）"), F("start_date", "str", "N", "开始月份（格式：YYYYMM）"), F("end_date", "str", "N", "结束月份（格式：YYYYMM）") },
            new[] { F("month", "str", "Y", "统计月份，YYYYMM，如202601"), F("ann_date", "str", "Y", "公告/发布日期，YYYYMMDD，取页面PubDate"), F("gold_usd", "float", "Y", "黄金储备市值，单位：亿美元"), F("gold_sdr", "float", "Y", "黄金储备市值，单位：亿SDR"), F("usd_sdr", "float", "Y", "当月USD/SDR折算汇率，来源IMF"), F("gold_oz", "float", "Y", "黄金持有量，单位：万盎司") },
            "ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "sdr_reserves", "sdr_reserves", 522, "特别提款权", "外汇数据",
            "获取特别提款权数据。", "5000积分",
            new[] { F("month", "str", "N", "月份（格式：YYYYMM）"), F("start_date", "str", "N", "开始月份（格式：YYYYMM）"), F("end_date", "str", "N", "结束月份（格式：YYYYMM）") },
            new[] { F("month", "str", "Y", "统计月份，YYYYMM，如202601"), F("ann_date", "str", "Y", "公告/发布日期，YYYYMMDD，取页面PubDate"), F("sdr_usd", "float", "Y", "特别提款权，单位：亿美元"), F("sdr_sdr", "float", "Y", "特别提款权，单位：亿SDR"), F("usd_sdr", "float", "Y", "当月USD/SDR折算汇率，来源IMF") },
            "ann_date", "ann_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "hk_basic", "hk_basic", 191, "港股基础信息", "港股数据",
            "获取港股基础信息数据。", "2000积分",
            new[] { F("ts_code", "str", "N", "TS代码"), F("list_status", "str", "N", "上市状态 L上市 D退市 P暂停上市 ，默认L") },
            new[] { F("ts_code", "str", "Y", "TS代码"), F("name", "str", "Y", "股票简称"), F("fullname", "str", "Y", "公司全称"), F("enname", "str", "Y", "英文名称"), F("cn_spell", "str", "Y", "拼音"), F("market", "str", "Y", "市场类别"), F("list_status", "str", "Y", "上市状态"), F("list_date", "str", "Y", "上市日期"), F("delist_date", "str", "Y", "退市日期"), F("trade_unit", "float", "Y", "交易单位"), F("isin", "str", "Y", "ISIN代码"), F("curr_type", "str", "Y", "货币代码") },
            "ts_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "hk_tradecal", "hk_tradecal", 250, "港股交易日历", "港股数据",
            "获取港股交易日历数据。", "2000积分",
            new[] { F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("is_open", "str", "N", "是否交易 '0'休市 '1'交易") },
            new[] { F("cal_date", "str", "Y", "日历日期"), F("is_open", "int", "Y", "是否交易 '0'休市 '1'交易"), F("pretrade_date", "str", "Y", "上一个交易日") },
            "cal_date", "cal_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_basic", "us_basic", 252, "美股基础信息", "美股数据",
            "获取美股基础信息数据。", "120积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("classify", "str", "N", "股票分类"), F("list_stauts", "str", "N", "上市状态"), F("exchange", "str", "N", "交易所"), F("offset", "str", "N", "开始行数"), F("limit", "str", "N", "每页最大行数") },
            new[] { F("ts_code", "str", "Y", "美股代码"), F("name", "str", "Y", "中文名称"), F("enname", "str", "N", "英文名称"), F("classify", "str", "Y", "分类:ADR-美国存托凭证；GDR-全球存托凭证；EQ-普通股；PF-优先股"), F("list_status", "str", "N", "上市状态 L上市 D退市 G过会未交易 P暂停上市 UN未上市"), F("list_date", "str", "Y", "上市日期"), F("delist_date", "str", "Y", "退市日期"), F("exchange", "str", "N", "交易所") },
            "ts_code,exchange", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "us_tradecal", "us_tradecal", 253, "美股交易日历", "美股数据",
            "获取美股交易日历数据。", "5000积分",
            new[] { F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("is_open", "str", "N", "是否交易") },
            new[] { F("cal_date", "str", "Y", "日历日期"), F("is_open", "int", "Y", "是否交易 '0'休市 '1'交易"), F("pretrade_date", "str", "Y", "上一个交易日") },
            "cal_date", "cal_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_etf_basic", "us_etf_basic", 504, "美股ETF列表", "美股数据",
            "获取美股ETF列表数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "基金代码"), F("list_date", "str", "Y", "上市日期"), F("list_status", "str", "Y", "上市状态    L上市 D退市 P待上市"), F("exchange", "str", "Y", "交易所 NASDAQ:纳斯达克交易所;NYSE:纽交所;NYSEARCA:纽交所(群岛);BZX:芝加哥期权;OTC。"), F("mgr_name", "str", "Y", "基金管理人名称") },
            new[] { F("ts_code", "str", "Y", "代码"), F("name", "str", "Y", "中文名称"), F("enname", "str", "Y", "英文名称"), F("exchange", "str", "Y", "交易所 NASDAQ:纳斯达克交易所;NYSE:纽交所;NYSEARCA:纽交所(群岛);BZX:芝加哥期权;OTC。"), F("list_date", "str", "Y", "上市日期"), F("delist_date", "str", "Y", "退市日期"), F("list_status", "str", "Y", "上市状态    L上市 D退市 P待上市"), F("type", "str", "Y", "基金类型   ETF"), F("setup_country", "str", "Y", "注册国家"), F("mgr_name", "str", "Y", "基金管理人名称"), F("custod_name", "str", "Y", "基金托管人名称"), F("invest_goal", "str", "Y", "投资目标"), F("fund_class_oper", "str", "Y", "基金运作模 一般开放式"), F("fund_type", "str", "Y", "基金投资类型"), F("invest_field", "str", "Y", "基金投资范围"), F("invest_strat", "str", "Y", "投资策略"), F("divi_type", "str", "Y", "基金分红方式 现金分红；红利再投资"), F("divi_freq", "str", "Y", "基金分红频率"), F("index_code", "str", "Y", "ETF基准指数代码"), F("index_name", "str", "Y", "ETF基准指数中文全称"), F("curr_type", "str", "Y", "交易货币"), F("is_lever", "str", "Y", "是否日内杠杆"), F("lever_mult", "str", "Y", "杠杆倍数"), F("lever_adjust_freq", "str", "Y", "杠杆调整频率"), F("min_pur_redem_unit", "str", "Y", "最小申赎单位 份"), F("min_pur_redem_cost", "str", "Y", "最小申赎单位费用 元"), F("fund_desc", "str", "Y", "基金简介") },
            "ts_code,index_code", null,
            AlreadyExists: false),

        new TushareApiSpec(
            "cn_schedule", "cn_schedule", 461, "中国经济数据发布日程", "宏观经济",
            "获取中国经济数据发布日程数据。", "2000积分",
            new[] { F("m", "str", "N", "月份（YYYYMM）"), F("title", "str", "N", "发布数据") },
            new[] { F("month", "str", "Y", "月份YYYYMM"), F("publish_date", "str", "Y", "发布日期"), F("title", "str", "Y", "发布数据"), F("issuing_org", "str", "Y", "发布单位"), F("data_api", "str", "Y", "tushare对应接口") },
            "publish_date", "publish_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "shibor", "shibor", 149, "Shibor利率", "宏观经济",
            "获取Shibor利率数据。", "120积分",
            new[] { F("date", "str", "N", "日期 (日期输入格式：YYYYMMDD，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("date", "str", "Y", "日期"), F("on", "float", "Y", "隔夜") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "shibor_quote", "shibor_quote", 150, "Shibor报价数据", "宏观经济",
            "获取Shibor报价数据数据。", "120积分",
            new[] { F("date", "str", "N", "日期 (日期输入格式：YYYYMMDD，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("bank", "str", "N", "银行名称 （中文名称，例如 农业银行）") },
            new[] { F("date", "str", "Y", "日期"), F("bank", "str", "Y", "报价银行"), F("on_b", "float", "Y", "隔夜_Bid"), F("on_a", "float", "Y", "隔夜_Ask") },
            "bank,date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "shibor_lpr", "shibor_lpr", 151, "LPR贷款基础利率", "宏观经济",
            "获取LPR贷款基础利率数据。", "120积分",
            new[] { F("date", "str", "N", "日期  (日期输入格式：YYYYMMDD，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("date", "str", "Y", "日期") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "libor", "libor", 152, "Libor利率", "宏观经济",
            "获取Libor利率数据。", "120积分",
            new[] { F("date", "str", "N", "日期 (日期输入格式：YYYYMMDD，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("curr_type", "str", "N", "货币代码  (USD美元  EUR欧元  JPY日元  GBP英镑  CHF瑞郎，默认是USD)") },
            new[] { F("date", "str", "Y", "日期"), F("curr_type", "str", "Y", "货币"), F("on", "float", "Y", "隔夜") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "hibor", "hibor", 153, "Hibor利率", "宏观经济",
            "获取Hibor利率数据。", "120积分",
            new[] { F("date", "str", "N", "日期  (日期输入格式：YYYYMMDD，下同)"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("date", "str", "Y", "日期"), F("on", "float", "Y", "隔夜") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "wz_index", "wz_index", 173, "温州民间借贷利率", "宏观经济",
            "获取温州民间借贷利率数据。", "2000积分",
            new[] { F("date", "str", "N", "日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("date", "str", "Y", "日期"), F("comp_rate", "float", "Y", "温州民间融资综合利率指数 (%，下同)"), F("center_rate", "float", "Y", "民间借贷服务中心利率"), F("micro_rate", "float", "Y", "小额贷款公司放款利率"), F("cm_rate", "float", "Y", "民间资本管理公司融资价格"), F("sdb_rate", "float", "Y", "社会直接借贷利率"), F("om_rate", "float", "Y", "其他市场主体利率"), F("aa_rate", "float", "Y", "农村互助会互助金费率"), F("m1_rate", "float", "Y", "温州地区民间借贷分期限利率（一月期）"), F("m3_rate", "float", "Y", "温州地区民间借贷分期限利率（三月期）"), F("m6_rate", "float", "Y", "温州地区民间借贷分期限利率（六月期）"), F("m12_rate", "float", "Y", "温州地区民间借贷分期限利率（一年期）"), F("long_rate", "float", "Y", "温州地区民间借贷分期限利率（长期）") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "gz_index", "gz_index", 174, "广州民间借贷利率", "宏观经济",
            "获取广州民间借贷利率数据。", "2000积分",
            new[] { F("date", "str", "N", "日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期") },
            new[] { F("date", "str", "Y", "日期"), F("d10_rate", "float", "Y", "小额贷市场平均利率（十天） （单位：%，下同）"), F("m1_rate", "float", "Y", "小额贷市场平均利率（一月期）"), F("m3_rate", "float", "Y", "小额贷市场平均利率（三月期）"), F("m6_rate", "float", "Y", "小额贷市场平均利率（六月期）"), F("m12_rate", "float", "Y", "小额贷市场平均利率（一年期）"), F("long_rate", "float", "Y", "小额贷市场平均利率（长期）") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "cn_gdp", "cn_gdp", 227, "国内生产总值（GDP）", "国民经济",
            "获取国内生产总值（GDP）数据。", "600积分",
            new[] { F("q", "str", "N", "季度（2019Q1表示，2019年第一季度）"), F("start_q", "str", "N", "开始季度"), F("end_q", "str", "N", "结束季度"), F("fields", "str", "N", "指定输出字段（e.g. fields='quarter,gdp,gdp_yoy'）") },
            new[] { F("quarter", "str", "Y", "季度"), F("gdp", "float", "Y", "GDP累计值（亿元）"), F("gdp_yoy", "float", "Y", "当季同比增速（%）"), F("pi", "float", "Y", "第一产业累计值（亿元）"), F("pi_yoy", "float", "Y", "第一产业同比增速（%）"), F("si", "float", "Y", "第二产业累计值（亿元）"), F("si_yoy", "float", "Y", "第二产业同比增速（%）"), F("ti", "float", "Y", "第三产业累计值（亿元）"), F("ti_yoy", "float", "Y", "第三产业同比增速（%）") },
            "quarter", "quarter",
            AlreadyExists: false),

        new TushareApiSpec(
            "cn_cpi", "cn_cpi", 228, "居民消费价格指数（CPI）", "价格指数",
            "获取居民消费价格指数（CPI）数据。", "600积分",
            new[] { F("m", "str", "N", "月份（YYYYMM，下同），支持多个月份同时输入，逗号分隔"), F("start_m", "str", "N", "开始月份"), F("end_m", "str", "N", "结束月份") },
            new[] { F("month", "str", "Y", "月份YYYYMM"), F("nt_val", "float", "Y", "全国当月值"), F("nt_yoy", "float", "Y", "全国同比（%）"), F("nt_mom", "float", "Y", "全国环比（%）"), F("nt_accu", "float", "Y", "全国累计值"), F("town_val", "float", "Y", "城市当月值"), F("town_yoy", "float", "Y", "城市同比（%）"), F("town_mom", "float", "Y", "城市环比（%）"), F("town_accu", "float", "Y", "城市累计值"), F("cnt_val", "float", "Y", "农村当月值"), F("cnt_yoy", "float", "Y", "农村同比（%）"), F("cnt_mom", "float", "Y", "农村环比（%）"), F("cnt_accu", "float", "Y", "农村累计值") },
            "month", "month",
            AlreadyExists: false),

        new TushareApiSpec(
            "cn_ppi", "cn_ppi", 245, "工业生产者出厂价格指数（PPI）", "价格指数",
            "获取工业生产者出厂价格指数（PPI）数据。", "600积分",
            new[] { F("m", "str", "N", "月份（YYYYMM，下同），支持多个月份同时输入，逗号分隔"), F("start_m", "str", "N", "开始月份"), F("end_m", "str", "N", "结束月份") },
            new[] { F("month", "str", "Y", "月份YYYYMM"), F("ppi_yoy", "float", "Y", "PPI：全部工业品：当月同比"), F("ppi_mp_yoy", "float", "Y", "PPI：生产资料：当月同比"), F("ppi_mp_qm_yoy", "float", "Y", "PPI：生产资料：采掘业：当月同比"), F("ppi_mp_rm_yoy", "float", "Y", "PPI：生产资料：原料业：当月同比"), F("ppi_mp_p_yoy", "float", "Y", "PPI：生产资料：加工业：当月同比"), F("ppi_cg_yoy", "float", "Y", "PPI：生活资料：当月同比"), F("ppi_cg_f_yoy", "float", "Y", "PPI：生活资料：食品类：当月同比"), F("ppi_cg_c_yoy", "float", "Y", "PPI：生活资料：衣着类：当月同比"), F("ppi_cg_adu_yoy", "float", "Y", "PPI：生活资料：一般日用品类：当月同比"), F("ppi_cg_dcg_yoy", "float", "Y", "PPI：生活资料：耐用消费品类：当月同比"), F("ppi_mom", "float", "Y", "PPI：全部工业品：环比"), F("ppi_mp_mom", "float", "Y", "PPI：生产资料：环比"), F("ppi_mp_qm_mom", "float", "Y", "PPI：生产资料：采掘业：环比"), F("ppi_mp_rm_mom", "float", "Y", "PPI：生产资料：原料业：环比"), F("ppi_mp_p_mom", "float", "Y", "PPI：生产资料：加工业：环比"), F("ppi_cg_mom", "float", "Y", "PPI：生活资料：环比"), F("ppi_cg_f_mom", "float", "Y", "PPI：生活资料：食品类：环比"), F("ppi_cg_c_mom", "float", "Y", "PPI：生活资料：衣着类：环比"), F("ppi_cg_adu_mom", "float", "Y", "PPI：生活资料：一般日用品类：环比"), F("ppi_cg_dcg_mom", "float", "Y", "PPI：生活资料：耐用消费品类：环比"), F("ppi_accu", "float", "Y", "PPI：全部工业品：累计同比"), F("ppi_mp_accu", "float", "Y", "PPI：生产资料：累计同比"), F("ppi_mp_qm_accu", "float", "Y", "PPI：生产资料：采掘业：累计同比"), F("ppi_mp_rm_accu", "float", "Y", "PPI：生产资料：原料业：累计同比"), F("ppi_mp_p_accu", "float", "Y", "PPI：生产资料：加工业：累计同比"), F("ppi_cg_accu", "float", "Y", "PPI：生活资料：累计同比"), F("ppi_cg_f_accu", "float", "Y", "PPI：生活资料：食品类：累计同比"), F("ppi_cg_c_accu", "float", "Y", "PPI：生活资料：衣着类：累计同比"), F("ppi_cg_adu_accu", "float", "Y", "PPI：生活资料：一般日用品类：累计同比"), F("ppi_cg_dcg_accu", "float", "Y", "PPI：生活资料：耐用消费品类：累计同比") },
            "month", "month",
            AlreadyExists: false),

        new TushareApiSpec(
            "cn_m", "cn_m", 242, "货币供应量（月）", "金融",
            "获取货币供应量（月）数据。", "600积分",
            new[] { F("m", "str", "N", "月度（202001表示，2020年1月）"), F("start_m", "str", "N", "开始月度"), F("end_m", "str", "N", "结束月度"), F("fields", "str", "N", "指定输出字段（e.g. fields='month,m0,m1,m2'）") },
            new[] { F("month", "str", "Y", "月份YYYYMM"), F("m0", "float", "Y", "M0（亿元）"), F("m0_yoy", "float", "Y", "M0同比（%）"), F("m0_mom", "float", "Y", "M0环比（%）"), F("m1", "float", "Y", "M1（亿元）"), F("m1_yoy", "float", "Y", "M1同比（%）"), F("m1_mom", "float", "Y", "M1环比（%）"), F("m2", "float", "Y", "M2（亿元）"), F("m2_yoy", "float", "Y", "M2同比（%）"), F("m2_mom", "float", "Y", "M2环比（%）") },
            "month", "month",
            AlreadyExists: false),

        new TushareApiSpec(
            "sf_month", "sf_month", 310, "社融增量（月度）", "社会融资",
            "获取社融增量（月度）数据。", "2000积分",
            new[] { F("m", "str", "N", "月份（YYYYMM，下同），支持多个月份同时输入，逗号分隔"), F("start_m", "str", "N", "开始月份"), F("end_m", "str", "N", "结束月份") },
            new[] { F("month", "str", "Y", "月度"), F("inc_month", "float", "Y", "社融增量当月值（亿元）"), F("inc_cumval", "float", "Y", "社融增量累计值（亿元）"), F("stk_endval", "float", "Y", "社融存量期末值（万亿元）") },
            "month", "month",
            AlreadyExists: false),

        new TushareApiSpec(
            "cn_pmi", "cn_pmi", 325, "采购经理指数（PMI）", "景气度",
            "获取采购经理指数（PMI）数据。", "5000积分",
            new[] { F("m", "str", "N", "月度（202401表示，2024年1月）"), F("start_m", "str", "N", "开始月度"), F("end_m", "str", "N", "结束月度（e.g. fields='month,pmi010000,pmi010400'）") },
            new[] { F("month", "str", "N", "月份YYYYMM"), F("pmi010000", "float", "N", "制造业PMI"), F("pmi010100", "float", "N", "制造业PMI:企业规模/大型企业"), F("pmi010200", "float", "N", "制造业PMI:企业规模/中型企业"), F("pmi010300", "float", "N", "制造业PMI:企业规模/小型企业"), F("pmi010400", "float", "N", "制造业PMI:构成指数/生产指数"), F("pmi010401", "float", "N", "制造业PMI:构成指数/生产指数:企业规模/大型企业"), F("pmi010402", "float", "N", "制造业PMI:构成指数/生产指数:企业规模/中型企业"), F("pmi010403", "float", "N", "制造业PMI:构成指数/生产指数:企业规模/小型企业"), F("pmi010500", "float", "N", "制造业PMI:构成指数/新订单指数"), F("pmi010501", "float", "N", "制造业PMI:构成指数/新订单指数:企业规模/大型企业"), F("pmi010502", "float", "N", "制造业PMI:构成指数/新订单指数:企业规模/中型企业"), F("pmi010503", "float", "N", "制造业PMI:构成指数/新订单指数:企业规模/小型企业"), F("pmi010600", "float", "N", "制造业PMI:构成指数/供应商配送时间指数"), F("pmi010601", "float", "N", "制造业PMI:构成指数/供应商配送时间指数:企业规模/大型企业"), F("pmi010602", "float", "N", "制造业PMI:构成指数/供应商配送时间指数:企业规模/中型企业"), F("pmi010603", "float", "N", "制造业PMI:构成指数/供应商配送时间指数:企业规模/小型企业"), F("pmi010700", "float", "N", "制造业PMI:构成指数/原材料库存指数"), F("pmi010701", "float", "N", "制造业PMI:构成指数/原材料库存指数:企业规模/大型企业"), F("pmi010702", "float", "N", "制造业PMI:构成指数/原材料库存指数:企业规模/中型企业"), F("pmi010703", "float", "N", "制造业PMI:构成指数/原材料库存指数:企业规模/小型企业"), F("pmi010800", "float", "N", "制造业PMI:构成指数/从业人员指数"), F("pmi010801", "float", "N", "制造业PMI:构成指数/从业人员指数:企业规模/大型企业"), F("pmi010802", "float", "N", "制造业PMI:构成指数/从业人员指数:企业规模/中型企业"), F("pmi010803", "float", "N", "制造业PMI:构成指数/从业人员指数:企业规模/小型企业"), F("pmi010900", "float", "N", "制造业PMI:其他/新出口订单"), F("pmi011000", "float", "N", "制造业PMI:其他/进口"), F("pmi011100", "float", "N", "制造业PMI:其他/采购量"), F("pmi011200", "float", "N", "制造业PMI:其他/主要原材料购进价格"), F("pmi011300", "float", "N", "制造业PMI:其他/出厂价格"), F("pmi011400", "float", "N", "制造业PMI:其他/产成品库存"), F("pmi011500", "float", "N", "制造业PMI:其他/在手订单"), F("pmi011600", "float", "N", "制造业PMI:其他/生产经营活动预期"), F("pmi011700", "float", "N", "制造业PMI:分行业/装备制造业"), F("pmi011800", "float", "N", "制造业PMI:分行业/高技术制造业"), F("pmi011900", "float", "N", "制造业PMI:分行业/基础原材料制造业"), F("pmi012000", "float", "N", "制造业PMI:分行业/消费品制造业"), F("pmi020100", "float", "N", "非制造业PMI:商务活动"), F("pmi020101", "float", "N", "非制造业PMI:商务活动:分行业/建筑业"), F("pmi020102", "float", "N", "非制造业PMI:商务活动:分行业/服务业业"), F("pmi020200", "float", "N", "非制造业PMI:新订单指数"), F("pmi020201", "float", "N", "非制造业PMI:新订单指数:分行业/建筑业"), F("pmi020202", "float", "N", "非制造业PMI:新订单指数:分行业/服务业"), F("pmi020300", "float", "N", "非制造业PMI:投入品价格指数"), F("pmi020301", "float", "N", "非制造业PMI:投入品价格指数:分行业/建筑业"), F("pmi020302", "float", "N", "非制造业PMI:投入品价格指数:分行业/服务业"), F("pmi020400", "float", "N", "非制造业PMI:销售价格指数"), F("pmi020401", "float", "N", "非制造业PMI:销售价格指数:分行业/建筑业"), F("pmi020402", "float", "N", "非制造业PMI:销售价格指数:分行业/服务业"), F("pmi020500", "float", "N", "非制造业PMI:从业人员指数"), F("pmi020501", "float", "N", "非制造业PMI:从业人员指数:分行业/建筑业"), F("pmi020502", "float", "N", "非制造业PMI:从业人员指数:分行业/服务业"), F("pmi020600", "float", "N", "非制造业PMI:业务活动预期指数"), F("pmi020601", "float", "N", "非制造业PMI:业务活动预期指数:分行业/建筑业"), F("pmi020602", "float", "N", "非制造业PMI:业务活动预期指数:分行业/服务业"), F("pmi020700", "float", "N", "非制造业PMI:新出口订单"), F("pmi020800", "float", "N", "非制造业PMI:在手订单"), F("pmi020900", "float", "N", "非制造业PMI:存货"), F("pmi021000", "float", "N", "非制造业PMI:供应商配送时间"), F("pmi030000", "float", "N", "中国综合PMI:产出指数") },
            "month", "month",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_tycr", "us_tycr", 219, "国债收益率曲线利率", "国际宏观",
            "获取国债收益率曲线利率数据。", "120积分",
            new[] { F("date", "str", "N", "日期 （YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("fields", "str", "N", "指定输出字段（e.g. fields='m1,y1'）") },
            new[] { F("date", "str", "Y", "日期"), F("m1", "float", "Y", "1月期"), F("m2", "float", "Y", "2月期"), F("m3", "float", "Y", "3月期"), F("m4", "float", "Y", "4月期（数据从20221019开始）"), F("m6", "float", "Y", "6月期"), F("y1", "float", "Y", "1年期"), F("y2", "float", "Y", "2年期"), F("y3", "float", "Y", "3年期"), F("y5", "float", "Y", "5年期"), F("y7", "float", "Y", "7年期"), F("y10", "float", "Y", "10年期"), F("y20", "float", "Y", "20年期"), F("y30", "float", "Y", "30年期") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_trycr", "us_trycr", 220, "国债实际收益率曲线利率", "国际宏观",
            "获取国债实际收益率曲线利率数据。", "120积分",
            new[] { F("date", "str", "N", "日期 （YYYYMMDD格式，下同）"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("fields", "str", "N", "指定输出字段") },
            new[] { F("date", "str", "Y", "日期"), F("y5", "float", "Y", "5年期"), F("y7", "float", "Y", "7年期"), F("y10", "float", "Y", "10年期"), F("y20", "float", "Y", "20年期"), F("y30", "float", "Y", "30年期") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_tbr", "us_tbr", 221, "短期国债利率", "国际宏观",
            "获取短期国债利率数据。", "120积分",
            new[] { F("date", "str", "N", "日期"), F("start_date", "str", "N", "开始日期(YYYYMMDD格式)"), F("end_date", "str", "N", "结束日期"), F("fields", "str", "N", "指定输出字段(e.g. fields='w4_bd,w52_ce')") },
            new[] { F("date", "str", "Y", "日期"), F("w4_bd", "float", "Y", "4周银行折现收益率"), F("w4_ce", "float", "Y", "4周票面利率"), F("w8_bd", "float", "Y", "8周银行折现收益率"), F("w8_ce", "float", "Y", "8周票面利率"), F("w13_bd", "float", "Y", "13周银行折现收益率"), F("w13_ce", "float", "Y", "13周票面利率"), F("w17_bd", "float", "Y", "17周银行折现收益率（数据从20221019开始）"), F("w17_ce", "float", "Y", "17周票面利率（数据从20221019开始）"), F("w26_bd", "float", "Y", "26周银行折现收益率"), F("w26_ce", "float", "Y", "26周票面利率"), F("w52_bd", "float", "Y", "52周银行折现收益率"), F("w52_ce", "float", "Y", "52周票面利率") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_tltr", "us_tltr", 222, "国债长期利率", "国际宏观",
            "获取国债长期利率数据。", "120积分",
            new[] { F("date", "str", "N", "日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("fields", "str", "N", "指定字段") },
            new[] { F("date", "str", "Y", "日期"), F("ltc", "float", "Y", "收益率 LT COMPOSITE (>10 Yrs)"), F("cmt", "float", "Y", "20年期CMT利率(TREASURY 20-Yr CMT)"), F("e_factor", "float", "Y", "外推因子EXTRAPOLATION FACTOR") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_trltr", "us_trltr", 223, "国债长期利率平均值", "国际宏观",
            "获取国债长期利率平均值数据。", "120积分",
            new[] { F("date", "str", "N", "日期"), F("start_date", "str", "N", "开始日期"), F("end_date", "str", "N", "结束日期"), F("fields", "str", "N", "指定字段") },
            new[] { F("date", "str", "Y", "日期"), F("ltr_avg", "float", "Y", "实际平均利率LT Real Average (10> Yrs)") },
            "date", "date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_pmi", "us_pmi", 524, "采购经理人指数", "美国景气度",
            "获取采购经理人指数数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "日期（YYYYMMDD）"), F("category", "str", "Y", "数据分类"), F("unit", "str", "Y", "单位"), F("value", "float", "Y", "值") },
            "trade_date,category", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_unemployment", "us_unemployment", 526, "美国劳工统计局BLS", "美国国民经济",
            "获取美国劳工统计局BLS数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "日期"), F("category", "str", "Y", "数据分类"), F("frequency", "str", "Y", "更新频率"), F("unit", "str", "Y", "单位"), F("value", "float", "Y", "值") },
            "trade_date,category", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_rs", "us_rs", 527, "美国零售销售月度变化", "美国国民经济",
            "获取美国零售销售月度变化数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "日期"), F("category", "str", "Y", "数据分类"), F("unit", "str", "Y", "单位"), F("value", "float", "Y", "值") },
            "trade_date,category", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_hs", "us_hs", 528, "美国新房开工数量", "美国国民经济",
            "获取美国新房开工数量数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "日期"), F("category", "str", "Y", "数据分类"), F("unit", "str", "Y", "单位"), F("value", "float", "Y", "值") },
            "trade_date,category", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_bp", "us_bp", 531, "美国新发建筑许可", "美国国民经济",
            "获取美国新发建筑许可数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "日期"), F("category", "str", "Y", "数据分类"), F("unit", "str", "Y", "单位"), F("value", "float", "Y", "值") },
            "trade_date,category", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_job_offers", "us_job_offers", 533, "美国职位空缺与劳动力流动调查", "美国国民经济",
            "获取美国职位空缺与劳动力流动调查数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("ts_date", "str", "Y", "日期"), F("category", "str", "Y", "数据分类"), F("unit", "str", "Y", "单位"), F("value", "float", "Y", "值") },
            "ts_date,category", "ts_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_pce", "us_pce", 530, "美国核心 PCE 物价指数", "美国价格指数",
            "获取美国核心 PCE 物价指数数据。", "积分可以",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "日期"), F("category", "str", "Y", "数据分类"), F("unit", "str", "Y", "单位"), F("value", "float", "Y", "值") },
            "trade_date,category", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "us_ppi", "us_ppi", 532, "美国生产者价格指数", "美国价格指数",
            "获取美国生产者价格指数数据。", "积分可",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "日期"), F("category", "str", "Y", "数据分类"), F("unit", "str", "Y", "单位"), F("value", "float", "Y", "值") },
            "trade_date,category", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_trend_kofia", "stk_trend_kofia", 509, "韩国股票市场趋势", "韩国市场",
            "获取韩国股票市场趋势数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "交易日期(快照日,YYYYMMDD)"), F("category", "str", "Y", "项目大类:Stock Price Index：股票价格指数/Trading Size：交易规模/Market Cap.：市值"), F("metric", "str", "Y", "指标"), F("kospi", "float", "Y", "韩国综合股价指数(KOSPI)"), F("kosdaq", "float", "Y", "韩国创业板指数(KOSDAQ)"), F("k_otc", "float", "Y", "K-OTC指数") },
            "trade_date,category", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "stk_funding_kofia", "stk_funding_kofia", 510, "韩国股票市场资金详情", "韩国市场",
            "获取韩国股票市场资金详情数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "日期（交易日）（YYYYMMDD）"), F("investor_deposits", "float", "Y", "投资者保证金存款（不含衍生品交易保证金）"), F("investor_deposits_deriv", "float", "Y", "交易所交易衍生品客户保证金"), F("rp_sales_balance", "float", "Y", "回购协议（RP）卖出余额"), F("brokerage_receivables", "float", "Y", "券商经纪应收款项"), F("liquidated_amount", "float", "Y", "经纪应收款项回收（Covering）金额"), F("liq_to_recv_ratio", "float", "Y", "回收金额/应收款项比率（%）") },
            "trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_aum_amc_kofia", "fund_aum_amc_kofia", 511, "韩国资产管理公司的AUM", "韩国市场",
            "获取韩国资产管理公司的AUM数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "交易日期(YYYYMMDD; 区间报表=行日期, 快照报表=快照日)"), F("value_type", "str", "Y", "指标类型(AUM/NAV/FUND_COUNT/SALES/ACCOUNTS)"), F("investment_region", "str", "Y", "投资区域(Investment Region)ALL：全部,Domestic：本土,Overseas：海外 Overseas (30% or more)：境外资产占比 ≥ 30% Overseas (60% or more)：境外资产占比 ≥ 60%"), F("cis_type", "str", "Y", "CIS类型(CIS Type)ALL：全部 Investment Company：投资公司 Investment Limited Company：投资有限责任公司 Investment Trust：投资信托"), F("public_private", "str", "Y", "公募/私募(Public/Private)"), F("company_name", "str", "Y", "公司名称"), F("securities_equity", "float", "Y", "证券-股票型"), F("securities_hybrid_equity", "float", "Y", "证券-混合股票型"), F("securities_hybrid_bond", "float", "Y", "证券-混合债券型"), F("securities_bond", "float", "Y", "证券-债券型"), F("securities_fund_of_funds", "float", "Y", "证券-母基金"), F("short_term_finance", "float", "Y", "短期金融"), F("derivatives", "float", "Y", "衍生品"), F("real_estate", "float", "Y", "房地产"), F("special_asset", "float", "Y", "特殊资产"), F("hybrid_asset", "float", "Y", "混合资产"), F("pef", "float", "Y", "私募股权基金"), F("other_discretionary", "float", "Y", "其他全权委托投资资产"), F("total", "float", "Y", "合计"), F("under_fiduciary_mgmt", "float", "Y", "受托管理"), F("change_prev_day", "float", "Y", "较前一日变动"), F("change_prev_year", "float", "Y", "较上年变动") },
            "trade_date,value_type", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_aum_type_kofia", "fund_aum_type_kofia", 512, "韩国投资资产类型的基金AUM", "韩国市场",
            "获取韩国投资资产类型的基金AUM数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "交易日期(YYYYMMDD)"), F("equity", "float", "Y", "股票型"), F("hybrid_equity", "float", "Y", "混合-股票型"), F("hybrid_bond", "float", "Y", "混合-债券型"), F("bond", "float", "Y", "债券型"), F("fund_of_funds", "float", "Y", "母基金"), F("short_term_finance", "float", "Y", "短期金融"), F("derivatives", "float", "Y", "衍生品"), F("real_estate", "float", "Y", "房地产"), F("special_asset", "float", "Y", "特殊资产"), F("hybrid_asset", "float", "Y", "混合资产"), F("total", "float", "Y", "合计") },
            "trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_flow_kofia", "fund_flow_kofia", 513, "韩国基金资金流", "韩国市场",
            "获取韩国基金资金流数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "交易日期(YYYYMMDD)"), F("cis_type", "str", "Y", "CIS类型"), F("public_private", "str", "Y", "公募/私募(Public/Private)"), F("fund_category", "str", "Y", "基金类别"), F("etf_included", "str", "Y", "是否包含ETF(1-是 0-否)"), F("total_establishment", "float", "Y", "设立(存入)-合计"), F("total_termination", "float", "Y", "终止(赎回)-合计"), F("total_change", "float", "Y", "变动-合计"), F("domestic_establishment", "float", "Y", "设立(存入)-境内投资"), F("domestic_termination", "float", "Y", "终止(赎回)-境内投资"), F("domestic_change", "float", "Y", "变动-境内投资"), F("overseas_establishment", "float", "Y", "设立(存入)-境外投资"), F("overseas_termination", "float", "Y", "终止(赎回)-境外投资"), F("overseas_change", "float", "Y", "变动-境外投资") },
            "trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_mmf_kofia", "fund_mmf_kofia", 514, "韩国货币市场基金MMF", "韩国市场",
            "获取韩国货币市场基金MMF数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "交易日期(YYYYMMDD)"), F("value_type", "str", "Y", "指标类型(AUM/NAV/FUND_COUNT/SALES/ACCOUNTS)"), F("asset_management_firm", "str", "Y", "资产管理公司(Asset Management Firm)"), F("mmf_total", "float", "Y", "MMF-合计"), F("mmf_individual", "float", "Y", "MMF-个人"), F("mmf_corporate", "float", "Y", "MMF-企业"), F("mmf_under_former_law", "float", "Y", "旧法下MMF"), F("change_prev_day", "float", "Y", "较前一日变动"), F("change_prev_month", "float", "Y", "较上月变动") },
            "trade_date,value_type", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_overseas_kofia", "fund_overseas_kofia", 516, "韩国海外投资基金规模", "韩国市场",
            "获取韩国海外投资基金规模数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "交易日期"), F("cis_type", "str", "Y", "CIS类型(CIS Type)"), F("public_private", "str", "Y", "公募/私募(Public/Private)"), F("fund_type", "str", "Y", "基金类型"), F("overseas_fund_count", "float", "Y", "基金数量-境外投资基金"), F("overseas_aum", "float", "Y", "资产规模-境外投资基金"), F("overseas_nav", "float", "Y", "净值-境外投资基金"), F("mixed_fund_count", "float", "Y", "基金数量-混合(境内外)资产基金"), F("mixed_aum", "float", "Y", "资产规模-混合(境内外)资产基金"), F("mixed_nav", "float", "Y", "净值-混合(境内外)资产基金") },
            "trade_date", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "fund_sales_kofia", "fund_sales_kofia", 515, "韩国分销渠道划分的销售余额", "韩国市场",
            "获取韩国分销渠道划分的销售余额数据。", "5000积分",
            new[] { F("trade_date", "str", "N", "交易日期（YYYYMMDD）"), F("start_date", "str", "N", "开始日期（YYYYMMDD）"), F("end_date", "str", "N", "结束日期（YYYYMMDD）") },
            new[] { F("trade_date", "str", "Y", "交易日期(YYYYMMDD)"), F("value_type", "str", "Y", "指标类型(AUM/NAV/FUND_COUNT/SALES/ACCOUNTS)"), F("investment_region", "str", "Y", "投资区域"), F("cis_type", "str", "Y", "CIS类型(CIS Type)"), F("public_private", "str", "Y", "公募/私募(Public/Private)"), F("fund_type", "str", "Y", "基金类型(Fund Type)"), F("securities_data", "float", "Y", "数据-证券"), F("securities_ratio", "float", "Y", "占比-证券"), F("bank_data", "float", "Y", "数据-银行"), F("bank_ratio", "float", "Y", "占比-银行"), F("insurance_data", "float", "Y", "数据-保险"), F("insurance_ratio", "float", "Y", "占比-保险"), F("others_data", "float", "Y", "数据-其他"), F("others_ratio", "float", "Y", "占比-其他"), F("total", "float", "Y", "合计(Total)") },
            "trade_date,value_type", "trade_date",
            AlreadyExists: false),

        new TushareApiSpec(
            "factor_value", "factor_value", 490, "因子数据", "量化因子库",
            "获取因子数据数据。", "5000积分",
            new[] { F("ts_code", "str", "N", "股票代码"), F("factor_name", "str", "N", "因子名称（基于因子列表的名称）"), F("trade_date", "str", "N", "交易日期：YYYYMMDD格式"), F("start_date", "str", "N", "开始日期：YYYYMMDD格式"), F("end_date", "str", "N", "结束日期：YYYYMMDD格式") },
            new[] { F("factor_name", "str", "Y", "因子名称"), F("ts_code", "str", "Y", "证券代码"), F("trade_date", "str", "Y", "交易日期，格式YYYYMMDD"), F("factor_value", "float", "Y", "因子值") },
            "ts_code,trade_date", "trade_date",
            AlreadyExists: false),

    };

    private static readonly Dictionary<string, TushareApiSpec> ByKey =
        All.ToDictionary(s => s.Key, StringComparer.OrdinalIgnoreCase);

    public static TushareApiSpec? Get(string key)
        => ByKey.TryGetValue(key, out var spec) ? spec : null;

    public static string DocUrl(TushareApiSpec spec)
        => $"https://tushare.pro/document/2?doc_id={spec.DocId}";
}
