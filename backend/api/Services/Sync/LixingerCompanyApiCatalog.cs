namespace QuantHub.Api.Services.Sync;

/// <summary>同步抓取模式。</summary>
public enum LixingerFetchMode
{
    /// <summary>遍历本地股票代码逐只拉取（行内可能自带 stockCode）。</summary>
    PerStock,
    /// <summary>一次请求拉全市场（热度/市场汇总类），行内自带 stockCode。</summary>
    AllAtOnce
}

/// <summary>
/// 理杏仁「大陆 → 公司接口」整类接入的统一配置。
/// 三处共用：API 文档(/docs)、数据目录(/catalog)、后台同步任务。
/// 每个接口的数据落到自己的独立表（表名即 Key），字段为文档声明的真实列 + PayloadJson 兜底。
/// </summary>
public sealed record LixingerCompanyApiSpec(
    string Key,            // 目录/文档/数据集 key，如 lixinger_cn_profile
    string ApiName,        // 上游 api-key 路径，如 cn/company/profile
    string DisplayName,    // 中文名
    string Description,    // 接口说明
    int DocId,             // 官方文档 id（理杏仁为 0，走 CustomDocUrl）
    string Permission,     // 权限/限量说明
    string Strategy,       // 同步策略说明
    IReadOnlyList<ApiField> Inputs,
    IReadOnlyList<ApiField> Outputs,
    bool NeedsStockCode = true,   // 是否需遍历本地股票代码逐只拉取
    bool NeedsStartDate = false,  // 是否需传 startDate（近 N 天）
    IReadOnlyDictionary<string, object?>? FixedParams = null, // 额外固定参数
    LixingerFetchMode FetchMode = LixingerFetchMode.PerStock, // 抓取模式
    string RowKeyFields = "date", // 组成 RowKey 的响应字段（逗号分隔）
    string? DateField = "date"    // 数据日期字段（写入 DataDate）
);

public static class LixingerCompanyApiCatalog
{
    private static ApiField F(string name, string type, string required, string desc)
        => new(name, type, required, desc);

