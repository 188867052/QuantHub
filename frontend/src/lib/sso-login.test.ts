import { describe, expect, it } from "vitest";
import { buildSsoLoginUrl, safeNextPath } from "./sso-login";

describe("sso-login", () => {
  it("只允许站内绝对路径作为回跳地址", () => {
    expect(safeNextPath("/admin/sync")).toBe("/admin/sync");
    expect(safeNextPath("/checkout?offer=pro")).toBe("/checkout?offer=pro");
    expect(safeNextPath("//evil.com")).toBe("/account");
    expect(safeNextPath("https://evil.com")).toBe("/account");
    expect(safeNextPath(null)).toBe("/account");
  });

  it("在后端下发的 SSO 登录地址上补齐 state 和 next", () => {
    const url = new URL(buildSsoLoginUrl(
      "http://122.51.32.81:8083/login?clientId=quant&redirectUri=http%3A%2F%2F122.51.32.81%3A8080%2Fapi%2Fauth%2Fsso%2Fcallback",
      "/admin/sync?job=tushare.daily",
      "test-state"
    ));
    expect(url.origin).toBe("http://122.51.32.81:8083");
    expect(url.pathname).toBe("/login");
    expect(url.searchParams.get("clientId")).toBe("quant");
    expect(url.searchParams.get("state")).toBe("test-state");
    expect(url.searchParams.get("next")).toBe("/admin/sync?job=tushare.daily");
  });

  it("配置为空时回退到默认 SSO 站点", () => {
    const url = new URL(buildSsoLoginUrl("", "/orders", "s1"));
    expect(url.origin).toBe("http://122.51.32.81:8083");
    expect(url.searchParams.get("clientId")).toBe("quant");
    expect(url.searchParams.get("next")).toBe("/orders");
    expect(url.searchParams.get("redirectUri")).toContain("/api/auth/sso/callback");
  });
});
