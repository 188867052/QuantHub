// releases 页用相邻两个发布的 commit sha 计算「这次发布了哪些提交」。
// 历史数据在构建时由 scripts/export-git-history.mjs 导出到 /git-history.json。
export interface GitCommit {
  sha: string;
  short: string;
  parents: string[];
  author: string;
  date: string;
  subject: string;
}

export interface GitHistory {
  generatedAt: string;
  commits: GitCommit[];
}

let cached: Promise<GitHistory | null> | null = null;

/** 加载静态提交历史；失败时返回 null，页面据此降级提示。只加载一次。 */
export function loadGitHistory(): Promise<GitHistory | null> {
  if (!cached) {
    cached = fetch("/git-history.json")
      .then((response) => (response.ok ? response.json() as Promise<GitHistory> : null))
      .catch(() => null);
  }
  return cached;
}

/** 把 batchId（完整/短 sha、tag、分支名）解析成历史里的 commit。nogit- 与找不到的返回 null。 */
export function resolveCommit(history: GitHistory | null, ref: string | null | undefined): GitCommit | null {
  if (!history || !ref) return null;
  const value = ref.trim();
  if (!value || value.startsWith("nogit-")) return null;
  const lower = value.toLowerCase();
  const exact = history.commits.find((c) => c.sha.toLowerCase() === lower);
  if (exact) return exact;
  // 短 sha 前缀匹配（至少 4 位，避免误命中）。
  if (lower.length >= 4) {
    const prefix = history.commits.filter((c) => c.sha.toLowerCase().startsWith(lower));
    if (prefix.length === 1) return prefix[0];
  }
  return null;
}

/** 沿 parents 收集从 start 可达的全部 commit sha。 */
function reachable(history: GitHistory, start: GitCommit): Set<string> {
  const bySha = new Map(history.commits.map((c) => [c.sha, c]));
  const seen = new Set<string>();
  const stack = [start.sha];
  while (stack.length > 0) {
    const sha = stack.pop()!;
    if (seen.has(sha)) continue;
    seen.add(sha);
    const commit = bySha.get(sha);
    if (commit) stack.push(...commit.parents);
  }
  return seen;
}

/**
 * 计算 base..head 之间的 commit（git 语义）：从 head 可达、但从 base 不可达的提交。
 * base 解析不到（如旧版导入、首个 release）时退化为列出 head 的全部祖先。
 * 结果按提交时间倒序，与发布页「最新在前」的口径一致。
 */
export function commitsBetween(
  history: GitHistory | null,
  baseRef: string | null | undefined,
  headRef: string | null | undefined
): GitCommit[] {
  const head = resolveCommit(history, headRef);
  if (!head || !history) return [];
  const base = resolveCommit(history, baseRef);
  const fromBase = base ? reachable(history, base) : new Set<string>();

  const bySha = new Map(history.commits.map((c) => [c.sha, c]));
  const result: GitCommit[] = [];
  const visited = new Set<string>();
  const stack = [head.sha];
  while (stack.length > 0) {
    const sha = stack.pop()!;
    if (visited.has(sha) || fromBase.has(sha)) continue;
    visited.add(sha);
    const commit = bySha.get(sha);
    if (!commit) continue;
    result.push(commit);
    stack.push(...commit.parents);
  }

  return result.sort((a, b) => b.date.localeCompare(a.date));
}
