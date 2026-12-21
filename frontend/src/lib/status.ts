/** 统一的状态色调 class 拼装，供日志与发布记录等页面共用，避免各写一遍三元表达式。 */
export type StatusTone = "ok" | "warn" | "error";

export function statusToneClass(tone: StatusTone, prefix = "log-status"): string {
  return `${prefix} ${prefix}-${tone}`;
}
