// 全站共用的格式化工具，避免各页面重复实现同一套逻辑。

export const PAGE_SIZE_OPTIONS = [10, 20, 50];

// 后端返回的时间大多是不带时区后缀的 UTC 字符串，这里统一补 Z 再按浏览器本地时区展示。
export const formatTime = (value, empty = "—") => {
  if (!value) return empty;
  const raw = typeof value === "string" && !/(Z|[+-]\d{2}:?\d{2})$/i.test(value) ? `${value}Z` : value;
  const date = new Date(raw);
  return Number.isNaN(date.getTime()) ? empty : date.toLocaleString("zh-CN", { hour12: false });
};

export const formatMoney = (value) =>
  `¥${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 2 })}`;

export const formatCount = (value) => Number(value ?? 0).toLocaleString("zh-CN");

// 多行文本转数组：后台表单里「每行一条」的输入统一走这里。
export const splitLines = (text) =>
  (text || "").split(/\r?\n/).map((line) => line.trim()).filter(Boolean);

export const shorten = (value, max = 42) =>
  (value ?? "").length > max ? `${(value ?? "").slice(0, max)}…` : (value ?? "");
