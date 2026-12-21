// 构建时从本地 git 导出提交历史，供 releases 页展示相邻 release 之间的 commit。
// 生产服务器只部署编译产物、没有 .git 仓库，所以历史必须在构建阶段打包进前端静态资源。
// 输出 public/git-history.json，vite build 会把它复制到 dist，随 wwwroot 一起部署。
import { execFileSync } from "node:child_process";
import { writeFileSync } from "node:fs";
import { fileURLToPath } from "node:url";
import { dirname, resolve } from "node:path";

const scriptDir = dirname(fileURLToPath(import.meta.url));
const repoRoot = resolve(scriptDir, "../..");
const outFile = resolve(scriptDir, "../public/git-history.json");

// 用控制字符做分隔，避免 commit message 里的逗号/引号破坏格式。
const FS = "\x1f"; // 字段分隔
const RS = "\x1e"; // 记录分隔
const format = `%H${FS}%h${FS}%P${FS}%an${FS}%aI${FS}%s${RS}`;

let raw = "";
try {
  raw = execFileSync("git", ["log", "--all", `--pretty=format:${format}`], {
    cwd: repoRoot,
    encoding: "utf8",
    maxBuffer: 32 * 1024 * 1024
  });
} catch (error) {
  // 没有 git（如直接拿 dist 构建）时输出空历史，页面会优雅降级。
  console.warn("[git-history] git log failed, writing empty history:", error.message);
}

const commits = [];
for (const record of raw.split(RS)) {
  // git log 在每条记录末尾补一个换行，split 后下一条记录会带前导 \n，先 trim 掉。
  const fields = record.trim().split(FS);
  if (fields.length < 6) continue;
  const [sha, short, parents, author, date, subject] = fields;
  if (!sha || !/^[0-9a-f]{40}$/.test(sha)) continue;
  commits.push({
    sha,
    short,
    parents: parents.split(" ").filter(Boolean),
    author,
    date,
    subject
  });
}

writeFileSync(outFile, JSON.stringify({ generatedAt: new Date().toISOString(), commits }), "utf8");
console.log(`[git-history] exported ${commits.length} commits to ${outFile}`);
