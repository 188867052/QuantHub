import { describe, expect, it } from "vitest";
import { jiraIssueUrl, parseJiraRefs } from "./jira";

describe("jiraIssueUrl", () => {
  it("已登记编号生成 QUANT 项目 Jira 详情页链接", () => {
    expect(jiraIssueUrl(5)).toBe("http://122.51.32.81:8082/p/QUANT/issues/39");
    expect(jiraIssueUrl(4)).toBe("http://122.51.32.81:8082/p/QUANT/issues/36");
  });

  it("QUANT-6 到 QUANT-16 均已登记，可生成链接", () => {
    const expected = { 6: 47, 7: 75, 8: 100, 9: 150, 10: 152, 11: 154, 12: 156, 13: 157, 14: 161, 15: 188, 16: 214 };
    for (const [number, id] of Object.entries(expected)) {
      expect(jiraIssueUrl(Number(number))).toBe(`http://122.51.32.81:8082/p/QUANT/issues/${id}`);
    }
  });

  it("未登记编号返回 null", () => {
    expect(jiraIssueUrl(999)).toBeNull();
  });
});

describe("parseJiraRefs", () => {
  it("把 commit subject 里的 QUANT-N 解析成链接片段", () => {
    expect(parseJiraRefs("QUANT-5 迁移 Jira 看板")).toEqual([
      { kind: "issue", text: "QUANT-5", number: 5, url: "http://122.51.32.81:8082/p/QUANT/issues/39" },
      { kind: "text", text: " 迁移 Jira 看板" }
    ]);
  });

  it("QUANT-8 提交说明解析为可点击链接（此前漏登记为纯文本）", () => {
    expect(parseJiraRefs("QUANT-8 左上角品牌名加站点切换下拉")).toEqual([
      { kind: "issue", text: "QUANT-8", number: 8, url: "http://122.51.32.81:8082/p/QUANT/issues/100" },
      { kind: "text", text: " 左上角品牌名加站点切换下拉" }
    ]);
  });

  it("兼容历史 commit 里的 SSO-N 前缀，链接指向 QUANT 项目", () => {
    expect(parseJiraRefs("SSO-4 美化我的工单页")).toEqual([
      { kind: "issue", text: "SSO-4", number: 4, url: "http://122.51.32.81:8082/p/QUANT/issues/36" },
      { kind: "text", text: " 美化我的工单页" }
    ]);
  });

  it("未登记编号保留为纯文本，不生成死链", () => {
    expect(parseJiraRefs("SSO-999 未知")).toEqual([
      { kind: "text", text: "SSO-999" },
      { kind: "text", text: " 未知" }
    ]);
    // SSO-1 / SSO-2 已迁回 SSO 看板，QUANT 项目无对应 issue
    const parts = parseJiraRefs("SSO-1 与 SSO-2 不在 QUANT 项目");
    expect(parts.every((part) => part.kind === "text")).toBe(true);
  });

  it("无 Jira 编号时整段为文本", () => {
    expect(parseJiraRefs("普通提交说明")).toEqual([
      { kind: "text", text: "普通提交说明" }
    ]);
  });

  it("支持一段 subject 里多个编号与混合前缀", () => {
    const parts = parseJiraRefs("SSO-3 后续 QUANT-5 追加");
    expect(parts.filter((part) => part.kind === "issue").map((part) => part.number)).toEqual([3, 5]);
  });

  it("空字符串返回空数组", () => {
    expect(parseJiraRefs("")).toEqual([]);
  });
});
