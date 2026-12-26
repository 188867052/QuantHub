// Release 记录页把 commit title 里的 Jira 编号（如 QUANT-5）渲染成可点击链接。
// Jira Lite 新版详情页按全局唯一的 issue key 定位（/p/issues/QUANT-5），
// 不再按数据库 Id 定位，也不需要维护「编号 → Id」映射：新 issue 无需登记即可点击。
// 历史 commit 曾使用 SSO-N 前缀（当时记录已迁到 QUANT 项目），parseJiraRefs 同时兼容两种前缀。
// 注：SSO-1 / SSO-2 已迁回 SSO 看板，QUANT 项目编号从 3 开始，这两个编号保留为纯文本避免死链。
// 链接规则随前端构建打包，不依赖运行时访问 Jira，构建机无需 Jira 凭据。

// Jira 站点地址不写死：优先构建期注入的 VITE_JIRA_BASE_URL，
// 未配置时按当前访问页面的协议与主机名（Jira 与站点同机部署在 8482 端口）推导，换域名/上线新主机无需改代码。
function resolveJiraBaseUrl(): string {
  const configured = (import.meta.env.VITE_JIRA_BASE_URL ?? "").trim().replace(/\/+$/, "");
  if (configured) return configured;
  if (typeof window === "undefined" || !window.location?.hostname) return "";
  return `${window.location.protocol}//${window.location.hostname}:8482`;
}

const JIRA_BASE_URL = resolveJiraBaseUrl();
const JIRA_PROJECT_KEY = "QH";

// 已从 QUANT 项目迁出或不存在的历史编号，按 key 会指向不存在 issue，降级为纯文本。
const MIGRATED_OUT_NUMBERS = new Set([1, 2]);

export interface JiraRef {
  kind: "text" | "issue";
  text: string;
  number?: number;
  url?: string;
}

/** 编号 → Jira 详情页 URL；迁出的历史编号或非法编号返回 null，调用方降级为纯文本。 */
export function jiraIssueUrl(number: number): string | null {
  if (!Number.isInteger(number) || number <= 0 || MIGRATED_OUT_NUMBERS.has(number)) return null;
  return `${JIRA_BASE_URL}/p/issues/${JIRA_PROJECT_KEY}-${number}`;
}

/**
 * 把 commit subject 按 QUANT-N / SSO-N 切成文本 / 链接片段，供 React 渲染成可点击链接。
 * 新版按 issue key 生成 URL，无需在映射表里登记；只有迁出的历史编号会保留为纯文本。
 */
export function parseJiraRefs(subject: string): JiraRef[] {
  const parts: JiraRef[] = [];
  const pattern = /\b(?:QUANT|QH|SSO)-(\d+)\b/g;
  let last = 0;
  let match: RegExpExecArray | null;
  while ((match = pattern.exec(subject)) !== null) {
    const index = match.index;
    if (index > last) parts.push({ kind: "text", text: subject.slice(last, index) });
    const number = Number(match[1]);
    const url = jiraIssueUrl(number);
    parts.push(url
      ? { kind: "issue", text: match[0], number, url }
      : { kind: "text", text: match[0] });
    last = index + match[0].length;
  }
  if (last < subject.length) parts.push({ kind: "text", text: subject.slice(last) });
  return parts;
}
