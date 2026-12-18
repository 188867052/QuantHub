// 数据监控页面（列表/详情）共用的运行状态与格式化工具。

export const STATUS_BADGE = {
  Running: "sync-badge sync-badge-running",
  Success: "sync-badge sync-badge-success",
  Failed: "sync-badge sync-badge-failed"
};

export const statusLabel = (status) =>
  status === "Running" ? "运行中" : status === "Success" ? "成功" : status === "Failed" ? "失败" : status;

// Tushare 交易日是 YYYYMMDD 字符串，展示成 YYYY-MM-DD。
export const formatTradeDate = (value) => {
  if (!value) return "—";
  return value.length === 8 ? `${value.slice(0, 4)}-${value.slice(4, 6)}-${value.slice(6, 8)}` : value;
};

export const formatDuration = (ms) => {
  const value = Number(ms ?? 0);
  return value < 1000 ? `${value} ms` : `${(value / 1000).toLocaleString("zh-CN", { maximumFractionDigits: 2 })} s`;
};
