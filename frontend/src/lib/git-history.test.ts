import { describe, expect, it } from "vitest";
import { commitsBetween, resolveCommit, type GitCommit, type GitHistory } from "./git-history";

const commit = (sha: string, parents: string[], date: string, subject: string): GitCommit => ({
  sha,
  short: sha.slice(0, 7),
  parents,
  author: "tester",
  date,
  subject
});

// 线性：c <- b <- a；merge：a 合入 d（d 的 parent 也是 c）
//   c ─ b ─ a(merge)
//   └── d ┘
const history: GitHistory = {
  generatedAt: "2026-01-01T00:00:00Z",
  commits: [
    commit("a".repeat(40), ["b".repeat(40), "d".repeat(40)], "2026-01-03T00:00:00Z", "a"),
    commit("b".repeat(40), ["c".repeat(40)], "2026-01-02T00:00:00Z", "b"),
    commit("d".repeat(40), ["c".repeat(40)], "2026-01-02T12:00:00Z", "d"),
    commit("c".repeat(40), [], "2026-01-01T00:00:00Z", "c")
  ]
};

describe("resolveCommit", () => {
  it("完整 sha 精确匹配", () => {
    expect(resolveCommit(history, "a".repeat(40))?.subject).toBe("a");
  });

  it("唯一短 sha 前缀匹配", () => {
    expect(resolveCommit(history, "bbbbbbb")?.subject).toBe("b");
  });

  it("nogit 批次与找不到的 ref 返回 null", () => {
    expect(resolveCommit(history, "nogit-abc")).toBeNull();
    expect(resolveCommit(history, "zzzzzzzz")).toBeNull();
    expect(resolveCommit(null, "a".repeat(40))).toBeNull();
  });
});

describe("commitsBetween", () => {
  it("返回 base..head 之间的提交，按时间倒序", () => {
    const result = commitsBetween(history, "c".repeat(40), "a".repeat(40));
    expect(result.map((c) => c.subject)).toEqual(["a", "d", "b"]);
  });

  it("包含 merge 进来的分支提交 d", () => {
    // a 是 merge commit（parents: b, d），从 c..a 应包含 a、b、d，排除 base c。
    const result = commitsBetween(history, "c".repeat(40), "a".repeat(40));
    expect(result.map((c) => c.subject)).toEqual(["a", "d", "b"]);
  });

  it("base 缺失时列出 head 的全部祖先", () => {
    const result = commitsBetween(history, "nogit-xxx", "a".repeat(40));
    expect(result.map((c) => c.subject)).toEqual(["a", "d", "b", "c"]);
  });

  it("head 找不到时返回空", () => {
    expect(commitsBetween(history, "c".repeat(40), "nogit-xxx")).toEqual([]);
    expect(commitsBetween(null, "c".repeat(40), "a".repeat(40))).toEqual([]);
  });
});