    /// <summary>
    /// 53 个公司接口配置（除 cn/company 基础信息，后者由 LixingerCompanySyncJob 单独处理）。
    /// 字段来自真实 Token 探测（2026-12-20）；动态字段接口（fundamental/fs）给出代表性指标。
    /// </summary>
    public static readonly IReadOnlyList<LixingerCompanyApiSpec> All = new[]
    {
        new LixingerCompanyApiSpec(
            "lixinger_cn_allotment", "cn/company/allotment", "配股",
            "获取A股公司的配股记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("allotmentPrice", "float", "N", "allotmentPrice"),
                F("allotmentRatio", "float", "N", "allotmentRatio"),
                F("declarationDate", "str", "N", "declarationDate")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_announcement", "cn/company/announcement", "公告",
            "获取A股公司的公告列表。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, linkText) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("linkUrl", "str", "N", "linkUrl"),
                F("date", "str", "N", "date"),
                F("linkText", "str", "N", "linkText"),
                F("linkType", "str", "N", "linkType"),
                F("types", "json", "N", "types")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,linkText", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_block_deal", "cn/company/block-deal", "大宗交易",
            "获取A股公司的大宗交易记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, tradingPrice) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("buyBranch", "str", "N", "buyBranch"),
                F("sellBranch", "str", "N", "sellBranch"),
                F("tradingPrice", "float", "N", "tradingPrice"),
                F("tradingVolume", "int", "N", "tradingVolume"),
                F("tradingAmount", "int", "N", "tradingAmount"),
                F("stockCode", "str", "N", "stockCode"),
                F("discountRate", "float", "N", "discountRate")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,tradingPrice", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_candlestick", "cn/company/candlestick", "K线数据",
            "获取A股公司的K线数据（不复权/前复权/后复权/理杏仁前复权）。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("open", "float", "N", "open"),
                F("close", "float", "N", "close"),
                F("high", "float", "N", "high"),
                F("low", "float", "N", "low"),
                F("volume", "int", "N", "volume"),
                F("amount", "int", "N", "amount"),
                F("change", "float", "N", "change"),
                F("stockCode", "str", "N", "stockCode"),
                F("to_r", "float", "N", "to_r")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["type"] = "normal" },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_customers", "cn/company/customers", "客户",
            "获取A股公司的客户构成数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, declarationDate) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("type", "str", "N", "type"),
                F("date", "str", "N", "date"),
                F("declarationDate", "str", "N", "declarationDate"),
                F("dataList", "json", "N", "dataList"),
                F("top5Customer", "json", "N", "top5Customer")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,declarationDate", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_dividend", "cn/company/dividend", "分红送配",
            "获取A股公司的历年分红记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("fsEndDate", "str", "N", "fsEndDate"),
                F("currency", "str", "N", "currency"),
                F("registerDate", "str", "N", "registerDate"),
                F("exDate", "str", "N", "exDate"),
                F("paymentDate", "str", "N", "paymentDate"),
                F("bonusSharesFromProfit", "int", "N", "bonusSharesFromProfit"),
                F("bonusSharesFromCapitalReserve", "int", "N", "bonusSharesFromCapitalReserve"),
                F("dividend", "float", "N", "dividend"),
                F("dividendAmount", "int", "N", "dividendAmount"),
                F("marketDividendAmount", "int", "N", "marketDividendAmount")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_equity_change", "cn/company/equity-change", "股本变动",
            "获取A股公司的历次股本变动信息。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("declarationDate", "str", "N", "declarationDate"),
                F("changeReason", "str", "N", "changeReason"),
                F("capitalization", "int", "N", "capitalization"),
                F("outstandingSharesA", "int", "N", "outstandingSharesA"),
                F("limitedSharesA", "int", "N", "limitedSharesA"),
                F("changeReasonTypes", "json", "N", "changeReasonTypes"),
                F("capitalizationChangeRatio", "int", "N", "capitalizationChangeRatio"),
                F("outstandingSharesAChangeRatio", "int", "N", "outstandingSharesAChangeRatio"),
                F("outstandingSharesHChangeRatio", "int", "N", "outstandingSharesHChangeRatio"),
                F("limitedSharesAChangeRatio", "float", "N", "limitedSharesAChangeRatio")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fs_bank", "cn/company/fs/bank", "财报·银行",
            "获取A股上市银行的财务报表数据，包括利润表、资产负债表、现金流量表、正常财务指标、以及银行特有财务指标。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("reportDate", "str", "N", "reportDate"),
                F("reportType", "str", "N", "reportType"),
                F("currency", "str", "N", "currency")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["fsTableType"] = "non_financial" },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fs_insurance", "cn/company/fs/insurance", "财报·保险",
            "获取A股保险公司的财务报表数据，包括利润表、资产负债表、现金流量表、正常财务指标、以及保险公司特有财务指标。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("reportDate", "str", "N", "reportDate"),
                F("reportType", "str", "N", "reportType"),
                F("currency", "str", "N", "currency")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["fsTableType"] = "non_financial" },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fs_non_financial", "cn/company/fs/non_financial", "财报·非金融",
            "获取A股非金融公司的财务报表数据，包括利润表、资产负债表、现金流量表、财务指标。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("reportDate", "str", "N", "reportDate"),
                F("reportType", "str", "N", "reportType"),
                F("currency", "str", "N", "currency")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["fsTableType"] = "non_financial" },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fs_other_financial", "cn/company/fs/other_financial", "财报·其他金融",
            "获取A股其他金融公司（租赁、消费金融等）的财务报表数据，包括利润表、资产负债表、现金流量表以及各类财务指标。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("reportDate", "str", "N", "reportDate"),
                F("reportType", "str", "N", "reportType"),
                F("currency", "str", "N", "currency")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["fsTableType"] = "non_financial" },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fs_security", "cn/company/fs/security", "财报·证券",
            "获取A股证券公司的财务报表数据，包括利润表、资产负债表、现金流量表、正常财务指标、以及证券公司特有财务指标。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("reportDate", "str", "N", "reportDate"),
                F("reportType", "str", "N", "reportType"),
                F("currency", "str", "N", "currency")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["fsTableType"] = "non_financial" },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fund_collection_shareholders", "cn/company/fund-collection-shareholders", "基金公司持股",
            "获取持有某A股公司的基金公司持股明细。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, fundCollectionCode) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("marketCap", "int", "N", "marketCap"),
                F("holdings", "int", "N", "holdings"),
                F("name", "str", "N", "name"),
                F("fundCollectionCode", "str", "N", "fundCollectionCode"),
                F("outstandingSharesA", "int", "N", "outstandingSharesA"),
                F("proportionOfOutstandingSharesA", "float", "N", "proportionOfOutstandingSharesA")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,fundCollectionCode", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fund_shareholders", "cn/company/fund-shareholders", "公募基金持股",
            "获取持有某A股公司的公募基金信息。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, fundCode) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("holdings", "int", "N", "holdings"),
                F("marketCap", "int", "N", "marketCap"),
                F("netValueRatio", "float", "N", "netValueRatio"),
                F("marketCapRank", "int", "N", "marketCapRank"),
                F("fundCode", "str", "N", "fundCode"),
                F("name", "str", "N", "name"),
                F("outstandingSharesA", "int", "N", "outstandingSharesA"),
                F("proportionOfOutstandingSharesA", "float", "N", "proportionOfOutstandingSharesA")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,fundCode", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fundamental_bank", "cn/company/fundamental/bank", "基本面·银行",
            "获取A股银行的基本面估值数据以及相关统计数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("pe_ttm", "float", "N", "pe_ttm"),
                F("ps_ttm", "float", "N", "ps_ttm"),
                F("pcf_ttm", "float", "N", "pcf_ttm")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["metricsList"] = new[] { "pe_ttm", "ps_ttm", "pcf_ttm" } },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fundamental_insurance", "cn/company/fundamental/insurance", "基本面·保险",
            "获取A股保险公司的基本面估值数据以及相关统计数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("pe_ttm", "float", "N", "pe_ttm"),
                F("ps_ttm", "float", "N", "ps_ttm"),
                F("pcf_ttm", "float", "N", "pcf_ttm")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["metricsList"] = new[] { "pe_ttm", "ps_ttm", "pcf_ttm" } },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fundamental_non_financial", "cn/company/fundamental/non_financial", "基本面·非金融",
            "获取A股非金融公司的基本面估值数据以及相关统计数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("pe_ttm", "float", "N", "pe_ttm"),
                F("ps_ttm", "float", "N", "ps_ttm"),
                F("pcf_ttm", "float", "N", "pcf_ttm")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["metricsList"] = new[] { "pe_ttm", "ps_ttm", "pcf_ttm" } },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fundamental_other_financial", "cn/company/fundamental/other_financial", "基本面·其他金融",
            "获取A股其他金融（租赁、消费金融）公司的基本面估值数据以及相关统计数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("pe_ttm", "float", "N", "pe_ttm"),
                F("ps_ttm", "float", "N", "ps_ttm"),
                F("pcf_ttm", "float", "N", "pcf_ttm")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["metricsList"] = new[] { "pe_ttm", "ps_ttm", "pcf_ttm" } },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_fundamental_security", "cn/company/fundamental/security", "基本面·证券",
            "获取A股证券公司的基本面估值数据以及相关统计数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCodes", "json", "Y", "股票代码数组，如 [\"000001\"]"),
                F("metricsList", "json", "Y", "指标数组，如 [\"pe_ttm\"]"),
                F("date", "str", "N", "报告期/日期"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("pe_ttm", "float", "N", "pe_ttm"),
                F("ps_ttm", "float", "N", "ps_ttm"),
                F("pcf_ttm", "float", "N", "pcf_ttm")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["metricsList"] = new[] { "pe_ttm", "ps_ttm", "pcf_ttm" } },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_capita", "cn/company/hot/capita", "热度·人均指标",
            "获取A股公司最新的人均指标汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("last_data_date", "str", "N", "last_data_date"),
                F("stn", "int", "N", "stn"),
                F("stn_mc_pc", "int", "N", "stn_mc_pc"),
                F("stn_toi_pc", "float", "N", "stn_toi_pc"),
                F("stn_np_pc", "float", "N", "stn_np_pc"),
                F("stn_ncffoa_pc", "int", "N", "stn_ncffoa_pc"),
                F("stn_s_pc", "float", "N", "stn_s_pc"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: "last_data_date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_df", "cn/company/hot/df", "热度·分红融资",
            "获取A股公司上市以来的分红融资统计数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("dfr_fs", "float", "N", "dfr_fs"),
                F("da_fs", "int", "N", "da_fs"),
                F("fa_fs", "int", "N", "fa_fs"),
                F("financingFlag", "int", "N", "financingFlag"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: null),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_elr", "cn/company/hot/elr", "热度·限售解禁汇总",
            "获取A股公司的限售解禁汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("elr_s_y1", "int", "N", "elr_s_y1"),
                F("elr_s_cap_r_y1", "int", "N", "elr_s_cap_r_y1"),
                F("elr_mc_y1", "int", "N", "elr_mc_y1"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: null),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_esc", "cn/company/hot/esc", "热度·高管增减持汇总",
            "获取A股公司的高管增减持汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("escm_last", "int", "N", "escm_last"),
                F("esc_cap_rc_last", "int", "N", "esc_cap_rc_last"),
                F("escm_m1", "int", "N", "escm_m1"),
                F("escm_m3", "int", "N", "escm_m3"),
                F("escm_m6", "int", "N", "escm_m6"),
                F("escm_y1", "int", "N", "escm_y1"),
                F("escm_y2", "int", "N", "escm_y2"),
                F("escm_y3", "int", "N", "escm_y3"),
                F("esc_cap_rc_m1", "int", "N", "esc_cap_rc_m1"),
                F("esc_cap_rc_m3", "int", "N", "esc_cap_rc_m3"),
                F("esc_cap_rc_m6", "int", "N", "esc_cap_rc_m6"),
                F("esc_cap_rc_y1", "int", "N", "esc_cap_rc_y1"),
                F("esc_cap_rc_y2", "int", "N", "esc_cap_rc_y2"),
                F("esc_cap_rc_y3", "int", "N", "esc_cap_rc_y3"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: null),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_mm_ha", "cn/company/hot/mm_ha", "热度·A股通持仓汇总",
            "获取A股公司A股通（北向）持仓汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("mm_sh", "int", "N", "mm_sh"),
                F("mm_sha", "int", "N", "mm_sha"),
                F("mm_sh_cap_r", "float", "N", "mm_sh_cap_r"),
                F("spc", "float", "N", "spc"),
                F("mm_shc_v_r", "float", "N", "mm_shc_v_r"),
                F("mm_sh_nba_d1", "float", "N", "mm_sh_nba_d1"),
                F("mm_sh_nba_d5", "float", "N", "mm_sh_nba_d5"),
                F("mm_sh_nba_d20", "float", "N", "mm_sh_nba_d20"),
                F("mm_sh_nba_d60", "float", "N", "mm_sh_nba_d60"),
                F("mm_sh_nba_d120", "float", "N", "mm_sh_nba_d120"),
                F("mm_sh_nba_d240", "float", "N", "mm_sh_nba_d240"),
                F("mm_sh_cap_rc_d1", "float", "N", "mm_sh_cap_rc_d1"),
                F("mm_sh_cap_rc_d5", "float", "N", "mm_sh_cap_rc_d5"),
                F("mm_sh_cap_rc_d20", "float", "N", "mm_sh_cap_rc_d20"),
                F("mm_sh_cap_rc_d60", "float", "N", "mm_sh_cap_rc_d60"),
                F("mm_sh_cap_rc_d120", "float", "N", "mm_sh_cap_rc_d120"),
                F("mm_sh_nbv_d1", "int", "N", "mm_sh_nbv_d1"),
                F("mm_sh_nbv_d5", "int", "N", "mm_sh_nbv_d5"),
                F("mm_sh_nbv_d20", "int", "N", "mm_sh_nbv_d20"),
                F("mm_sh_nbv_d60", "int", "N", "mm_sh_nbv_d60"),
                F("mm_sh_nbv_d120", "int", "N", "mm_sh_nbv_d120"),
                F("mm_sh_nbv_d240", "int", "N", "mm_sh_nbv_d240"),
                F("mm_sh_nbp_d1", "float", "N", "mm_sh_nbp_d1"),
                F("mm_sh_nbp_d5", "float", "N", "mm_sh_nbp_d5"),
                F("mm_sh_nbp_d20", "float", "N", "mm_sh_nbp_d20"),
                F("mm_sh_nbp_d60", "float", "N", "mm_sh_nbp_d60"),
                F("mm_sh_nbp_d120", "float", "N", "mm_sh_nbp_d120"),
                F("mm_sh_nbp_d240", "float", "N", "mm_sh_nbp_d240"),
                F("mm_sh_nbpr_d1", "float", "N", "mm_sh_nbpr_d1"),
                F("mm_sh_nbpr_d5", "float", "N", "mm_sh_nbpr_d5"),
                F("mm_sh_nbpr_d20", "float", "N", "mm_sh_nbpr_d20"),
                F("mm_sh_nbpr_d60", "float", "N", "mm_sh_nbpr_d60"),
                F("mm_sh_nbpr_d120", "float", "N", "mm_sh_nbpr_d120"),
                F("mm_sh_nbpr_d240", "float", "N", "mm_sh_nbpr_d240"),
                F("mm_sh_cap_rc_d240", "float", "N", "mm_sh_cap_rc_d240"),
                F("last_data_date", "str", "N", "last_data_date"),
                F("mm_shc_v_r_d120", "float", "N", "mm_shc_v_r_d120"),
                F("mm_shc_v_r_d20", "float", "N", "mm_shc_v_r_d20"),
                F("mm_shc_v_r_d240", "float", "N", "mm_shc_v_r_d240"),
                F("mm_shc_v_r_d5", "float", "N", "mm_shc_v_r_d5"),
                F("mm_shc_v_r_d60", "float", "N", "mm_shc_v_r_d60"),
                F("mm_sh_cap_rc_q1", "float", "N", "mm_sh_cap_rc_q1"),
                F("mm_sh_cap_rc_q2", "float", "N", "mm_sh_cap_rc_q2"),
                F("mm_sh_cap_rc_q3", "float", "N", "mm_sh_cap_rc_q3"),
                F("mm_sh_cap_rc_q4", "float", "N", "mm_sh_cap_rc_q4"),
                F("mm_sh_nba_q1", "float", "N", "mm_sh_nba_q1"),
                F("mm_sh_nba_q2", "float", "N", "mm_sh_nba_q2"),
                F("mm_sh_nba_q3", "float", "N", "mm_sh_nba_q3"),
                F("mm_sh_nba_q4", "float", "N", "mm_sh_nba_q4"),
                F("mm_sh_nbv_q1", "int", "N", "mm_sh_nbv_q1"),
                F("mm_sh_nbv_q2", "int", "N", "mm_sh_nbv_q2"),
                F("mm_sh_nbv_q3", "int", "N", "mm_sh_nbv_q3"),
                F("mm_sh_nbv_q4", "int", "N", "mm_sh_nbv_q4"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: "last_data_date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_mssc", "cn/company/hot/mssc", "热度·大股东增减持汇总",
            "获取A股公司的大股东增减持汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("last_data_date", "str", "N", "last_data_date"),
                F("mssca_last", "float", "N", "mssca_last"),
                F("mssc_cap_rc_last", "float", "N", "mssc_cap_rc_last"),
                F("mssca_y1", "float", "N", "mssca_y1"),
                F("mssca_y2", "float", "N", "mssca_y2"),
                F("mssca_y3", "float", "N", "mssca_y3"),
                F("mssc_cap_rc_y1", "float", "N", "mssc_cap_rc_y1"),
                F("mssc_cap_rc_y2", "float", "N", "mssc_cap_rc_y2"),
                F("mssc_cap_rc_y3", "float", "N", "mssc_cap_rc_y3"),
                F("mssc_cap_rc_m6", "float", "N", "mssc_cap_rc_m6"),
                F("mssca_m6", "float", "N", "mssca_m6"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: "last_data_date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_mtasl", "cn/company/hot/mtasl", "热度·融资融券汇总",
            "获取A股公司最新的融资融券汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("last_data_date", "str", "N", "last_data_date"),
                F("spc", "float", "N", "spc"),
                F("mtaslb_fb", "int", "N", "mtaslb_fb"),
                F("mtaslb_sb", "int", "N", "mtaslb_sb"),
                F("mtaslb", "int", "N", "mtaslb"),
                F("mtaslb_mc_r", "float", "N", "mtaslb_mc_r"),
                F("mtaslb_fbc", "int", "N", "mtaslb_fbc"),
                F("mtaslb_smc", "int", "N", "mtaslb_smc"),
                F("npa_o_f_d1", "int", "N", "npa_o_f_d1"),
                F("npa_o_f_d5", "int", "N", "npa_o_f_d5"),
                F("npa_o_f_d20", "int", "N", "npa_o_f_d20"),
                F("npa_o_f_d60", "int", "N", "npa_o_f_d60"),
                F("npa_o_f_d120", "int", "N", "npa_o_f_d120"),
                F("fb_mc_rc_d1", "float", "N", "fb_mc_rc_d1"),
                F("fb_mc_rc_d5", "float", "N", "fb_mc_rc_d5"),
                F("fb_mc_rc_d20", "float", "N", "fb_mc_rc_d20"),
                F("fb_mc_rc_d60", "float", "N", "fb_mc_rc_d60"),
                F("fb_mc_rc_d120", "float", "N", "fb_mc_rc_d120"),
                F("fb_mc_rc_d240", "float", "N", "fb_mc_rc_d240"),
                F("npa_o_f_d240", "int", "N", "npa_o_f_d240"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: "last_data_date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_npd", "cn/company/hot/npd", "热度·派息",
            "获取A股公司的派息数据汇总。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("tpr_fl", "float", "N", "tpr_fl"),
                F("tnp_fl", "int", "N", "tnp_fl"),
                F("tda_fl", "int", "N", "tda_fl"),
                F("last_data_date", "str", "N", "last_data_date"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: "last_data_date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_ple", "cn/company/hot/ple", "热度·股权质押汇总",
            "获取A股公司的股权质押汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("ps_sc_r", "int", "N", "ps_sc_r"),
                F("pc", "int", "N", "pc"),
                F("ps", "int", "N", "ps"),
                F("ps_mc", "int", "N", "ps_mc"),
                F("ps_shbt10sh_r", "int", "N", "ps_shbt10sh_r"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: null),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_shnc", "cn/company/hot/shnc", "热度·股东人数变化",
            "获取A股公司的股东人数变化汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("shnc_rld", "str", "N", "shnc_rld"),
                F("shnc_rln", "int", "N", "shnc_rln"),
                F("shnc_d90", "float", "N", "shnc_d90"),
                F("shnc_qld", "str", "N", "shnc_qld"),
                F("shnc_qln", "int", "N", "shnc_qln"),
                F("shnc_q1", "float", "N", "shnc_q1"),
                F("shnc_q2", "float", "N", "shnc_q2"),
                F("shnc_q3", "float", "N", "shnc_q3"),
                F("shnc_y1", "float", "N", "shnc_y1"),
                F("shnc_y2", "float", "N", "shnc_y2"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: null),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_t_a", "cn/company/hot/t_a", "热度·龙虎榜汇总",
            "获取A股公司龙虎榜汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("last_data_date", "str", "N", "last_data_date"),
                F("tatnpa_last", "float", "N", "tatnpa_last"),
                F("tainpa_last", "int", "N", "tainpa_last"),
                F("tatnpa_y1", "float", "N", "tatnpa_y1"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: "last_data_date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_tr", "cn/company/hot/tr", "热度·换手率",
            "获取A股公司的换手率汇总数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("last_data_date", "str", "N", "last_data_date"),
                F("spc", "float", "N", "spc"),
                F("ta", "int", "N", "ta"),
                F("tr_d1", "float", "N", "tr_d1"),
                F("tr_d5", "float", "N", "tr_d5"),
                F("tr_d10", "float", "N", "tr_d10"),
                F("tr_d20", "float", "N", "tr_d20"),
                F("tr_d60", "float", "N", "tr_d60"),
                F("tr_d120", "float", "N", "tr_d120"),
                F("tr_d240", "float", "N", "tr_d240"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: "last_data_date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_hot_tr_dri", "cn/company/hot/tr_dri", "热度·分红再投入收益率",
            "获取A股公司分红再投入收益率（比涨跌幅更契合实际盈利情况）汇总数据（理杏仁采用分红再投入策略，模拟用户的实际账户计算收益率）。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("cagr_p_r_fs", "float", "N", "cagr_p_r_fs"),
                F("p_r_fs", "float", "N", "p_r_fs"),
                F("last_data_date", "str", "N", "last_data_date"),
                F("period_date", "str", "N", "period_date"),
                F("cagr_p_r_y3", "float", "N", "cagr_p_r_y3"),
                F("stockCode", "str", "N", "stockCode")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["sortName"] = "date", ["sortOrder"] = "desc" },
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "stockCode,last_data_date", DateField: "last_data_date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_indices", "cn/company/indices", "所属指数",
            "获取A股公司所属的指数列表。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, name) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("areaCode", "str", "N", "areaCode"),
                F("stockCode", "str", "N", "stockCode"),
                F("source", "str", "N", "source"),
                F("name", "str", "N", "name")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,name", DateField: null),

        new LixingerCompanyApiSpec(
            "lixinger_cn_industries", "cn/company/industries", "所属行业",
            "获取A股公司所属的行业分类。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, name) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("areaCode", "str", "N", "areaCode"),
                F("stockCode", "str", "N", "stockCode"),
                F("source", "str", "N", "source"),
                F("name", "str", "N", "name")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,name", DateField: null),

        new LixingerCompanyApiSpec(
            "lixinger_cn_inquiry", "cn/company/inquiry", "问询函",
            "获取交易所对A股公司的问询函记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, linkText) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("type", "str", "N", "type"),
                F("displayTypeText", "str", "N", "displayTypeText"),
                F("linkUrl", "str", "N", "linkUrl"),
                F("linkType", "str", "N", "linkType")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,linkText", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_major_shareholders_shares_change", "cn/company/major-shareholders-shares-change", "大股东增减持",
            "获取A股公司大股东的增减持记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("shareholderName", "str", "N", "shareholderName"),
                F("date", "str", "N", "date"),
                F("changeQuantity", "int", "N", "changeQuantity"),
                F("sharesChangeRatio", "float", "N", "sharesChangeRatio"),
                F("priceFloor", "float", "N", "priceFloor"),
                F("priceCeiling", "float", "N", "priceCeiling"),
                F("stockCode", "str", "N", "stockCode"),
                F("sharesChangeAmount", "float", "N", "sharesChangeAmount"),
                F("avgPrice", "float", "N", "avgPrice")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_majority_shareholders", "cn/company/majority-shareholders", "前十大股东",
            "获取A股公司前十大股东的持股明细。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, name) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("declarationDate", "str", "N", "declarationDate"),
                F("date", "str", "N", "date"),
                F("name", "str", "N", "name"),
                F("shareholderCategory", "str", "N", "shareholderCategory"),
                F("holdings", "int", "N", "holdings"),
                F("property", "str", "N", "property"),
                F("shareholderCategories", "json", "N", "shareholderCategories"),
                F("capitalization", "int", "N", "capitalization"),
                F("proportionOfCapitalization", "float", "N", "proportionOfCapitalization")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,name", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_margin_trading_and_securities_lending", "cn/company/margin-trading-and-securities-lending", "融资融券",
            "获取A股公司的每日融资融券明细数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("financingPurchaseAmount", "int", "N", "financingPurchaseAmount"),
                F("financingBalance", "int", "N", "financingBalance"),
                F("securitiesSellVolume", "int", "N", "securitiesSellVolume"),
                F("securitiesMargin", "int", "N", "securitiesMargin"),
                F("securitiesBalance", "int", "N", "securitiesBalance"),
                F("financingSecuritiesBalance", "int", "N", "financingSecuritiesBalance"),
                F("securitiesSellAmount", "int", "N", "securitiesSellAmount"),
                F("securitiesRepaymentAmount", "int", "N", "securitiesRepaymentAmount"),
                F("financingRepaymentAmount", "int", "N", "financingRepaymentAmount"),
                F("financingNetPurchaseAmount", "int", "N", "financingNetPurchaseAmount"),
                F("securitiesNetSellAmount", "int", "N", "securitiesNetSellAmount")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_market_data_margin_trading_and_securities_lending", "cn/company/market-data/margin-trading-and-securities-lending", "市场·融资融券",
            "获取A股整个市场的融资融券数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("financingPurchaseAmount", "int", "N", "financingPurchaseAmount"),
                F("financingRepaymentAmount", "str", "N", "financingRepaymentAmount"),
                F("financingBalance", "int", "N", "financingBalance"),
                F("securitiesSellVolume", "int", "N", "securitiesSellVolume"),
                F("securitiesRepaymentVolume", "str", "N", "securitiesRepaymentVolume"),
                F("securitiesMargin", "int", "N", "securitiesMargin"),
                F("securitiesBalance", "int", "N", "securitiesBalance"),
                F("financingSecuritiesBalance", "int", "N", "financingSecuritiesBalance"),
                F("marginableSecuritiesMarketCap", "int", "N", "marginableSecuritiesMarketCap"),
                F("guaranteeFundAmount", "int", "N", "guaranteeFundAmount"),
                F("totalCollateralAmount", "int", "N", "totalCollateralAmount"),
                F("avgMaintenanceMarginRatio", "float", "N", "avgMaintenanceMarginRatio")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_market_data_mutual_market", "cn/company/market-data/mutual-market", "市场·互联互通",
            "获取A股整个市场的互联互通（北向）每日成交数据以及每日成交前十数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "全市场一次拉取，按行内 stockCode 幂等 upsert。",
            new[]
            {
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("mutualMarketType", "str", "N", "mutualMarketType"),
                F("exchange", "str", "N", "exchange"),
                F("currency", "str", "N", "currency"),
                F("totalTurnover", "int", "N", "totalTurnover"),
                F("totalTradeCount", "int", "N", "totalTradeCount"),
                F("netBuyAmount", "str", "N", "netBuyAmount"),
                F("dailyTopTenList", "json", "N", "dailyTopTenList")
            },
            NeedsStockCode: false,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.AllAtOnce,
            RowKeyFields: "date,mutualMarketType,exchange", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_measures", "cn/company/measures", "监管措施",
            "获取证监会对A股公司的监管措施记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, linkText) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("type", "str", "N", "type"),
                F("displayTypeText", "str", "N", "displayTypeText"),
                F("linkText", "str", "N", "linkText"),
                F("linkUrl", "str", "N", "linkUrl"),
                F("linkType", "str", "N", "linkType"),
                F("referent", "str", "N", "referent")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,linkText", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_mutual_market", "cn/company/mutual-market", "互联互通持股",
            "获取A股公司的A股通（北向）持仓数据，注意从2024-8-16日起，日数据改成每个季度披露一次，故而2024-8-16日以前时按日披露，过后按季度披露。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("shareholdings", "int", "N", "shareholdings")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_nolimit_shareholders", "cn/company/nolimit-shareholders", "前十大流通股东",
            "获取A股公司前十大流通股东的持股明细。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, name) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("declarationDate", "str", "N", "declarationDate"),
                F("date", "str", "N", "date"),
                F("name", "str", "N", "name"),
                F("shareholderCategory", "str", "N", "shareholderCategory"),
                F("holdings", "int", "N", "holdings"),
                F("property", "str", "N", "property"),
                F("properties", "json", "N", "properties"),
                F("shareholderCategories", "json", "N", "shareholderCategories"),
                F("outstandingSharesA", "int", "N", "outstandingSharesA"),
                F("proportionOfOutstandingSharesA", "float", "N", "proportionOfOutstandingSharesA")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,name", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_operating_data", "cn/company/operating-data", "经营数据",
            "获取A股公司的主要经营数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("declarationDate", "str", "N", "declarationDate"),
                F("dataList", "json", "N", "dataList"),
                F("startDate", "str", "N", "startDate")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_operation_revenue_constitution", "cn/company/operation-revenue-constitution", "营收构成",
            "获取A股公司主营业务收入构成明细。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("declarationDate", "str", "N", "declarationDate"),
                F("dataList", "json", "N", "dataList"),
                F("d_oi", "int", "N", "d_oi"),
                F("o_oi", "int", "N", "o_oi"),
                F("o_oc", "int", "N", "o_oc"),
                F("o_gp_m", "float", "N", "o_gp_m")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_pledge", "cn/company/pledge", "股权质押",
            "获取A股公司股东股权质押的详细记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, pledgor) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("pledgor", "str", "N", "pledgor"),
                F("pledgee", "str", "N", "pledgee"),
                F("pledgeMatters", "str", "N", "pledgeMatters"),
                F("pledgeSharesNature", "str", "N", "pledgeSharesNature"),
                F("pledgeAmount", "int", "N", "pledgeAmount"),
                F("pledgePercentageOfTotalEquity", "float", "N", "pledgePercentageOfTotalEquity"),
                F("pledgeStartDate", "str", "N", "pledgeStartDate"),
                F("pledgeEndDate", "str", "N", "pledgeEndDate"),
                F("accumulatedPledgePercentageOfTotalEquity", "float", "N", "accumulatedPledgePercentageOfTotalEquity")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,pledgor", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_profile", "cn/company/profile", "公司概况",
            "获取A股公司的背景概况信息。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, name) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("city", "str", "N", "city"),
                F("province", "str", "N", "province"),
                F("companyName", "str", "N", "companyName"),
                F("historyStockNames", "json", "N", "historyStockNames"),
                F("stockCode", "str", "N", "stockCode"),
                F("actualControllerTypes", "str", "N", "actualControllerTypes"),
                F("actualControllerName", "str", "N", "actualControllerName")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,name", DateField: null),

        new LixingerCompanyApiSpec(
            "lixinger_cn_senior_executive_shares_change", "cn/company/senior-executive-shares-change", "高管增减持",
            "获取A股公司高管的增减持记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("shareholderName", "str", "N", "shareholderName"),
                F("relationBetweenES", "str", "N", "relationBetweenES"),
                F("executiveName", "str", "N", "executiveName"),
                F("duty", "str", "N", "duty"),
                F("beforeChangeShares", "int", "N", "beforeChangeShares"),
                F("changedShares", "int", "N", "changedShares"),
                F("afterChangeShares", "int", "N", "afterChangeShares"),
                F("avgPrice", "float", "N", "avgPrice"),
                F("changeReason", "str", "N", "changeReason"),
                F("date", "str", "N", "date"),
                F("stockCode", "str", "N", "stockCode"),
                F("changedSharesForCapitalizationProportion", "int", "N", "changedSharesForCapitalizationProportion"),
                F("sharesChangeAmount", "int", "N", "sharesChangeAmount")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_shareholders_interaction", "cn/company/shareholders-interaction", "shareholders-interaction",
            "获取A股公司的互动易信息。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("publishUser", "str", "N", "publishUser"),
                F("publishContent", "str", "N", "publishContent"),
                F("declarationDate", "str", "N", "declarationDate"),
                F("replyContent", "str", "N", "replyContent"),
                F("date", "str", "N", "date")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_shareholders_num", "cn/company/shareholders-num", "股东人数",
            "获取A股公司的股东人数数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("num", "int", "N", "num"),
                F("total", "int", "N", "total"),
                F("shareholdersNumberChangeRate", "float", "N", "shareholdersNumberChangeRate"),
                F("spc", "float", "N", "spc")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_suppliers", "cn/company/suppliers", "供应商",
            "获取A股公司的供应商构成数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date, declarationDate) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("declarationDate", "str", "N", "declarationDate"),
                F("dataList", "json", "N", "dataList"),
                F("top5Supplier", "json", "N", "top5Supplier")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date,declarationDate", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_trading_abnormal", "cn/company/trading-abnormal", "龙虎榜",
            "获取A股公司登上龙虎榜的记录。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("reasonForDisclosure", "str", "N", "reasonForDisclosure"),
                F("totalPurchaseAmount", "float", "N", "totalPurchaseAmount"),
                F("institutionBuyAmount", "float", "N", "institutionBuyAmount"),
                F("totalSellAmount", "float", "N", "totalSellAmount"),
                F("institutionSellAmount", "float", "N", "institutionSellAmount"),
                F("institutionBuyCount", "int", "N", "institutionBuyCount"),
                F("institutionSellCount", "int", "N", "institutionSellCount"),
                F("totalNetPurchaseAmount", "float", "N", "totalNetPurchaseAmount"),
                F("institutionNetPurchaseAmount", "float", "N", "institutionNetPurchaseAmount"),
                F("stockCode", "str", "N", "stockCode"),
                F("buyList", "json", "N", "buyList"),
                F("sellList", "json", "N", "sellList")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: null,
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date"),

        new LixingerCompanyApiSpec(
            "lixinger_cn_volatility", "cn/company/volatility", "波动率",
            "获取A股公司的历史年化波动率数据。", 0,
            "需在「Token 管理」配置理杏仁 Token；按接口要求传参。",
            "遍历本地股票代码逐只拉取，按 (stockCode, date) 幂等 upsert。",
            new[]
            {
                F("stockCode", "str", "Y", "股票代码，如 000001"),
                F("startDate", "str", "N", "起始日期"),
                F("endDate", "str", "N", "结束日期")
            },
            new[]
            {
                F("date", "str", "N", "date"),
                F("value", "float", "N", "value")
            },
            NeedsStockCode: true,
            NeedsStartDate: true,
            FixedParams: new Dictionary<string, object?> { ["volatilityDays"] = 20 },
            FetchMode: LixingerFetchMode.PerStock,
            RowKeyFields: "stockCode,date", DateField: "date")
    };


    public static LixingerCompanyApiSpec? Get(string key)
        => All.FirstOrDefault(s => string.Equals(s.Key, key, StringComparison.OrdinalIgnoreCase));

    public static string DocUrl(LixingerCompanyApiSpec spec)
        => $"https://www.lixinger.com/open/api/doc?api-key={Uri.EscapeDataString(spec.ApiName)}";
}
