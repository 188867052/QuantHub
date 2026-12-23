namespace QuantHub.Api.Models;

/// <summary>
/// A purchasable offer. Prices are illustrative demo values; no payment is processed.
/// </summary>
public sealed record OfferDefinition(
    string Id,
    string Name,
    OfferKind Kind,
    OfferChannel Channel,
    string Category,
    string Description,
    string Coverage,
    decimal Price,
    decimal? OriginalPrice,
    string Billing,
    string? Tag,
    bool Featured,
    bool Exclusive,
    bool Bundle,
    string? MonthlyNote,
    string? HistoryNote,
    IReadOnlyList<string> Features,
    IReadOnlyList<string> Detail,
    IReadOnlyList<string> CreditCategories);

/// <summary>Static demo catalog shared by the offers API and order quoting.</summary>
public static class OfferCatalog
{
    public static readonly IReadOnlyList<string> Categories =
    [
        "A 股行情与回测底座", "指数 / ETF / 可转债", "财务与基本面", "资金与交易行为",
        "板块 · 题材 · 事件", "期货与期权", "新闻与研报", "港股 / 美股",
        "外汇与国际市场", "宏观与另类数据"
    ];

    public static readonly IReadOnlyList<OfferDefinition> All = Build();

    public static readonly IReadOnlyDictionary<string, OfferDefinition> ById =
        All.ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

    public static IEnumerable<OfferDefinition> Packages => All.Where(x => x.Kind == OfferKind.Package);
    public static IEnumerable<OfferDefinition> Items => All.Where(x => x.Kind == OfferKind.Item);

    private static OfferDefinition Package(
        string id, string name, OfferChannel channel, string description, decimal price, decimal? original,
        string tag, bool featured, string monthly, string history, string[] features, string[] detail,
        string[] creditCategories) => new(
        id, name, OfferKind.Package, channel, "套餐", description, history, price, original, "/ 年",
        tag, featured, false, false, monthly, history, features, detail, creditCategories);

    private static OfferDefinition Item(
        string id, string name, string category, string description, string coverage, decimal price,
        bool exclusive = false, bool bundle = false, string[]? detail = null) => new(
        id, name, OfferKind.Item, OfferChannel.download, category, description, coverage, price, null, "一次付费",
        null, false, exclusive, bundle, null, coverage, [], detail ?? [], []);

