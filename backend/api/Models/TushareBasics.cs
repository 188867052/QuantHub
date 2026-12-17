namespace QuantFold.Api.Models;

// Tushare「基础数据」菜单的本地落库实体，每个实体对应一个同步任务（Services/Sync/Jobs）。
// 日期字段与 Tushare 一致，使用 YYYYMMDD 字符串保存；金额/比例等指标使用可空 double。

/// <summary>每日股本（盘前）stk_premarket (doc_id=329)。主键 (TradeDate, TsCode)。</summary>
public sealed class StockPremarket
{
    public string TradeDate { get; set; } = string.Empty;
    public string TsCode { get; set; } = string.Empty;
    public double? TotalShare { get; set; }
    public double? FloatShare { get; set; }
    public double? PreClose { get; set; }
    public double? UpLimit { get; set; }
    public double? DownLimit { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>交易日历 trade_cal (doc_id=26)。主键 (Exchange, CalDate)。</summary>
public sealed class TradeCal
{
    public string Exchange { get; set; } = string.Empty;
    public string CalDate { get; set; } = string.Empty;
    public string? IsOpen { get; set; }
    public string? PretradeDate { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>ST 股票列表 stock_st (doc_id=397)。主键 (TsCode, TradeDate)。</summary>
public sealed class StockSt
{
    public string TsCode { get; set; } = string.Empty;
    public string TradeDate { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Type { get; set; }
    public string? TypeName { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>ST 风险警示板股票 st (doc_id=423)。主键 (TsCode, PubDate, ImpDate, StType)。</summary>
public sealed class StRiskStock
{
    public string TsCode { get; set; } = string.Empty;
    public string PubDate { get; set; } = string.Empty;
    public string ImpDate { get; set; } = string.Empty;
    public string StType { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? StReason { get; set; }
    public string? StExplain { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>沪深港通股票列表 stock_hsgt (doc_id=398)。主键 (TsCode, TradeDate, Type)。</summary>
public sealed class HsgtStock
{
    public string TsCode { get; set; } = string.Empty;
    public string TradeDate { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? TypeName { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>股票曾用名 namechange (doc_id=100)。主键 (TsCode, StartDate, Name)。</summary>
public sealed class NameChange
{
    public string TsCode { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? EndDate { get; set; }
    public string? AnnDate { get; set; }
    public string? ChangeReason { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>上市公司基本信息 stock_company (doc_id=112)。主键 TsCode。</summary>
public sealed class StockCompany
{
    public string TsCode { get; set; } = string.Empty;
    public string? ComName { get; set; }
    public string? ComId { get; set; }
    public string? Exchange { get; set; }
    public string? Chairman { get; set; }
    public string? Manager { get; set; }
    public string? Secretary { get; set; }
    public double? RegCapital { get; set; }
    public string? SetupDate { get; set; }
    public string? Province { get; set; }
    public string? City { get; set; }
    public string? Introduction { get; set; }
    public string? Website { get; set; }
    public string? Email { get; set; }
    public string? Office { get; set; }
    public int? Employees { get; set; }
    public string? MainBusiness { get; set; }
    public string? BusinessScope { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>上市公司管理层 stk_managers (doc_id=193)。主键 (TsCode, AnnDate, Name, Title, BeginDate)。</summary>
public sealed class StockManager
{
    public string TsCode { get; set; } = string.Empty;
    public string AnnDate { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string BeginDate { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public string? Lev { get; set; }
    public string? Edu { get; set; }
    public string? National { get; set; }
    public string? Birthday { get; set; }
    public string? EndDate { get; set; }
    public string? Resume { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>管理层薪酬和持股 stk_rewards (doc_id=194)。主键 (TsCode, EndDate, Name, Title)。</summary>
public sealed class StockReward
{
    public string TsCode { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? AnnDate { get; set; }
    public double? Reward { get; set; }
    public double? HoldVol { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>北交所新旧代码对照表 bse_mapping (doc_id=375)。主键 (OCode, NCode)。</summary>
public sealed class BseMapping
{
    public string OCode { get; set; } = string.Empty;
    public string NCode { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? ListDate { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>IPO 新股列表 new_share (doc_id=123)。主键 TsCode。</summary>
public sealed class NewShare
{
    public string TsCode { get; set; } = string.Empty;
    public string? SubCode { get; set; }
    public string? Name { get; set; }
    public string? IpoDate { get; set; }
    public string? IssueDate { get; set; }
    public double? Amount { get; set; }
    public double? MarketAmount { get; set; }
    public double? Price { get; set; }
    public double? Pe { get; set; }
    public double? LimitAmount { get; set; }
    public double? Funds { get; set; }
    public double? Ballot { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>股票历史列表 bak_basic (doc_id=262)。主键 (TradeDate, TsCode)。</summary>
public sealed class BakBasic
{
    public string TradeDate { get; set; } = string.Empty;
    public string TsCode { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Industry { get; set; }
    public string? Area { get; set; }
    public double? Pe { get; set; }
    public double? FloatShare { get; set; }
    public double? TotalShare { get; set; }
    public double? TotalAssets { get; set; }
    public double? LiquidAssets { get; set; }
    public double? FixedAssets { get; set; }
    public double? Reserved { get; set; }
    public double? ReservedPershare { get; set; }
    public double? Eps { get; set; }
    public double? Bvps { get; set; }
    public double? Pb { get; set; }
    public string? ListDate { get; set; }
    public double? Undp { get; set; }
    public double? PerUndp { get; set; }
    public double? RevYoy { get; set; }
    public double? ProfitYoy { get; set; }
    public double? Gpr { get; set; }
    public double? Npr { get; set; }
    public int? HolderNum { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}

/// <summary>A股日线行情 daily (doc_id=27)。主键 (TsCode, TradeDate)；由 Python 任务 python/daily_sync.py 写入。</summary>
public sealed class DailyQuote
{
    public string TsCode { get; set; } = string.Empty;
    public string TradeDate { get; set; } = string.Empty;
    public double? Open { get; set; }
    public double? High { get; set; }
    public double? Low { get; set; }
    public double? Close { get; set; }
    public double? PreClose { get; set; }
    public double? Change { get; set; }
    public double? PctChg { get; set; }
    public double? Vol { get; set; }
    public double? Amount { get; set; }
    public double? AhVol { get; set; }
    public double? AhAmount { get; set; }
    public DateTime SyncedAtUtc { get; set; }
}
