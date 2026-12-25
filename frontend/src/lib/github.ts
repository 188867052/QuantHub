// 发布批次号 → GitHub commit 链接：后台发布页用它在 GitHub 上查看本次发布的代码变更。
// 仓库默认是本仓库，可通过 VITE_GITHUB_REPO 覆盖（CI / fork / 私有部署）。
const DEFAULT_REPO = "188867052/quant-hub";
const REPO = (import.meta.env.VITE_GITHUB_REPO ?? "").trim() || DEFAULT_REPO;

// 与后端 MigrationRunner 的 GitRefPattern 一致：commit sha、tag、分支名。
const REF_PATTERN = /^[A-Za-z0-9][A-Za-z0-9._/-]{0,119}$/;

// 后端拿不到 git ref 时会写入 nogit- 前缀的随机批次号，这类值没有对应提交。
const UNLINKED_PREFIX = "nogit-";

export const commitUrl = (ref) => {
  const value = (ref ?? "").trim();
  if (!value || value.startsWith(UNLINKED_PREFIX) || !REF_PATTERN.test(value)) return null;
  const path = value.split("/").map(encodeURIComponent).join("/");
  return `https://github.com/${REPO}/commit/${path}`;
};

// 完整的 40 位 commit sha 在列表里只显示前 7 位（git 默认短 sha 长度）；
// tag、分支名等非 sha 的 ref 保持原样。
const SHA_PATTERN = /^[0-9a-fA-F]{40}$/;

export const shortRef = (ref) => {
  const value = (ref ?? "").trim();
  return SHA_PATTERN.test(value) ? value.slice(0, 7) : value;
};
