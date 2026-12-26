import { describe, expect, it } from "vitest";
import { buildSsoLoginUrl, safeNextPath } from "./sso-login";

// 未配置 VITE_SSO_BASE_URL 时兜底地址按当前访问主机推导（同机 8483 端口），不再写死公网 IP。
const SSO_BASE = `${window.location.protocol}//${window.location.hostname}:8483`;

describe("sso-login", () => {
  it("只允许站内绝对路径作为回跳地址", () => {
    expect(safeNextPath("/admin/sync")).toBe("/admin/sync");
    expect(safeNextPath("/checkout?offer=pro")).toBe("/checkout?offer=pro");
    expect(safeNextPath("//evil.com")).toBe("/");
    expect(safeNextPath("https://evil.com")).toBe("/");
    expect(safeNextPath(null)).toBe("/");
  });

  it("在后端下发的 SSO 登录地址上补齐 state 和 next", () => {
    const url = new URL(buildSsoLoginUrl(
      "https://sso.example.test/login?clientId=quant&redirectUri=https%3A%2F%2Fquant.example.test%2Fapi%2Fauth%2Fsso%2Fcallback",
      "/admin/sync?job=tushare.daily",
      "test-state"
    ));
    expect(url.origin).toBe("https://sso.example.test");
    expect(url.pathname).toBe("/login");
    expect(url.searchParams.get("clientId")).toBe("quant");
    expect(url.searchParams.get("state")).toBe("test-state");
    expect(url.searchParams.get("next")).toBe("/admin/sync?job=tushare.daily");
  });

  it("配置为空时回退到按当前主机推导的 SSO 站点", () => {
    const url = new URL(buildSsoLoginUrl("", "/orders", "s1"));
    expect(url.origin).toBe(SSO_BASE);
    expect(url.searchParams.get("clientId")).toBe("quant");
    expect(url.searchParams.get("next")).toBe("/orders");
    expect(url.searchParams.get("redirectUri")).toContain("/api/auth/sso/callback");
  });
});