    private static IReadOnlyList<OfferDefinition> Build()
    {
        var list = new List<OfferDefinition>
        {
            Package("pkg_core", "量化核心包", OfferChannel.download,
                "A 股量化研究常用数据一次配齐，附带全球研究坐标。", 239m, 299m,
                "入门首选", false, "折合每月 ¥20 · 含一年每日更新", "15 年历史数据",
                [
                    "A 股日 / 周 / 月与 1~60 分钟线、逐笔 Tick，含退市股",
                    "ETF、可转债、期权、集合竞价",
                    "财务、估值、资金流向、题材、股东",
                    "全球股指、期货、外汇、宏观",
                    "+ 另送十档逐笔 L2 全历史"
                ],
                [
                    "行情与回测底座：日 / 周 / 月线，1/5/15/30/60 分钟，逐笔 Tick，含退市与复权因子",
                    "资金与交易行为：主力资金流五档、集合竞价、龙虎榜、两融、大宗交易、涨跌停",
                    "财务与基本面：财务三表、财务指标、估值、业绩预告、主营构成、股本结构",
                    "ETF、指数与转债：ETF 与指数全周期、指数成分、可转债日线 / 分钟 / 逐笔",
                    "题材、股东与事件：板块、题材热度、基金重仓、股东、回购增减持、解禁分红",
                    "全球研究坐标：全球股指与期货、外汇金属、中外宏观、商品价格、航运指数"
                ],
                Categories.ToArray()),

            Package("pkg_pro", "量化进阶包", OfferChannel.download,
                "在核心研究底座之上，扩展港美股、期货与机构级数据。", 399m, 559m,
                "主推 · 最多人选", true, "折合每月 ¥33 · 含一年每日更新", "20 年历史数据",
                [
                    "量化核心包全部内容",
                    "十档逐笔 L2 全历史",
                    "港股、美股",
                    "期货、期权全套",
                    "一致性预期、中港美机构持仓、新闻事件"
                ],
                [
                    "包含量化核心包的全部下载权益",
                    "十档逐笔 L2 全历史（2017 至今）",
                    "港股包、美股日线与美股财报",
                    "期货 / 期权全套：主力连续 Tick、日线分钟、合约规则、商品期权、现货基差",
                    "一致性预期、券商评级、中港美机构持仓、新闻统一库与信息层",
                    "宏观与另类：全球宏观、利率、研报正文、贸易与关税清单"
                ],
                Categories.ToArray()),

            Package("api_basic", "API 基础版", OfferChannel.api,
                "下载与数据查询一站购齐，适合把数据接进自己的研究脚本。", 699m, null,
                "入门", false, "折合每月 ¥58 · 含一年每日更新", "含核心包下载权益",
                [
                    "81 项数据，深度 15 年",
                    "A 股全套 + 全球股指 / 期货 / 外汇 / 宏观",
                    "每个交易日收盘后更新",
                    "单次最多 20 万行 · 每分钟 120 次 · 1 路并发",
                    "含量化核心包全部下载权益"
                ],
                [
                    "JSON / CSV 两种返回格式，支持字段筛选与日期区间",
                    "书签式分页：一次取不完返回游标，接着取即可",
                    "每日增量自动跟上，无需手工维护数据库",
                    "含量化核心包全部下载权益（15 年 + 十档逐笔 L2）",
                    "不含服务端计算（选股、复盘、合成 K 线等）"
                ],
                Categories.ToArray()),

            Package("api_pro", "API 进阶版", OfferChannel.api,
                "更高配额、机构级数据与服务端计算，适配自动化研究工作流。", 999m, 1199m,
                "含 API · 主推", true, "折合每月 ¥83 · 含一年每日更新", "含进阶包下载权益",
                [
                    "111 项数据，含 30 项机构级",
                    "全球研究级数据，深度 20 年",
                    "单次最多 100 万行 · 每分钟更高配额",
                    "服务端计算：选股、板块、复盘、合成 K 线",
                    "含量化进阶包全部下载权益"
                ],
                [
                    "数据查询与下载一次买齐，适配 Agent / 脚本化取数",
                    "书签式分页与整段历史下载链接，避免逐页调用",
                    "服务端计算：选股、板块统计、复盘、合成 K 线、逐笔大单统计",
                    "配额不做超售，保证接口响应稳定",
                    "含量化进阶包全部下载权益（20 年 + 十档逐笔 L2）"
                ],
                Categories.ToArray())
        };

        // A 股行情与回测底座
        list.AddRange(
        [
            Item("of_stocks", "A 股全周期", "A 股行情与回测底座", "1/5/15/30/60 分钟 + 日 / 周 / 月线 + 复权因子，含退市股", "2001~至今", 59m, detail: ["复权因子与在市 / 退市公司口径一致", "分钟线按交易日打包，日线含完整历史"]),
            Item("of_cn_tick_only", "A 股逐笔 Tick · 年付", "A 股行情与回测底座", "全历史分时逐笔（近年 3 秒聚合），含成交价、成交量与主动买卖方向", "2000~至今", 99m, detail: ["时间精度到分钟，同分钟内先后由序号保留", "支持每日增量更新"]),
            Item("of_cn_tick_l2", "十档逐笔 L2 · 年付", "A 股行情与回测底座", "十档盘口快照 + 逐笔成交 + 逐笔委托，按交易日打包；网盘交付", "2017~至今", 159m, detail: ["近一年约 870 GB，全历史约 4.95 TB（压缩态）", "不经下载器、不提供 API 查询"]),
            Item("of_cn_tick_l2_q", "十档逐笔 L2 · 季付", "A 股行情与回测底座", "十档盘口与逐笔委托全历史，含 3 个月更新；网盘交付", "2017~至今", 69m),
            Item("of_auction", "集合竞价", "A 股行情与回测底座", "每只股票每天开盘集合竞价的成交价与成交量", "2010~至今", 20m),
            Item("of_tech", "技术指标", "A 股行情与回测底座", "MA / MACD / KDJ / RSI / BOLL 等（不复权）", "2001~至今", 9m),
            Item("of_cn_factor_daily", "每日技术因子", "A 股行情与回测底座", "每只股票每天 183 列量价与技术因子，不复权与后复权两套", "2018~至今", 19m, exclusive: true),
            Item("of_trade_calendar", "交易日历", "A 股行情与回测底座", "10 个市场逐日开休市，带上一 / 下一交易日", "1990~至今", 10m),
            Item("of_index", "指数全周期 K 线", "指数 / ETF / 可转债", "主要指数 1/5/15/30/60 分钟 + 日 / 周 / 月线", "2005~至今", 39m),
            Item("of_index_tick", "指数 Tick", "指数 / ETF / 可转债", "主要指数盘中逐笔点位与成交额，近年约 3 秒一条", "2001~至今", 29m),
            Item("of_index_all", "指数 · 全部数据（打包）", "指数 / ETF / 可转债", "以上全部指数数据一次打包，更划算", "2001~至今", 59m, bundle: true),
            Item("of_etf", "ETF 全周期 K 线", "指数 / ETF / 可转债", "沪深全部 ETF 分钟与日周月线，附送复权因子", "2005~至今", 29m),
            Item("of_etf_tick", "ETF 逐笔 Tick", "指数 / ETF / 可转债", "ETF 分时逐笔成交，含价格、成交量与主动方向", "2005~至今", 39m),
            Item("of_etf_pcf", "ETF 申赎清单 + 份额净值", "指数 / ETF / 可转债", "每日申赎清单、流通份额与基金净值", "2004~至今", 29m),
            Item("of_etf_all", "ETF · 全部数据（打包）", "指数 / ETF / 可转债", "以上全部 ETF 数据一次打包，更划算", "2004~至今", 89m, bundle: true),
            Item("of_cn_cb", "可转债（日线 + 分钟）", "指数 / ETF / 可转债", "可转债全市场行情，附送复权因子（付息除息）", "2010~至今", 59m),
            Item("of_cn_cb_tick", "可转债逐笔 Tick", "指数 / ETF / 可转债", "可转债分时逐笔成交，含主动买卖方向", "2018~至今", 59m),
            Item("of_opt_etf", "ETF 期权（日线 · 含希腊字母）", "指数 / ETF / 可转债", "逐份合约行情，含官方希腊字母", "2015~至今", 20m),
            Item("of_opt_index", "股指期权（日线）", "指数 / ETF / 可转债", "中金所沪深 300 / 上证 50 / 中证 1000", "2019~至今", 29m),
            Item("of_fin", "财务三表（含退市）", "财务与基本面", "利润 / 资产负债 / 现金流 + 审计意见，按报告期", "2001~至今", 20m, detail: ["含已退市公司，字段与在市公司一致"]),
            Item("of_fin_indicator", "A 股财务指标", "财务与基本面", "EPS / ROE / 毛利率 / 资产负债率 / 周转等主要指标全字段", "1990~至今", 20m),
            Item("of_valuation", "日级估值", "财务与基本面", "PE / PB / PS / 股息率等", "2000~至今", 20m),
            Item("of_cn_earnings", "业绩快报 · 预告 · 披露预约表", "财务与基本面", "正式财报之前的预告与快报，以及预约披露日期", "1990~至今", 20m),
            Item("of_revenue_segment", "主营构成 / 营收分部", "财务与基本面", "按产品与地区拆分的营收构成", "2000~至今", 20m),
            Item("of_estimates", "一致性预期", "财务与基本面", "各券商盈利预测合成的市场共识数，含时点版", "2005~至今", 89m, exclusive: true, detail: ["逐篇重读研报，时点版只用当天开盘前能看到的报告", "拿到即可回测，避免前视偏差"]),
            Item("of_analyst_rating", "券商评级与目标价", "财务与基本面", "每份研报的评级与目标价，含调级方向 · 210 万条", "2005~至今", 59m),
            Item("of_holder", "股东户数 / 十大股东", "财务与基本面", "持有人数量变化与前十大股东名单", "2016~至今", 20m),
            Item("of_float_shares", "股本结构（流通 / 总股本）", "财务与基本面", "总股本与可流通股本变化", "2001~至今", 20m),
            Item("of_fund", "基金重仓持仓", "财务与基本面", "基金重仓个股与各期持仓数量", "2010~至今", 20m),
            Item("of_mainflow", "主力资金流（五档）", "资金与交易行为", "五档净流入及占比 · 单表", "2012~至今", 29m),
            Item("of_cn_hsgt", "沪深港通资金流向", "资金与交易行为", "按日期区分额度用量、净买入与成交额，含港股通持股明细", "2014~至今", 20m),
            Item("of_margin", "融资融券明细", "资金与交易行为", "每只标的被融资买入、融券卖出的金额", "2010~至今", 20m),
            Item("of_cn_lhb", "龙虎榜", "资金与交易行为", "每日明细 + 营业部席位", "2016~至今", 59m),
            Item("of_block", "大宗交易", "资金与交易行为", "大宗成交逐笔明细", "2016~至今", 20m),
            Item("of_limit", "涨跌停", "资金与交易行为", "每天涨跌停名单与封单情况", "2010~至今", 20m),
            Item("of_cn_limit_sentiment", "打板情绪（游资）", "资金与交易行为", "涨停打板清单、题材历史成分、题材热度与游资每日明细", "2020~至今", 29m),
            Item("of_cn_chips", "筹码分布与胜率", "资金与交易行为", "每日筹码获利比例、分位成本与逐价位分布", "2018~至今", 29m),
            Item("of_equity", "回购 / 增减持 / 质押 / 解禁 / 分红", "板块 · 题材 · 事件", "股权事件、限售解禁与分红送配（分红回溯 1990）", "1991~至今", 20m),
            Item("of_cn_governance", "公司治理与机构调研", "板块 · 题材 · 事件", "管理层、薪酬持股、IPO 新股、机构调研、月度金股", "1989~至今", 20m),
            Item("of_suspend", "停复牌记录", "板块 · 题材 · 事件", "每次停牌的开始日与复牌日（按区间记录）", "2005~至今", 20m),
            Item("of_st", "ST 戴帽摘帽区间", "板块 · 题材 · 事件", "风险警示标记与摘除的起止时间", "2005~至今", 20m),
            Item("of_board", "板块（行业 / 概念 / 地域）", "板块 · 题材 · 事件", "名单 + 成分 + 行情 + 资金流", "1996~至今", 29m),
            Item("of_sw_index", "申万行业指数", "板块 · 题材 · 事件", "524 个行业指数日行情 + 估值 + 成分含入选剔除日期", "1999~至今", 39m),
            Item("of_industry", "行业分类 / 指数成分", "板块 · 题材 · 事件", "申万 + 通达信行业、指数成分权重（当期）", "当期", 20m),
            Item("of_theme", "题材热度多源", "板块 · 题材 · 事件", "人气榜、飙升榜、概念热度，观察市场在追什么", "2026~至今", 29m),
            Item("of_events", "财报预告 · 公司行动事件", "板块 · 题材 · 事件", "公司预告了什么、后来有没有兑现", "2001~至今", 69m, exclusive: true),
            Item("of_fut_all", "期货 · 全部数据（打包）", "期货与期权", "以上全部期货数据一次打包，更划算", "2001~至今", 189m, bundle: true),
            Item("of_fut_tick", "期货主力连续 Tick", "期货与期权", "主力连续合约 500 毫秒快照（含一档买卖盘）", "2011~至今", 139m),
            Item("of_fut_dm", "期货日线 + 分钟", "期货与期权", "日线与分钟线；换月后的主力合约已接成连续价格", "2001~至今", 29m),
            Item("of_fut_aux", "合约规则 / 持仓 / 结算", "期货与期权", "合约清单、持仓排名、涨跌停、结算参数", "1995~至今", 20m),
            Item("of_opt_commodity", "商品期权（日线）", "期货与期权", "四所官方日线，附黄金月份波动率", "2017~至今", 29m),
            Item("of_spot_basis", "现货价与基差（58 品种）", "期货与期权", "商品现货报价，以及现货相对期货的基差", "2013~至今", 29m),
            Item("of_fut_inv", "仓单库存日报", "期货与期权", "交易所仓库各品种库存", "2025~至今", 20m),
            Item("of_fut_receipt", "四所注册仓单日报", "期货与期权", "注册仓单所在库、品牌与升贴水", "2026~至今", 20m),
            Item("of_news", "新闻统一库", "新闻与研报", "四家新闻源合并，转载重复的只保留最早一条", "2007~至今", 39m, exclusive: true),
            Item("of_news_flash", "新闻快讯包（三源合一）", "新闻与研报", "7×24 快讯合并去重", "2018~至今", 20m),
            Item("of_news_cctv", "新闻联播文字稿", "新闻与研报", "每天新闻联播完整文字稿，可直接做文本分析", "2007~至今", 20m),
            Item("of_infolayer", "新闻 → 个股信息层", "新闻与研报", "新闻已与具体标的关联，不必自己做实体识别", "2005~至今", 69m, exclusive: true),
            Item("of_research", "券商研报", "新闻与研报", "14.8 万篇研报，含评级、目标价与盈利预测", "2017~至今", 59m),
            Item("of_research_sina", "卖方研报 · 正文全文", "新闻与研报", "111.6 万篇研报正文，篇均约 1900 字", "2005~至今", 69m),
            Item("of_insthold", "中港美机构持仓", "新闻与研报", "美股 13F + A 股公募全持仓 + 港股举牌披露", "1987~至今", 69m, exclusive: true),
            Item("of_hk", "港股包（日线 + 1 分钟）", "港股 / 美股", "港股全市场日线与分钟行情", "1998~至今", 89m),
            Item("of_hk_index", "港股指数日线", "港股 / 美股", "恒指、国企、红筹、恒生科技", "1993~至今", 20m),
            Item("of_hk_fin", "港股财报三表", "港股 / 美股", "港股上市公司财务报表", "1996~至今", 69m),
            Item("of_cn_hk_ccass", "港股中央结算持股", "港股 / 美股", "中央结算系统持股明细", "2021~至今", 20m),
            Item("of_us_stocks", "美股日线", "港股 / 美股", "不复权价格与复权因子", "2016~至今", 39m),
            Item("of_us_fund", "美股财报 · 基本面 · 比率", "港股 / 美股", "美股财务报表与财务比率", "1990~至今", 39m),
            Item("of_crypto", "数字货币包", "外汇与国际市场", "现货 94 币 + 合约 43 币 · 1 分 / 1 时 / 日", "2018~至今", 39m, bundle: true),
            Item("of_intl_pack", "国际市场包", "外汇与国际市场", "期货 + 外汇 + 宏观三合一", "2001~至今", 129m, bundle: true),
            Item("of_fx_1m", "外汇 · 金属 1 分钟包", "外汇与国际市场", "67 品种全含，逐分钟深历史", "2003~至今", 69m),
            Item("of_fx_1d", "外汇日线 · 全品种（67）", "外汇与国际市场", "货币对 + 金属 + 铜日线", "2003~至今", 29m),
            Item("of_macro_cn", "中国宏观与产业价格指标", "宏观与另类数据", "32 条序列，月度到日度多种更新节奏", "2001~至今", 69m),
            Item("of_rate_cn", "利率大全", "宏观与另类数据", "中债 / 美债 / Shibor / LPR 共 10 张利率表", "2001~至今", 69m),
            Item("of_macro", "全球宏观 · 指数 / 指标 / 政策 / 央行", "宏观与另类数据", "全球主要经济体宏观时间序列", "2001~至今", 59m),
            Item("of_cmo", "世界银行商品价格", "宏观与另类数据", "大宗商品基准价序列", "1960~至今", 20m),
            Item("of_eia", "美国能源署 EIA 全量", "宏观与另类数据", "能源生产、库存与消费时间序列", "1980~至今", 59m),
            Item("of_usda", "USDA 全球农产品供需", "宏观与另类数据", "全球农产品产销存底账", "1960~至今", 59m),
            Item("of_shipping", "航运指数（BDI 等）", "宏观与另类数据", "干散货与集运运价指数", "1985~至今", 69m),
            Item("of_tariff", "全球关税与贸易壁垒", "宏观与另类数据", "美 / 欧 / 中全税则 + 七经济体基准税率", "2020~2026", 59m),
            Item("of_trade_measures", "全球贸易干预与管制清单", "宏观与另类数据", "8.7 万条干预措施 + 管制清单全量", "1984~至今", 59m)
        ]);

        return list;
    }
}
