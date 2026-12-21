import { describe, expect, it } from "vitest";
import { formatBeijingTime, formatCount, formatDuration, formatMilliseconds, formatMoney, maskToken } from "./format";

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

  it("formatBeijingTime 把 UTC 时间固定显示为北京时间", () => {
    expect(formatBeijingTime("2026-12-21T15:13:39Z")).toBe("2026/12/21 23:13:39");
    expect(formatBeijingTime("2026-12-21T15:13:39")).toBe("2026/12/21 23:13:39");
    expect(formatBeijingTime(null)).toBe("—");
  });

  it("maskToken 长 token 保留首尾、中间省略", () => {
    expect(maskToken("qf_59b8dd9b6ec1b7b8959d8dddd4fcaaae7d05386130ce6"))
      .toBe("qf_59b8dd9b6…0ce6");
  });

  it("maskToken 短 token 原样返回", () => {
    expect(maskToken("qf_abc")).toBe("qf_abc");
    expect(maskToken(null)).toBe("");
  });
});
