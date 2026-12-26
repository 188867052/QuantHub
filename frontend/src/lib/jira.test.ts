import { describe, expect, it } from "vitest";
import { jiraIssueUrl, parseJiraRefs } from "./jira";

// Jira 地址按当前访问主机推导（同机 8482 端口），不再依赖写死的公网 IP。
const JIRA_BASE = `${window.location.protocol}//${window.location.hostname}:8482`;

describe("jiraIssueUrl", () => {
  it("按 issue key 生成 Jira 详情页链接（新版 /p/issues/QH-N）", () => {
    expect(jiraIssueUrl(5)).toBe(`${JIRA_BASE}/p/issues/QH-5`);
    expect(jiraIssueUrl(4)).toBe(`${JIRA_BASE}/p/issues/QH-4`);
    expect(jiraIssueUrl(16)).toBe(`${JIRA_BASE}/p/issues/QH-16`);
  });

  it("任意新编号无需登记即可生成链接", () => {
    expect(jiraIssueUrl(999)).toBe(`${JIRA_BASE}/p/issues/QH-999`);
  });

  it("迁出 QH 的历史编号返回 null，不生成死链", () => {
    expect(jiraIssueUrl(1)).toBeNull();
    expect(jiraIssueUrl(2)).toBeNull();
    expect(jiraIssueUrl(0)).toBeNull();
    expect(jiraIssueUrl(NaN)).toBeNull();
  });
});

describe("parseJiraRefs", () => {
  it("把 commit subject 里的 QH-N / 历史 QUANT-N 按 key 解析成链接片段", () => {
    expect(parseJiraRefs("QUANT-5 迁移 Jira 看板")).toEqual([
      { kind: "issue", text: "QUANT-5", number: 5, url: `${JIRA_BASE}/p/issues/QH-5` },
      { kind: "text", text: " 迁移 Jira 看板" }
    ]);
  });

  it("QH-8 提交说明解析为可点击链接（无需登记映射）", () => {
    expect(parseJiraRefs("QUANT-8 左上角品牌名加站点切换下拉")).toEqual([
      { kind: "issue", text: "QUANT-8", number: 8, url: `${JIRA_BASE}/p/issues/QH-8` },
      { kind: "text", text: " 左上角品牌名加站点切换下拉" }
    ]);
  });

  it("兼容历史 commit 里的 SSO-N 前缀，链接指向 QH 项目", () => {
    expect(parseJiraRefs("SSO-4 美化我的工单页")).toEqual([
      { kind: "issue", text: "SSO-4", number: 4, url: `${JIRA_BASE}/p/issues/QH-4` },
      { kind: "text", text: " 美化我的工单页" }
    ]);
  });

  it("未登记编号也能生成链接；迁出编号保留为纯文本，不生成死链", () => {
    expect(parseJiraRefs("SSO-999 未知")[0]).toMatchObject({ kind: "issue", url: `${JIRA_BASE}/p/issues/QH-999` });
    // SSO-1 / SSO-2 已迁回 SSO 看板，QUANT 项目无对应 issue
    const parts = parseJiraRefs("SSO-1 与 SSO-2 不在 QH 项目");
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

  it("兼容历史 commit 的 QUANT-N 前缀，链接统一指向 QH 项目", () => {
    expect(parseJiraRefs("QUANT-33 名字改成 QuantHub")).toEqual([
      { kind: "issue", text: "QUANT-33", number: 33, url: `${JIRA_BASE}/p/issues/QH-33` },
      { kind: "text", text: " 名字改成 QuantHub" }
    ]);
  });

  it("空字符串返回空数组", () => {
    expect(parseJiraRefs("")).toEqual([]);
  });
});
