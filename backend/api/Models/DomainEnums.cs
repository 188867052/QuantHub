namespace QuantFold.Api.Models;

/// <summary>
/// 业务状态与类型枚举。成员名与数据库中既有的 TEXT 值、前端 JSON 值完全一致，
/// 实体通过 EF HasConversion&lt;string&gt;() 持久化，API 通过全局 JsonStringEnumConverter 输出，
/// 因此本次类型化不改变数据库列值，也不改变前端契约。
/// </summary>

/// <summary>订单状态。</summary>
public enum OrderStatus
{
    Confirmed,
    Submitted,
    Cancelled,
    Refunded
}

/// <summary>商品 / 订单明细类型。</summary>
public enum OfferKind
{
    Package,
    Item,
    Dataset
}

/// <summary>商品渠道。</summary>
public enum OfferChannel
{
    download,
    api
}

/// <summary>同步运行日志级别。</summary>
public enum SyncLogLevel
{
    INFO,
    WARN,
    ERROR
}

/// <summary>网盘链接有效性检查状态。</summary>
public enum LinkCheckStatus
{
    valid,
    invalid,
    unknown
}

/// <summary>工单状态。</summary>
public enum TicketStatus
{
    Submitted,
    InProgress,
    Resolved,
    Closed
}

/// <summary>工单类型。</summary>
public enum TicketType
{
    CustomData,
    Support
}

/// <summary>站内通知类型。</summary>
public enum NotificationKind
{
    Order,
    OrderAdmin,
    Support
}

/// <summary>迁移脚本执行状态。</summary>
public enum MigrationStatus
{
    Applied,
    Failed,
    Legacy
}

/// <summary>迁移脚本类型（按所在目录分类）。</summary>
public enum MigrationScriptType
{
    Init,
    Seed,
    Once,
    Legacy,
    /// <summary>声明式 schema 同步自动生成的 DDL（新增列/索引增删）。</summary>
    Schema
}
