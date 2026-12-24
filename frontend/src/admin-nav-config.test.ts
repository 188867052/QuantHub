import { describe, expect, it } from "vitest";
import { filterNavGroups } from "./admin-nav-config";

const allPermissions = () => true;

describe("filterNavGroups 购买功能开关", () => {
  it("开启时保留订单管理与商品管理", () => {
    const groups = filterNavGroups(allPermissions, true);
    const labels = groups.flatMap((group) => group.items ?? []).map((item) => item.label);
    expect(labels).toContain("订单管理");
    expect(labels).toContain("商品管理");
  });

  it("关闭时隐藏订单管理、商品管理，但保留其他业务菜单", () => {
    const groups = filterNavGroups(allPermissions, false);
    const labels = groups.flatMap((group) => group.items ?? []).map((item) => item.label);
    expect(labels).not.toContain("订单管理");
    expect(labels).not.toContain("商品管理");
    expect(labels).toContain("客户工单");
    expect(labels).toContain("网盘链接管理");
  });

  it("关闭且业务分组无剩余项时移除该分组", () => {
    const onlyPurchase = (perm) => perm === "orders.manage" || perm === "products.manage";
    const groups = filterNavGroups(onlyPurchase, false);
    expect(groups.some((group) => group.key === "business")).toBe(false);
  });

  it("Token 管理菜单名称与描述均为第三方Token管理", () => {
    const items = filterNavGroups(allPermissions, true).flatMap((group) => group.items ?? []);
    const tokensItem = items.find((item) => item.to === "/admin/tokens");
    expect(tokensItem?.label).toBe("第三方Token管理");
    expect(tokensItem?.desc).toBe("第三方Token管理");
  });

  it("用户API统计菜单名称与描述均为用户API统计", () => {
    const items = filterNavGroups(allPermissions, true).flatMap((group) => group.items ?? []);
    const usageItem = items.find((item) => item.to === "/admin/data-api-usage");
    expect(usageItem?.label).toBe("用户API统计");
    expect(usageItem?.desc).toBe("用户API统计");
  });

  it("Release 记录页面已下线，导航不再提供任何入口", () => {
    const items = filterNavGroups(allPermissions, true).flatMap((group) => group.items ?? []);
    expect(items.some((item) => item.to === "/admin/releases")).toBe(false);
    expect(items.map((item) => item.label)).not.toContain("Release 记录");
  });
});
