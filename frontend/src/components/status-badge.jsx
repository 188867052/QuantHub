// 同步运行状态徽章：统一 class 映射与文案，避免各页面重复拼装 STATUS_BADGE + statusLabel。
import { STATUS_BADGE, statusLabel } from "../lib/data-monitor.js";

export function StatusBadge({ status, prefix = "", className = "" }) {
  if (!status) return null;
  const badgeClass = STATUS_BADGE[status] ?? "sync-badge";
  return <span className={`${badgeClass}${className ? ` ${className}` : ""}`}>
    {prefix}{statusLabel(status)}
  </span>;
}
