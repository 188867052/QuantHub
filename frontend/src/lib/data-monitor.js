// 数据监控页面（列表/详情）共用的运行状态与格式化工具。
import { SyncRunStatus } from "./enums.js";

// 耗时格式与全局一致，直接复用 lib/format.js 的实现。
export { formatDuration } from "./format.js";

export const STATUS_BADGE = {
  [SyncRunStatus.Running]: "sync-badge sync-badge-running",
  [SyncRunStatus.Success]: "sync-badge sync-badge-success",
  [SyncRunStatus.Failed]: "sync-badge sync-badge-failed"
};

export const statusLabel = (status) =>
  status === SyncRunStatus.Running ? "运行中" : status === SyncRunStatus.Success ? "成功" : status === SyncRunStatus.Failed ? "失败" : status ?? "—";

// Tushare 交易日是 YYYYMMDD 字符串，展示成 YYYY-MM-DD。
export const formatTradeDate = (value) => {
  if (!value) return "—";
  return value.length === 8 ? `${value.slice(0, 4)}-${value.slice(4, 6)}-${value.slice(6, 8)}` : value;
};
