// 全站共用的格式化工具，避免各页面重复实现同一套逻辑。

export const PAGE_SIZE_OPTIONS = [10, 20, 50];

// 调用记录类页面（登录记录、客户 API 统计）数据量偏大，默认从 20 起。
export const LARGE_PAGE_SIZE_OPTIONS = [20, 50, 100];

const BEIJING_OFFSET_MINUTES = 8 * 60;
const pad2 = (value) => String(value).padStart(2, "0");

// Intl.NumberFormat 构造成本较高，而 formatCount 等在表格里会被逐行调用；
// 复用单例 formatter，避免每次格式化都重新做 locale 解析与资源分配。
const numberFormatters = {
  integer: new Intl.NumberFormat("zh-CN"),
  fraction1: new Intl.NumberFormat("zh-CN", { maximumFractionDigits: 1 }),
  fraction2: new Intl.NumberFormat("zh-CN", { maximumFractionDigits: 2 })
};

// 后端返回的时间大多是不带时区后缀的 UTC 字符串，这里统一补 Z 再交给 Date 解析。
const parseUtc = (value) => {
  if (!value) return null;
  const raw = typeof value === "string" && !/(Z|[+-]\d{2}:?\d{2})$/i.test(value) ? `${value}Z` : value;
  const date = new Date(raw);
  return Number.isNaN(date.getTime()) ? null : date;
};

export const formatTime = (value, empty = "—") => {
  const date = parseUtc(value);
  return date ? date.toLocaleString("zh-CN", { hour12: false }) : empty;
};

// 后台管理页统一按北京时间展示，避免运营在北京以外的电脑上看到偏移后的时间。
export const formatBeijingTime = (value, empty = "—") => {
  const date = parseUtc(value);
  return date ? date.toLocaleString("zh-CN", { hour12: false, timeZone: "Asia/Shanghai" }) : empty;
};

// 表格内的紧凑北京时间：MM-DD HH:mm，完整值放 title，避免撑宽列。
export const formatCompactBeijingTime = (value, empty = "—") => {
  const date = parseUtc(value);
  if (!date) return empty;
  const bj = new Date(date.getTime() + BEIJING_OFFSET_MINUTES * 60 * 1000);
  return `${pad2(bj.getUTCMonth() + 1)}-${pad2(bj.getUTCDate())} ${pad2(bj.getUTCHours())}:${pad2(bj.getUTCMinutes())}`;
};

// 耗时：不足 1 秒按毫秒展示，超过则换算成秒并保留两位小数。
export const formatDuration = (value) => {
  const ms = Number(value ?? 0);
  return ms < 1000 ? `${ms} ms` : `${numberFormatters.fraction2.format(ms / 1000)} s`;
};

// 固定按毫秒展示（接口 / 脚本耗时），只保留 1 位小数，避免表格里出现过长小数。
export const formatMilliseconds = (value) =>
  `${numberFormatters.fraction1.format(Number(value ?? 0))} ms`;

// ISO 时间转 <input type="datetime-local"> 需要的本地时间字符串。
export const toLocalInput = (value) => {
  const date = parseUtc(value);
  if (!date) return "";
  return `${date.getFullYear()}-${pad2(date.getMonth() + 1)}-${pad2(date.getDate())}T${pad2(date.getHours())}:${pad2(date.getMinutes())}`;
};

export const formatMoney = (value) =>
  `¥${numberFormatters.fraction2.format(Number(value ?? 0))}`;

export const formatCount = (value) => numberFormatters.integer.format(Number(value ?? 0));

// 多行文本转数组：后台表单里「每行一条」的输入统一走这里。
export const splitLines = (text) =>
  (text || "").split(/\r?\n/).map((line) => line.trim()).filter(Boolean);

export const shorten = (value, max = 42) =>
  (value ?? "").length > max ? `${(value ?? "").slice(0, max)}…` : (value ?? "");

// Token 明文较长（qf_ + 64 位），列表里保留首尾便于辨识，中间省略；完整值放 title。
export const maskToken = (value, head = 12, tail = 4) => {
  const token = value ?? "";
  return token.length > head + tail + 1 ? `${token.slice(0, head)}…${token.slice(-tail)}` : token;
};
