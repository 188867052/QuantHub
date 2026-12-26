import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { apiDownload, apiRequest, apiUrl, probeRequest, toQuery } from "./api";

const fetchMock = vi.fn();

describe("toQuery", () => {
  it("跳过空值并编码特殊字符", () => {
    expect(toQuery({ page: 1, search: "", status: null, sortBy: "a b" }))
      .toBe("page=1&sortBy=a+b");
  });

  it("拼接 API 前缀", () => {
    expect(apiUrl("/admin/rows")).toBe("/api/admin/rows");
  });
});

describe("apiRequest", () => {
  beforeEach(() => {
    localStorage.clear();
    fetchMock.mockReset();
    vi.stubGlobal("fetch", fetchMock);
  });

  afterEach(() => vi.unstubAllGlobals());

  it("带上令牌请求并解析 JSON", async () => {
    localStorage.setItem("qf_token", "tok");
    fetchMock.mockResolvedValue({ ok: true, status: 200, json: async () => ({ ok: true }) });

    await expect(apiRequest("/rows")).resolves.toEqual({ ok: true });
    expect(fetchMock).toHaveBeenCalledWith("/api/rows", expect.objectContaining({
      headers: { Authorization: "Bearer tok" }
    }));
  });

  it("204 响应返回 null", async () => {
    fetchMock.mockResolvedValue({ ok: true, status: 204 });
    await expect(apiRequest("/rows", { method: "DELETE" })).resolves.toBeNull();
  });

  it("401 时清除令牌并广播失效事件", async () => {
    localStorage.setItem("qf_token", "tok");
    const listener = vi.fn();
    window.addEventListener("qf:unauthorized", listener);
    fetchMock.mockResolvedValue({
      ok: false,
      status: 401,
      json: async () => ({ message: "登录失效" })
    });

    await expect(apiRequest("/rows")).rejects.toMatchObject({ status: 401, message: "登录失效" });
    expect(localStorage.getItem("qf_token")).toBeNull();
    expect(listener).toHaveBeenCalledTimes(1);
    window.removeEventListener("qf:unauthorized", listener);
  });
});

describe("apiDownload", () => {
  beforeEach(() => {
    localStorage.clear();
    fetchMock.mockReset();
    vi.stubGlobal("fetch", fetchMock);
  });

  afterEach(() => vi.unstubAllGlobals());

  it("带令牌下载文件并优先解析 UTF-8 文件名", async () => {
    localStorage.setItem("qf_token", "tok");
    const blob = new Blob(["a,b\n1,2"], { type: "text/csv;charset=utf-8" });
    fetchMock.mockResolvedValue({
      ok: true,
      status: 200,
      blob: async () => blob,
      headers: {
        get: (name) => name === "Content-Disposition"
          ? "attachment; filename=\"fallback.csv\"; filename*=UTF-8''%E7%BD%91%E7%9B%98.csv"
          : null
      }
    });

    const result = await apiDownload("/admin/netdisk-links/export");

    expect(fetchMock).toHaveBeenCalledWith("/api/admin/netdisk-links/export", expect.objectContaining({
      headers: { Authorization: "Bearer tok" }
    }));
    expect(result.blob).toBe(blob);
    expect(result.fileName).toBe("网盘.csv");
  });
});

describe("probeRequest", () => {
  beforeEach(() => {
    localStorage.clear();
    fetchMock.mockReset();
    vi.stubGlobal("fetch", fetchMock);
  });

  afterEach(() => vi.unstubAllGlobals());

  it("返回非 JSON（CSV / Excel 导出）时只要状态 2xx 就算探测成功，不解析响应体", async () => {
    localStorage.setItem("qf_token", "tok");
    const cancel = vi.fn();
    fetchMock.mockResolvedValue({
      ok: true,
      status: 200,
      headers: { get: () => "text/csv" },
      json: async () => { throw new SyntaxError("Unexpected token"); },
      body: { cancel }
    });

    await expect(probeRequest("/admin/netdisk-links/export")).resolves.toBeUndefined();
    expect(fetchMock).toHaveBeenCalledWith("/api/admin/netdisk-links/export", {
      headers: { Authorization: "Bearer tok", "X-Probe-Request": "1" }
    });
    expect(cancel).toHaveBeenCalledTimes(1);
  });

  it("4xx 响应按原状态抛出，交由页面归类为权限受限 / 4xx 响应", async () => {
    fetchMock.mockResolvedValue({
      ok: false,
      status: 400,
      json: async () => ({ message: "需要必填查询参数" })
    });

    await expect(probeRequest("/admin/orders")).rejects.toMatchObject({ status: 400, message: "需要必填查询参数" });
  });
});
