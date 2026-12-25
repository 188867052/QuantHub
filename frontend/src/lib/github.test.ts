import { describe, expect, it } from "vitest";
import { commitUrl, shortRef } from "./github";

describe("commitUrl", () => {
  it("把 commit sha 转成 GitHub 提交链接", () => {
    expect(commitUrl("0123456789abcdef0123456789abcdef01234567"))
      .toBe("https://github.com/188867052/quant-hub/commit/0123456789abcdef0123456789abcdef01234567");
  });

  it("分支名里的斜杠按路径段保留", () => {
    expect(commitUrl("feature/admin-releases")).toBe("https://github.com/188867052/quant-hub/commit/feature/admin-releases");
  });

  it("没有 git ref 的随机批次号不生成链接", () => {
    expect(commitUrl("nogit-98dc930fcaec")).toBeNull();
  });

  it("空值或非法字符不生成链接", () => {
    expect(commitUrl("")).toBeNull();
    expect(commitUrl(null)).toBeNull();
    expect(commitUrl("bad ref/../x")).toBeNull();
  });
});

describe("shortRef", () => {
  it("40 位 commit sha 只显示前 7 位", () => {
    expect(shortRef("0123456789abcdef0123456789abcdef01234567")).toBe("0123456");
  });

  it("tag / 分支名保持原样", () => {
    expect(shortRef("v1.2.3")).toBe("v1.2.3");
    expect(shortRef("feature/admin-releases")).toBe("feature/admin-releases");
  });

  it("空值返回空串", () => {
    expect(shortRef("")).toBe("");
    expect(shortRef(null)).toBe("");
  });
});
