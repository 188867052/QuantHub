// 前后端共用的枚举值。字段名与取值必须与后端 Models/DomainEnums.cs 及既有枚举保持一致：
// 后端 entity 通过 EF HasConversion<string>() 存 TEXT，API 通过 JsonStringEnumConverter 输出成员名，
// 因此这里的值就是接口里实际出现的字符串，改动会破坏契约。

// 订单状态
export const OrderStatus: Readonly<Record<string, string>> = Object.freeze({
  Confirmed: "Confirmed",
  Submitted: "Submitted",
  Cancelled: "Cancelled",
  Refunded: "Refunded"
});

// 商品 / 订单明细类型
export const OfferKind: Readonly<Record<string, string>> = Object.freeze({
  Package: "Package",
  Item: "Item",
  Dataset: "Dataset"
});

// 商品渠道
export const OfferChannel: Readonly<Record<string, string>> = Object.freeze({
  download: "download",
  api: "api"
});

// 工单状态
export const TicketStatus: Readonly<Record<string, string>> = Object.freeze({
  Submitted: "Submitted",
  InProgress: "InProgress",
  Resolved: "Resolved",
  Closed: "Closed"
});

// 工单类型
export const TicketType: Readonly<Record<string, string>> = Object.freeze({
  CustomData: "CustomData",
  Support: "Support"
});

// 同步运行状态（后端已有 SyncRunStatus / SyncTriggerKind / SyncLogLevel）
export const SyncRunStatus: Readonly<Record<string, string>> = Object.freeze({
  Running: "Running",
  Success: "Success",
  Failed: "Failed"
});

// 网盘链接检查状态
export const LinkCheckStatus: Readonly<Record<string, string>> = Object.freeze({
  valid: "valid",
  invalid: "invalid",
  unknown: "unknown"
});

// 迁移脚本执行状态
export const MigrationStatus: Readonly<Record<string, string>> = Object.freeze({
  Applied: "Applied",
  Failed: "Failed",
  Legacy: "Legacy"
});

// 迁移脚本类型（按所在目录分类）
export const MigrationScriptType: Readonly<Record<string, string>> = Object.freeze({
  Init: "Init",
  Seed: "Seed",
  Once: "Once",
  Legacy: "Legacy"
});
