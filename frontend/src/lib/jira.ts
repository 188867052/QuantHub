// Release 记录页把 commit title 里的 Jira 编号（如 QUANT-5）渲染成可点击链接。
// Jira Lite 详情页按数据库 Id 定位（/p/QUANT/issues/{id}），不是展示编号 QUANT-N，
// 所以这里维护一份「展示编号 → Issues.Id」映射；每次在 QUANT 看板新建 issue 后【必须】追加一行，
// 否则该编号在 Release 页只会显示为纯文本（不可点击）。漏登记过的编号见下方映射。
// 历史 commit 曾使用 SSO-N 前缀（当时记录已迁到 QUANT 项目），parseJiraRefs 同时兼容两种前缀。
// 注：SSO-1 / SSO-2 两条记录已迁回 SSO 看板（/p/SSO/issues/41、42），此处不再登记，避免指向已删除的 QUANT issue 造成死链。
// 映射随前端构建打包，不依赖运行时访问 Jira，构建机无需 Jira 凭据。

const JIRA_BASE_URL = "http://122.51.32.81:8082";
const JIRA_PROJECT_KEY = "QUANT";

/** QUANT-N 展示编号 → Jira Issues.Id（数据库主键）。新增 issue 时把编号和 Id 追加到这里。 */
const ISSUE_ID_BY_NUMBER: Record<number, number> = {
  3: 32,
  4: 36,
  5: 39,
  6: 47,
  7: 75,
  8: 100,
  9: 150,
  10: 152,
  11: 154,
  12: 156,
  13: 157,
  14: 161,
  15: 188,
  16: 214
};

export interface JiraRef {
  kind: "text" | "issue";
  text: string;
  number?: number;
  url?: string;
}

/** 编号 → Jira 详情页 URL；未登记的编号返回 null，调用方降级为纯文本。 */
export function jiraIssueUrl(number: number): string | null {
  const id = ISSUE_ID_BY_NUMBER[number];
  return id ? `${JIRA_BASE_URL}/p/${JIRA_PROJECT_KEY}/issues/${id}` : null;
}

/**
 * 把 commit subject 按 QUANT-N / SSO-N 切成文本 / 链接片段，供 React 渲染成可点击链接。
 * 未登记的编号（映射里没有）保留为纯文本，不会生成死链。
 */
export function parseJiraRefs(subject: string): JiraRef[] {
  const parts: JiraRef[] = [];
  const pattern = /\b(?:QUANT|SSO)-(\d+)\b/g;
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
