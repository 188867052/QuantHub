import { describe, expect, it } from "vitest";
import { formatCount, formatDuration, formatMilliseconds, formatMoney } from "./format";

// 缓存 formatter 后输出必须与原生 Intl/toLocaleString 完全一致，避免改动引入显示回归。
describe("format helpers", () => {
  it("formatCount 与原生整数千分位一致", () => {
    for (const value of [0, 7, 1234, 1234567, -2048, "9876", null, undefined]) {
      expect(formatCount(value)).toBe(Number(value ?? 0).toLocaleString("zh-CN"));
    }
  });

  it("formatMoney 与原生两位小数一致", () => {
    for (const value of [0, 12.5, 1234.567, -8.1]) {
      expect(formatMoney(value)).toBe(
        `¥${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 2 })}`);
    }
  });

  it("formatMilliseconds 与原生一位小数一致", () => {
    for (const value of [0, 12.34, 1234.5]) {
      expect(formatMilliseconds(value)).toBe(
        `${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 1 })} ms`);
    }
  });

  it("formatDuration 毫秒与秒两段均与原生一致", () => {
    expect(formatDuration(999)).toBe("999 ms");
    for (const value of [1000, 1234, 98765]) {
      expect(formatDuration(value)).toBe(
        `${(value / 1000).toLocaleString("zh-CN", { maximumFractionDigits: 2 })} s`);
    }
  });
});
